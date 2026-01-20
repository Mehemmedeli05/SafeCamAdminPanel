using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SafeCamAdminPanel.Models;

namespace SafeCamAdminPanel.Data
{
    public class SafeDbContextcs : IdentityDbContext<AppUser>
    {
        public SafeDbContextcs(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Team>Teams { get; set; }
    }
}
