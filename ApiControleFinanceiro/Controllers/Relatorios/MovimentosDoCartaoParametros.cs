namespace ApiControleFinanceiro.Controllers.Relatorios
{
    public class MovimentosDoCartaoParametros
    {
        public int IdCartao { get; set; }
        public int Mes { get; set; }
        public int Ano { get; set; }
    }
}