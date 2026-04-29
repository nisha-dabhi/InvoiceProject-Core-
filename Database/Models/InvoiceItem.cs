using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Database.Models
{
    public class InvoiceItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int InvoiceId { get; set; }
        [Required]
        public string InvoiceNo { get; set; } = string.Empty;

        public int? CompId { get; set; }

        public int? ClientId { get; set; }

        public int? ProdId { get; set; }
        [Required]
        public string ProductName { get; set; }
        [Required]
        public int Quantity { get; set; }
        [Required]
        public decimal Price { get; set; }
        public int Disc { get; set; }
        public int Tax { get; set; }
        [Required]
        public decimal Amount { get; set; }


        [ForeignKey(nameof(InvoiceId))]
        public Invoice? Invoice { get; set; }

        [ForeignKey(nameof(ClientId))]
        public Client? Client { get; set; }

        [ForeignKey(nameof(CompId))]
        public Company? Company { get; set; }

        [ForeignKey(nameof(ProdId))]
        public Product? Product { get; set; }

    }
}
