using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InvoiceProject.Models
{
    public class BillInfo
    {
        [Key]
        public int Id { get; set; }
        public string InvoiceNo { get; set; } = string.Empty;
        public DateOnly Date { get; set; }
        public DateOnly DueDate { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;
        public decimal Amount { get; set; }

        public int? CompId { get; set; }

        [ForeignKey(nameof(CompId))]
        public Company? Company { get; set; }
    }
}
    