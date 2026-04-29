using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.ResponseDTO
{
    public class ProductResponseDTO
    {
        public int Id { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public int Stock { get; set; }
        public string Status { get; set; }
        public decimal Price { get; set; }
        public int? CompId { get; set; }       
    }
}
