using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace PortfolioApi.Controllers
{
    // Demonstrates the caching pattern behind any near-static lookup: cheap to
    // compute, read far more often than it changes, safe to serve slightly stale.
    // Program.cs caps IMemoryCache at a fixed SizeLimit, which means every single
    // Set() call across the whole app MUST specify Size or it throws at runtime —
    // an easy thing to miss on a new endpoint months later, so it's called out
    // here deliberately rather than left implicit.
    [ApiController]
    [Route("api/secure")]
    [Authorize]
    public class SecureDataController : ControllerBase
    {
        private const string CacheKey = "secure:config";
        private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);
        private const long EstimatedEntrySize = 1024;

        private readonly IMemoryCache _cache;

        public SecureDataController(IMemoryCache cache)
        {
            _cache = cache;
        }

        [HttpGet("config")]
        public IActionResult GetConfig()
        {
            if (!_cache.TryGetValue(CacheKey, out object? config))
            {
                config = new { featureFlags = new[] { "example-flag-a", "example-flag-b" }, refreshedAtUtc = DateTime.UtcNow };

                _cache.Set(CacheKey, config, new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = CacheDuration,
                    Size = EstimatedEntrySize
                });
            }

            return Ok(config);
        }
    }
}
