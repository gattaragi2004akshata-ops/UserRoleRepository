using Microsoft.EntityFrameworkCore;
using UserRoleProject.Model;

namespace UserRoleProject.Data
{
    public class AppDbContext : DbContext
    {
        public int Id { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
    }
}
