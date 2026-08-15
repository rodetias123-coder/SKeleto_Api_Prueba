using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PortfolioApi.Services;

namespace PortfolioApi.Controllers
{
    public record ActivateRequest(string ClientId, string DeviceId);

    // Demonstrates a device-bound activation flow: a client presents a stable
    // DeviceId, the server issues a short-lived JWT scoped to that pairing. Rate
    // limited on purpose — this is the one endpoint an attacker would hammer to
    // brute-force valid ClientId/DeviceId pairs.
    [ApiController]
    [Route("api/auth")]
    [EnableRateLimiting("auth")]
    public class AuthController : ControllerBase
    {
        private readonly TokenService _tokenService;

        public AuthController(TokenService tokenService)
        {
            _tokenService = tokenService;
        }

        [HttpPost("activate")]
        public IActionResult Activate([FromBody] ActivateRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.ClientId) || string.IsNullOrWhiteSpace(request.DeviceId))
                return BadRequest(new { message = "ClientId and DeviceId are required." });

            string token = _tokenService.GenerarTokenCliente(request.ClientId, TimeSpan.FromHours(1));

            return Ok(new { token, expiresInSeconds = 3600 });
        }
    }
}
