namespace ApiControleFinanceiro.Controllers.Relatorios
{
    public class MoverParcelasParametros
    {
        public int IdCartao { get; set; }
        public List<int> IdsParcelas { get; set; } = new List<int>();
        public int Mes { get; set; }   // mês da fatura de destino
        public int Ano { get; set; }   // ano da fatura de destino
    }
}