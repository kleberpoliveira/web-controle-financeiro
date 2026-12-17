using ApiControleFinanceiro.Excecoes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ApiControleFinanceiro.Controllers.Relatorios
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovimentosDaContaController : ControllerBase
    {
        [HttpPost]
        public IActionResult GetExtrato([FromBody] MovimentosDaContaParametros jsonPar)
        {
            if (jsonPar.IdContaBancaria <= 0)
            {
                throw new RegraNegocioException("Selecione a conta bancária.");
            }

            if (jsonPar.Mes < 1 || jsonPar.Mes > 12 || jsonPar.Ano < 2000 || jsonPar.Ano > 2100)
            {
                throw new RegraNegocioException("Mês/ano inválido. Use o padrão MM/AAAA.");
            }

            DataTable tb = TSQL.SPToTable(
                GLO.Conexao.SqlServer,
                "sp_extrato_bancario",
                new SqlParameter("@id_conta_bancaria", jsonPar.IdContaBancaria),
                new SqlParameter("@mes", jsonPar.Mes),
                new SqlParameter("@ano", jsonPar.Ano));

            string jsonResult = Json.Convert.Serialize(tb);
            return Content(jsonResult, "application/json");
        }
    }
}