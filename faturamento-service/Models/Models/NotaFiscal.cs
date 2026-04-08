namespace faturamento_service.Models
{
    public class NotaFiscal
    {
        public int Id { get; set; }
        public int Numero { get; set; }
        public string Status { get; set; } = "Aberta";

        public List<NotaFiscalItem> Itens { get; set; } = new();
    }
}