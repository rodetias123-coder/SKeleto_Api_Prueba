using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace PortfolioApi.Services
{
    // Two independent signing keys on purpose: a client token and an admin token
    // are never interchangeable, so a leaked client secret can't be used to forge
    // an admin token (and vice versa). Same reasoning you'd want in any system that
    // has both an end-user surface and a privileged operator surface.
    public class TokenService
    {
        private readonly IConfiguration _configuration;

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerarTokenCliente(string clientId, TimeSpan duracion)
        {
            return GenerarToken(_configuration["Jwt:SecretKey"]!, new[]
            {
                new Claim(ClaimTypes.NameIdentifier, clientId),
                new Claim("scope", "client")
            }, duracion);
        }

        public string GenerarTokenAdmin(string adminUser, TimeSpan duracion)
        {
            return GenerarToken(_configuration["Jwt:AdminSecretKey"]!, new[]
            {
                new Claim(ClaimTypes.NameIdentifier, adminUser),
                new Claim("scope", "admin")
            }, duracion);
        }

        private string GenerarToken(string secretKey, Claim[] claims, TimeSpan duracion)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.Add(duracion),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
