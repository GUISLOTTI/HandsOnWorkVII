namespace HandsOnWorkVII.Models
{
    public class Pagamento : Base
    {
        public decimal ValorPagamento { get; set; }
        public required Imovel Imovel { get; set; }
        public DateTime DataPagamento { get; set; }
    }
}
