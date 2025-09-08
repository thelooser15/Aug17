using System.ComponentModel.DataAnnotations;

namespace cmsproject.Models
{
    public class Customer
    {
        [Key]

        public int CustId { get; set; }

        [MaxLength(30)]
        public string? CustName { get; set; }

        [MaxLength(30)]
        public string? CustUserName { get; set; }

        [MaxLength(256)]   // store hashed password
        public string? CustPassword { get; set; }

        [MaxLength(30)]
        public string? City { get; set; }

        [MaxLength(30)]
        public string? State { get; set; }

        [MaxLength(30)]
        public string? Email { get; set; }

        [MaxLength(20)]
        public string? MobileNo { get; set; }
    }
}
