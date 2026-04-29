using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.ResponseDTO
{
    public class InvoiceItemResponseDTO
    {
        public int Id { get; set; }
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

        public DateOnly? Date {  get; set; }
        public DateOnly? DueDate { get; set; }
        public string? CompanyName { get; set; }
        public string? CompanyPhone { get; set; }
        public string? CompanyEmail { get; set; }
        public string? CompanyAddress { get; set; }

        public string? ClientBillTo { get; set; }
        public string? ClientPhone { get; set; }
        public string? ClientEmail { get; set; }
        public string? ClientAddress { get; set; }

    }
}