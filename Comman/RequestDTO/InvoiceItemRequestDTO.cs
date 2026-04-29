using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.RequestDTO
{
    public class InvoiceItemRequestDTO
    {
        public int InvoiceId { get; set; }
        public string InvoiceNo { get; set; } = string.Empty;
        public int? CompId { get; set; }
        public int? ClientId { get; set; }
        public int? ProdId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public int Disc { get; set; }
        public int Tax { get; set; }
        public decimal Amount { get; set; }
    }
}
