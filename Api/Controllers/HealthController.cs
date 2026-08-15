using Microsoft.AspNetCore.Mvc;
using PortfolioApi.Data;

namespace PortfolioApi.Controllers
{
    // Reports connectivity only — never schema, row counts, or table names. A
    // health endpoint is public-ish by nature (load balancers, uptime monitors
    // hit it unauthenticated), so it has to stay strictly a yes/no signal.
    [ApiController]
    [Route("api/health")]
    public class HealthController : ControllerBase
    {
        private readonly AppDbContext _db;

        public HealthController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("database")]
        public async Task<IActionResult> Database()
        {
            bool canConnect = await _db.Database.CanConnectAsync();

            return canConnect
                ? Ok(new { status = "connected" })
                : StatusCode(StatusCodes.Status503ServiceUnavailable, new { status = "disconnected" });
        }
    }
}
