using System.ComponentModel.DataAnnotations;

namespace InvoiceProject.DTO
{
    public class ClientRequestDTO
    {
        public string? ClientName { get; set; }
        [Required]
        public string BillTo { get; set; }
        [Required]
        public string Phone { get; set; }
        public string? Mobile { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Address { get; set; }

        public int? CompId { get; set; }
    }
}
