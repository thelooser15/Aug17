using cmsproject.Models;
using Microsoft.EntityFrameworkCore;

namespace cmsproject.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Customer> Customers => Set<Customer>();
    }
}
