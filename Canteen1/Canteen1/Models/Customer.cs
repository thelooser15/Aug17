using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Canteen1.Models
{
    public class Customer
    {
        [Key]
        [Column("custId")]
        public int? custId { get; set; }
        public string? custName { get; set; }
        public string? custUserName { get; set; }
        public string? custPassword { get; set; } // Will be hashed
        public string? city { get; set; }
        public string? state { get; set; }
        public string? email { get; set; }
        public  string? mobileNo { get; set; }
    }
}
