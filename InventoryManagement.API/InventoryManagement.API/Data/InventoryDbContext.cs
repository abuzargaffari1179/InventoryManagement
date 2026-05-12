using InventoryManagement.API.Model;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Data
{
    public class InventoryDbContext : DbContext
    {
        public InventoryDbContext(DbContextOptions<InventoryDbContext> options)
            : base(options)
        {
        }
        public DbSet<Item> Items { get; set; }
        public DbSet<UserDetails> Users { get; set; }
        public DbSet<CategoryMaster> Categories { get; set; }
        public DbSet<UnitMaster> Units { get; set; }
        public DbSet<CategoryAssignMaster> CategoryAssigns { get; set; }
        public DbSet<ItemAssignMaster> ItemAssigns { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<BrandMaster> Brands { get; set; }
    }
}