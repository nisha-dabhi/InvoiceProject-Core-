using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.ResponseDTO
{
    public class BillResponseDTO
    {
        public int Id { get; set; }
        public DateOnly Date { get; set; }
        public DateOnly DueDate { get; set; }
        public string CustomerName { get; set; }
        public string InvoiceNo { get; set; }
        public string CompanyName { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal? Disc { get; set; }
        public decimal? Tax { get; set; }
        public decimal Amount { get; set; }
        

        public int? CompId { get; set; }
        public int? CustoId { get; set; }
        public int? ProdId { get; set; }

        public string? CompanyPhone { get; set; }
        public string? CompanyEmail { get; set; }
        public string? CompanyAddress { get; set; }

        public string? CustomerBillTo { get; set; }
        public string? CustomerPhone { get; set; }
        public string? CustomerEmail { get; set; }
        public string? CustomerAddress { get; set; }
    }
}
