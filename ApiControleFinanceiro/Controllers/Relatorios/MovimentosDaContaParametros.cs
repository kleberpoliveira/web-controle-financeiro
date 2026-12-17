namespace ApiControleFinanceiro.Controllers.Relatorios
{
    public class MovimentosDaContaParametros
    {
        public int IdContaBancaria { get; set; }
        public int Mes { get; set; }
        public int Ano { get; set; }
    }
}