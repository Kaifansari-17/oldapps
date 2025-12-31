using Microsoft.EntityFrameworkCore;
using OldApps.Models;

namespace OldApps.Data
{
    public class OldAppsDbContext : DbContext
    {
        public OldAppsDbContext(DbContextOptions<OldAppsDbContext> options):base(options) 
        {
        }

        public DbSet<AApp> _Apps { get; set; }
    }
}
