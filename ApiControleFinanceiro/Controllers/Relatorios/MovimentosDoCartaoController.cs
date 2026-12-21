using ApiControleFinanceiro.Excecoes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ApiControleFinanceiro.Controllers.Relatorios
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovimentosDoCartaoController : ControllerBase
    {
        [HttpPost]
        public IActionResult GetFatura([FromBody] MovimentosDoCartaoParametros jsonPar)
        {
            if (jsonPar.IdCartao <= 0)
            {
                throw new RegraNegocioException("Selecione o cartão.");
            }

            if (jsonPar.Mes < 1 || jsonPar.Mes > 12 || jsonPar.Ano < 2000 || jsonPar.Ano > 2100)
            {
                throw new RegraNegocioException("Mês/ano inválido. Use o padrão MM/AAAA.");
            }

            // Fatura do cartão cujo vencimento cai no mês/ano informado
            DateTime inicio = new DateTime(jsonPar.Ano, jsonPar.Mes, 1);
            DateTime fim = inicio.AddMonths(1);

            DataTable tb = TSQL.ToTable(
                GLO.Conexao.SqlServer,
                @"select c.id_cf_parc,
                         d.data,
                         d.descricao,
                         cast(c.numero as varchar(10)) + '/' + cast(x.qtd as varchar(10)) as numero,
                         c.valor
                    from cartao a
                   inner join fatura b on b.id_cartao = a.id_cartao
                   inner join cf_parc c on c.id_fatura = b.id_fatura
                   inner join cf_cab d on d.id_cf_cab = c.id_cf_cab
                   inner join (select id_cf_cab, count(*) qtd
                                 from cf_parc
                                group by id_cf_cab) x on x.id_cf_cab = d.id_cf_cab
                   where a.id_cartao = @id_cartao
                     and b.data_vencimento >= @inicio
                     and b.data_vencimento <  @fim
                   order by d.data desc, c.id_cf_parc desc",
                "fatura",
                new SqlParameter("@id_cartao", jsonPar.IdCartao),
                new SqlParameter("@inicio", inicio),
                new SqlParameter("@fim", fim));

            string jsonResult = Json.Convert.Serialize(tb);
            return Content(jsonResult, "application/json");
        }

        // Move as parcelas marcadas para a fatura do mês/ano informado (cria a fatura se não existir)
        // e atualiza o vencimento da parcela para o vencimento da fatura de destino.
        [HttpPost("MoverParcelas")]
        public void MoverParcelas([FromBody] MoverParcelasParametros jsonPar)
        {
            if (jsonPar.IdCartao <= 0)
            {
                throw new RegraNegocioException("Selecione o cartão.");
            }

            if (jsonPar.IdsParcelas == null || jsonPar.IdsParcelas.Count == 0)
            {
                throw new RegraNegocioException("Selecione ao menos um item para mover.");
            }

            if (jsonPar.Mes < 1 || jsonPar.Mes > 12 || jsonPar.Ano < 2000 || jsonPar.Ano > 2100)
            {
                throw new RegraNegocioException("Mês/ano da fatura de destino inválido. Use o padrão MM/AAAA.");
            }

            string conexao = GLO.Conexao.SqlServer;

            // O vencimento da fatura é sempre dia 10 (mesma regra do lançamento de saídas)
            DateTime vencDestino = new DateTime(jsonPar.Ano, jsonPar.Mes, 10);

            List<int> ids = jsonPar.IdsParcelas.Distinct().ToList();

            // Confere cada parcela antes de gravar qualquer coisa
            foreach (int id in ids)
            {
                DataTable tbParc = TSQL.ToTable(conexao,
                    @"select f.id_cartao, f.data_vencimento, f.id_conta_bancaria_movto
                        from cf_parc p
                       inner join fatura f on f.id_fatura = p.id_fatura
                       where p.id_cf_parc = @id",
                    "parcela",
                    new SqlParameter("@id", id));

                if (tbParc.Rows.Count == 0)
                {
                    throw new RegraNegocioException("Item não encontrado ou não pertence a uma fatura de cartão.");
                }

                DataRow r = tbParc.Rows[0];

                if (System.Convert.ToInt32(r["id_cartao"]) != jsonPar.IdCartao)
                {
                    throw new RegraNegocioException("Item não pertence ao cartão selecionado.");
                }

                // Fatura de origem já paga
                if (r["id_conta_bancaria_movto"] != DBNull.Value)
                {
                    throw new RegraNegocioException("Fatura já paga, não é possível alterar.");
                }

                if (System.Convert.ToDateTime(r["data_vencimento"]).Date == vencDestino.Date)
                {
                    throw new RegraNegocioException("O item já está nessa fatura.");
                }
            }

            // Fatura de destino: se já existe e está paga, bloqueia
            DataTable tbDestino = TSQL.ToTable(conexao,
                @"select top 1 id_fatura, id_conta_bancaria_movto
                    from fatura
                   where id_cartao = @id_cartao
                     and data_vencimento = @vencimento
                   order by id_fatura",
                "destino",
                new SqlParameter("@id_cartao", jsonPar.IdCartao),
                new SqlParameter("@vencimento", vencDestino));

            if (tbDestino.Rows.Count > 0 && tbDestino.Rows[0]["id_conta_bancaria_movto"] != DBNull.Value)
            {
                throw new RegraNegocioException("Fatura já paga, não é possível alterar.");
            }

            // Tudo numa transação: se algo falhar antes do Close(), nada é gravado
            using (TSQL tsql = new TSQL(conexao, true, true))
            {
                int idFaturaDestino;
                if (tbDestino.Rows.Count > 0)
                {
                    idFaturaDestino = System.Convert.ToInt32(tbDestino.Rows[0]["id_fatura"]);
                }
                else
                {
                    idFaturaDestino = tsql.ExecuteScalar<int>(Comando(@"
                        insert into fatura (id_cartao, data_vencimento)
                        values (@id_cartao, @vencimento);
                        select cast(scope_identity() as int);",
                        new SqlParameter("@id_cartao", jsonPar.IdCartao),
                        new SqlParameter("@vencimento", vencDestino)));
                }

                foreach (int id in ids)
                {
                    tsql.ExecuteNonQuery(Comando(@"
                        update cf_parc
                           set id_fatura = @id_fatura,
                               vencimento = @vencimento
                         where id_cf_parc = @id_cf_parc",
                        new SqlParameter("@id_fatura", idFaturaDestino),
                        new SqlParameter("@vencimento", vencDestino),
                        new SqlParameter("@id_cf_parc", id)));
                }

                tsql.Close(); // confirma tudo (commit)
            }
        }

        private static SqlCommand Comando(string sql, params SqlParameter[] par)
        {
            SqlCommand cmd = new SqlCommand(sql);
            cmd.Parameters.AddRange(par);
            return cmd;
        }
    }
}