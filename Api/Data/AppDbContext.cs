using Microsoft.EntityFrameworkCore;

namespace PortfolioApi.Data
{
    // Deliberately schema-less: this project only demonstrates that the API can
    // connect to and hold a session against a relational database (connection
    // string wiring, EF Core lifecycle, pooling) — not what any real application
    // actually stores. HealthController.CheckDatabase() proves connectivity via
    // Database.CanConnectAsync(), which needs no DbSet at all.
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
    }
}
