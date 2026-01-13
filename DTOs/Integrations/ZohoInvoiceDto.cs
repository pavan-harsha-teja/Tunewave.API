/*namespace Tunewave.API.DTOs.Integrations;

public class ZohoInvoiceDto
{
    public int RegistrationId { get; set; }
    public decimal Amount { get; set; }
}*/
namespace Tunewave.API.DTOs.Integrations
{
    public class ZohoInvoiceItemDto
    {
        public string description { get; set; } = null!;
        public int Quantity { get; set; }
        public decimal Rate { get; set; }
    }

    public class ZohoInvoiceDto
    {
        public int RegistrationId { get; set; }
        public string CustomerId { get; set; } = null!;
        public List<ZohoInvoiceItemDto> Items { get; set; } = new();
        public string? Notes { get; set; }
    }
}
