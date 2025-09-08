using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Canteen1.Models
{
    public class Wallet
    {
        [Key]
        [Column("walletId")]
        public int walletId { get; set; }
        public int? custId { get; set; }
        public string walletType { get; set; }
        public decimal? walletAmount { get; set; }

        // Navigation Property
        public Customer Customer { get; set; }
    }
}
