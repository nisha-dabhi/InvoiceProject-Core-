using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.ResponseDTO
{
    public class BillInfoResponseDTO
    {
        public int Id { get; set; }
        public string InvoiceNo { get; set; } = string.Empty;
        public DateOnly Date { get; set; }
        public DateOnly DueDate { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;
        public decimal Amount { get; set; }

        public int? CompId { get; set; }
    }
}
