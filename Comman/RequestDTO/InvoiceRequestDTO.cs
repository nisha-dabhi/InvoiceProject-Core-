using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.RequestDTO
{
    public class InvoiceRequestDTO
    {
        public string InvoiceNo { get; set; }
        [Required]
        public DateOnly Date { get; set; }
        public DateOnly DueDate { get; set; }
        [Required]
        public int TotalAmount { get; set; }
        public int? ClientId { get; set; }
        public int? CompId { get; set; }
    }
}
