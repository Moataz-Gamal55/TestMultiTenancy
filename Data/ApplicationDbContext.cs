using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DynamicConnectionString.Data;

public class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options, 
    IConnectionStringResolver connectionStringResolver
) : IdentityDbContext(options)
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured) return;

        var connectionString = connectionStringResolver.Resolve();
        optionsBuilder.UseSqlite(connectionString);
    }
}
