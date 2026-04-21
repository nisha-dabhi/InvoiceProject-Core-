using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace InvoiceProject.Models
{
    public class Company
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string CompanyName { get; set; }
        [Required]
        public string Phone { get; set; }
        [Required]
        public string Email { get; set; }
        [Required] 
        public string Address { get; set; }

        [JsonIgnore]
        public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
        [JsonIgnore]
        public ICollection<Client> Clients { get; set; }
        [JsonIgnore]
        public ICollection<InvoiceItem> InvoiceItems { get; set; }
        [JsonIgnore]   
        public ICollection<Bill>? Bills { get; set; }

    }
}
