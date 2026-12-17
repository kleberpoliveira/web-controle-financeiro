using System.Text.Json.Serialization;

namespace ApiControleFinanceiro.Controllers.Saidas
{
  
    public enum TipoSaida
    {
        CARTAO_CREDITO,
        DEBITO_EM_CONTA,
        PIX,
        BOLETO,
        OUTRO
    }

    public class SaidasParametros
    {// Mantida como string no formato DD/MM/AAAA; o controller converte para DateTime
        public string Data { get; set; } = null!;
        public string Descricao { get; set; } = null!;
        public decimal Total { get; set; }
        public int IdPlanoConta { get; set; }

        // Aceita o texto "CARTAO_CREDITO", "DEBITO_EM_CONTA", "PIX" ou "OUTRO" vindo do front
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public TipoSaida TipoSaida { get; set; }

        // Só usado quando TipoDeSaida = CARTAO_CREDITO
        public int? IdCartao { get; set; }

        // Só usado quando TipoDeSaida = DEBITO_EM_CONTA ou PIX
        public int? IdContaBancaria { get; set; }

        // Só usado no PIX: true = pagamento feito hoje (movimento com a data de hoje, conciliado);
        // false = movimento na data de vencimento da parcela, não conciliado
        public bool PixHoje { get; set; }

        public int QtdParcelas { get; set; }        

        // Vencimento de cada parcela (DD/MM/AAAA). Usado em todos os tipos, exceto cartão de crédito e PIX a Vista
        public List<string>? Vencimentos { get; set; }
    }
}
