using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Canteen1.Models
{
    public class Orders
    {
        [Key]
        [Column("OrderId")]
        public int OrderId { get; set; }
        public int? custId { get; set; }
        public int? MenuId { get; set; }
        public int? VendorId { get; set; }
        public int? QtyOrd { get; set; }
        public decimal? BillAmount { get; set; }
        public string OrderStatus { get; set; }
        public string OrderComments { get; set; }

        // Navigation Properties
        public Customer Customer { get; set; }
        public Menu Menu { get; set; }
        public Vendor Vendor { get; set; }
    }
}
