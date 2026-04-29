using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Database.Models
{
    public class Client
    {
        [Key]
        public int Id { get; set; }
        public string? ClientName { get; set; }
        public string BillTo { get; set; }
        public string Phone { get; set; }
        public string? Mobile { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public int? CompId { get; set; }

        [ForeignKey(nameof(CompId))]
        public Company? Company { get; set; }

    }
}
