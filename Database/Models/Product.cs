using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Database.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string ProductName { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public string Category { get; set; }
        [Required]
        public int Stock { get; set; }
        [Required]
        public string Status { get; set; }
        [Required]
        public decimal Price { get; set; }
        [JsonIgnore]
        public ICollection<Bill>? Bills { get; set; }

        public int? CompId { get; set; }

        [ForeignKey(nameof(CompId))]
        public Company? Company { get; set; }
    }
}
