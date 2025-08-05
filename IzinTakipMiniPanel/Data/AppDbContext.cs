using IzinTakipMiniPanel.Models;
using Microsoft.EntityFrameworkCore;

namespace IzinTakipMiniPanel.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<PermissionType> PermissionTypes { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<GeneralConfig> GeneralConfigs { get; set; }

    }
}
