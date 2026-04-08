using System.Text.Json.Serialization;

namespace faturamento_service.Models
{
    public class NotaFiscalItem
    {
        public int Id { get; set; }
        public int CodigoProduto { get; set; }
        public string DescricaoProduto { get; set; } = string.Empty;
        public int Quantidade { get; set; }

        public int NotaFiscalId { get; set; }

        [JsonIgnore]
        public NotaFiscal? NotaFiscal { get; set; }
    }
}