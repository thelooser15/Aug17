using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Canteen1.Models
{
    public class Vendor
    {
        [Key]
        [Column("VendorId")]
        public int VendorId { get; set; }
        public string VendorName { get; set; }
        public string VendorUserName { get; set; }
        public string VendorPassword { get; set; } // Will hash same as Customer
        public string VendorEmail { get; set; }
        public string VendorMobile { get; set; }
    }
}
