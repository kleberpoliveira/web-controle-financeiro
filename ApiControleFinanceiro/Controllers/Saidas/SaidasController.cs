using ApiControleFinanceiro.Excecoes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Globalization;

namespace ApiControleFinanceiro.Controllers.Saidas
{
    [Route("api/[controller]")]
    [ApiController]
    public class SaidasController : ControllerBase
    {
        [HttpPost("LancarSaidas")]
        public void Post([FromBody] SaidasParametros jsonPar)
        {
            if (!DateTime.TryParseExact(jsonPar.Data, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dataConvertida))
            {
                throw new RegraNegocioException("Formato de data inválido. Use o padrão DD/MM/AAAA.");
            }

            ValidarCompra(jsonPar);

            // Vencimentos informados na tela (null quando o tipo não usa: cartão e PIX a Vista)
            List<DateTime>? vencimentos = LerVencimentos(jsonPar);

            // PIX a Vista (PIX lançado com a data de hoje): a data da saída é sempre hoje,
            // mesmo que o front envie outra data
            if (jsonPar.TipoSaida == TipoSaida.PIX && jsonPar.PixHoje)
            {
                dataConvertida = DateTime.Today;
            }

            Gravar(jsonPar, dataConvertida, vencimentos);
        }

        // Converte os vencimentos digitados na tela. Cartão (calculado pelo fechamento) e PIX a Vista (vence hoje) não usam a lista.
        private static List<DateTime>? LerVencimentos(SaidasParametros p)
        {
            if (p.TipoSaida == TipoSaida.CARTAO_CREDITO || (p.TipoSaida == TipoSaida.PIX && p.PixHoje))
            {
                return null;
            }

            if (p.Vencimentos == null || p.Vencimentos.Count != p.QtdParcelas)
            {
                throw new RegraNegocioException("Informe o vencimento de cada parcela.");
            }

            List<DateTime> lista = new List<DateTime>();
            for (int i = 0; i < p.Vencimentos.Count; i++)
            {
                if (!DateTime.TryParseExact(p.Vencimentos[i], "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime venc))
                {
                    throw new RegraNegocioException($"Vencimento da parcela {i + 1} inválido. Use o padrão DD/MM/AAAA.");
                }
                lista.Add(venc);
            }

            return lista;
        }

        private static void Gravar(SaidasParametros p, DateTime dataCompra, List<DateTime>? vencimentos)
        {
            bool ehCartao = p.TipoSaida == TipoSaida.CARTAO_CREDITO;

            // PIX, boleto e débito em conta criam um movimento na conta bancária para cada parcela
            bool gravaMovimento = p.TipoSaida == TipoSaida.PIX
                               || p.TipoSaida == TipoSaida.DEBITO_EM_CONTA ;

            // PIX lançado com a data de hoje: movimento com a data de hoje e conciliado
            bool pagoHoje = p.TipoSaida == TipoSaida.PIX && p.PixHoje;

            bool ehBoleto = p.TipoSaida == TipoSaida.BOLETO ? true : false;

            string tipoOperacao = p.TipoSaida switch
            {
                TipoSaida.PIX => "PIX_SAIDA",
                TipoSaida.BOLETO => "BOLETO",
                _ => "DEBITO_EM_CONTA"
            };

            string conexao = GLO.Conexao.SqlServer;

            // O plano de conta precisa existir
            int qtdPlano = TSQL.ExecuteScalar<int>(conexao,
                "select count(*) from plano_conta where id_plano_conta = @id",
                TSQL.Par("@id", p.IdPlanoConta));
            if (qtdPlano == 0)
            {
                throw new RegraNegocioException("Plano de conta não encontrado.");
            }

            // Quando há movimento, a conta bancária precisa existir
            if (gravaMovimento)
            {
                int qtdConta = TSQL.ExecuteScalar<int>(conexao,
                    "select count(*) from conta_bancaria where id_conta_bancaria = @id",
                    TSQL.Par("@id", p.IdContaBancaria));
                if (qtdConta == 0)
                {
                    throw new RegraNegocioException("Conta bancária não encontrada.");
                }
            }

            // No cartão, o cartão precisa existir e precisamos do dia de fechamento
            int diaFechamento = 0;
            if (ehCartao)
            {
                object? resultado = TSQL.ExecuteScalar(conexao,
                    "select dia_fechamento from cartao where id_cartao = @id",
                    TSQL.Par("@id", p.IdCartao));
                if (resultado == null || resultado == DBNull.Value)
                {
                    throw new RegraNegocioException("Cartão não encontrado.");
                }
                diaFechamento = System.Convert.ToInt32(resultado);
            }

            decimal total = Math.Round(p.Total, 2);
            List<decimal> valores = SaidasCalculo.DividirValor(total, p.QtdParcelas); 

            // Tudo numa transação: se algo falhar antes do Close(), nada é gravado 
            using (TSQL tsql = new TSQL(conexao, true, true))
            { 
                // 1) Cabeçalho da compra
                int idCab = tsql.ExecuteScalar<int>(Comando(@"
                    insert into cf_cab (data, descricao, total, ind_boleto)
                    values (@data, @descricao, @total, @ind_boleto);
                    select cast(scope_identity() as int);",
                    TSQL.Par("@data", dataCompra),
                    TSQL.Par("@descricao", p.Descricao.Trim()),
                    TSQL.Par("@ind_boleto", ehBoleto), 
                    TSQL.Par("@total", total)));
                       
                // 2) Parcelas
                for (int numero = 1; numero <= p.QtdParcelas; numero++)
                {
                    decimal valor = valores[numero - 1];

                    // Cartão respeita o fechamento; PIX a Vista (pago hoje) vence hoje;
                    // os demais usam o vencimento informado na tela
                    DateTime vencimento;
                    if (ehCartao)
                    {
                        vencimento = SaidasCalculo.VencimentoCartao(dataCompra, diaFechamento, numero);
                    }
                    else if (pagoHoje)
                    {
                        vencimento = DateTime.Today;
                    }
                    else
                    {
                        vencimento = vencimentos![numero - 1];
                    }

                    // Movimento na conta bancária (PIX e débito em conta), um por parcela
                    int? idMovto = null;
                    if (gravaMovimento)
                    {
                        // Pago hoje: data de hoje e conciliado. Senão: data do vencimento e não conciliado.
                        DateTime dataMovto = pagoHoje ? DateTime.Today : vencimento;

                        idMovto = tsql.ExecuteScalar<int>(Comando(@"
                            insert into conta_bancaria_movto (id_conta_bancaria, data, tipo_movimento, tipo_opercao, conciliado, valor)
                            values (@id_conta_bancaria, @data, 'D', @tipo_opercao, @conciliado, @valor);
                            select cast(scope_identity() as int);",
                            TSQL.Par("@id_conta_bancaria", p.IdContaBancaria),
                            TSQL.Par("@data", dataMovto),
                            TSQL.Par("@tipo_opercao", tipoOperacao),
                            TSQL.Par("@conciliado", pagoHoje),
                            TSQL.Par("@valor", valor)));
                    }

                    // Fatura do cartão (busca; se não existir, cria), uma por vencimento
                    int? idFatura = null;
                    if (ehCartao)
                    {
                        idFatura = BuscarOuCriarFatura(tsql, p.IdCartao!.Value, vencimento);
                    }

                    int idParc = tsql.ExecuteScalar<int>(Comando(@"
                        insert into cf_parc (id_cf_cab, numero, id_conta_bancaria_movto, id_fatura, valor, vencimento)
                        values (@id_cf_cab, @numero, @id_movto, @id_fatura, @valor, @vencimento);
                        select cast(scope_identity() as int);",
                        TSQL.Par("@id_cf_cab", idCab),
                        TSQL.Par("@numero", numero),
                        TSQL.Par("@id_movto", idMovto),
                        TSQL.Par("@id_fatura", idFatura),
                        TSQL.Par("@valor", valor),
                        TSQL.Par("@vencimento", vencimento)));

                    // 3) Plano de conta da parcela (100% do valor da parcela)
                    tsql.ExecuteNonQuery(Comando(@"
                        insert into cf_parc_plano_conta (id_plano_conta, id_cf_parc, valor)
                        values (@id_plano_conta, @id_cf_parc, @valor)",
                        TSQL.Par("@id_plano_conta", p.IdPlanoConta),
                        TSQL.Par("@id_cf_parc", idParc),
                        TSQL.Par("@valor", valor)));
                }

                tsql.Close(); // confirma tudo (commit)
            }
        }

        // Procura a fatura do cartão com o vencimento informado; se não existir, cria.
        // Roda dentro da transação da compra.
        private static int BuscarOuCriarFatura(TSQL tsql, int idCartao, DateTime vencimento)
        {
            int idFatura = tsql.ExecuteScalar<int>(Comando(@"
                select top 1 id_fatura
                  from fatura
                 where id_cartao = @id_cartao
                   and data_vencimento = @vencimento
                 order by id_fatura",
                TSQL.Par("@id_cartao", idCartao),
                TSQL.Par("@vencimento", vencimento)));

            if (idFatura != 0)
            {
                return idFatura;
            }

            return tsql.ExecuteScalar<int>(Comando(@"
                insert into fatura (id_cartao, data_vencimento)
                values (@id_cartao, @vencimento);
                select cast(scope_identity() as int);",
                TSQL.Par("@id_cartao", idCartao),
                TSQL.Par("@vencimento", vencimento)));
        }

        private static SqlCommand Comando(string sql, params SqlParameter[] par)
        {
            SqlCommand cmd = new SqlCommand(sql);
            cmd.Parameters.AddRange(par);
            return cmd;
        }

        private static void ValidarCompra(SaidasParametros p)
        {
            if (string.IsNullOrWhiteSpace(p.Descricao))
            {
                throw new RegraNegocioException("Informe a descrição da saída.");
            }

            if (p.Total <= 0)
            {
                throw new RegraNegocioException("O total deve ser maior que zero.");
            }

            if (p.QtdParcelas < 1)
            {
                throw new RegraNegocioException("A quantidade de parcelas deve ser no mínimo 1.");
            }

            if (p.IdPlanoConta <= 0)
            {
                throw new RegraNegocioException("Selecione o plano de conta.");
            }

            switch (p.TipoSaida)
            {
                case TipoSaida.CARTAO_CREDITO:
                    if (p.IdCartao == null)
                    {
                        throw new RegraNegocioException("Selecione o cartão de crédito.");
                    }
                    break;

                case TipoSaida.DEBITO_EM_CONTA:
                    if (p.IdContaBancaria == null)
                    {
                        throw new RegraNegocioException("Selecione a conta bancária para o débito em conta.");
                    }
                    break;

                case TipoSaida.PIX:
                    if (p.IdContaBancaria == null)
                    {
                        throw new RegraNegocioException("Selecione a conta bancária para o PIX.");
                    }

                    // PIX lançado com a data de hoje é um pagamento feito na hora: só pode ter 1 parcela
                    if (p.PixHoje && p.QtdParcelas != 1)
                    {
                        throw new RegraNegocioException("PIX lançado com a data de hoje só pode ter 1 parcela.");
                    }
                    break; 
            }
        }
    }
}
