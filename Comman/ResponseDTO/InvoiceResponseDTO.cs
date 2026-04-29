using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.ResponseDTO
{
    public class InvoiceResponseDTO
    {
        public int Id { get; set; }  

        public string InvoiceNo { get; set; } = string.Empty;

        public DateOnly Date { get; set; }
        public DateOnly DueDate { get; set; }

        public int TotalAmount { get; set; }

        public int? ClientId { get; set; }
        public int? CompId { get; set; }
    }
}
