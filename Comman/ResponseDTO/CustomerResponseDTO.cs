using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.ResponseDTO
{
    public class CustomerResponseDTO
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public string BillTo { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string CompanyName { get; set; }
        public int? CompId { get; set; }
    }
}
