using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.DTO
{
    public class BillRequestDTO
    {
        public DateOnly Date { get; set; }
        public DateOnly DueDate { get; set; }
        [Required]   public string CustomerName { get; set; }
        [Required]   public string InvoiceNo { get; set; }
        [Required]   public string CompanyName { get; set; }
        [Required]   public string ProductName { get; set; }
        [Required]   public int Quantity { get; set; }
        [Required]   public decimal Price { get; set; }
        public decimal? Disc { get; set; }
        public decimal? Tax { get; set; }
        [Required]   public decimal Amount { get; set; }


        public int? CompId { get; set; }
        public int? CustoId { get; set; }
        public int? ProdId { get; set; }
                
    }
}
