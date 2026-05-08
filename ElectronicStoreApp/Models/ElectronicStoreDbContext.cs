using ElectronicStoreMS.Models;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStoreMS.Models
{
    public class ElectronicStoreDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Sale> Sales { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;Database=ElectronicStoreDB;Trusted_Connection=True;");
        }
    }
}