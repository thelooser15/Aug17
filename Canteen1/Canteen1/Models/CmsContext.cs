using Microsoft.EntityFrameworkCore;
using System.Numerics;

namespace Canteen1.Models
{
    public class CmsContext : DbContext
    {
        public CmsContext(DbContextOptions<CmsContext> options) : base(options) { }

        public DbSet<Customer> Customer { get; set; }
        public DbSet<Menu> Menu { get; set; }
        public DbSet<Orders> Orders { get; set; }
        public DbSet<Vendor> Vendors { get; set; }
        public DbSet<Wallet> Wallets { get; set; }
    }
}
