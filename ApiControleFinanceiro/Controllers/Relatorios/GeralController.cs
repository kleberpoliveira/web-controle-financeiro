using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ApiControleFinanceiro.Controllers.Relatorios
{
    [Route("api/[controller]")]
    [ApiController]
    public class GeralController : ControllerBase
    {
        [HttpPost]
        public IActionResult GetRelatorio([FromBody] GeralParametros jsonPar)
        {
            DataTable tb = TSQL.SPToTable(GLO.Conexao.SqlServer, "sp_relatorio_geral", new SqlParameter("@data", jsonPar.Data));

            string jsonResult = Json.Convert.Serialize(tb);
            return Content(jsonResult, "application/json");
        }
    }
}