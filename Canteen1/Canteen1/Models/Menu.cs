using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Canteen1.Models
{
    public class Menu
    {
        [Key]
        [Column("menuId")]
        public int menuId { get; set; }
        public string ItemName { get; set; }
        public string ItemType { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string? rating { get; set; }
    }
}
