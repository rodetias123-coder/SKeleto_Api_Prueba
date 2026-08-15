using System.Security.Cryptography;
using System.Text;

namespace PortfolioApi.Services
{
    // Per-request signing on top of JWT: the bearer token proves who you are, this
    // proves the request body wasn't tampered with in transit or replayed with a
    // different payload under a stolen token. The signing secret is derived
    // per-session (never the raw JWT key itself), so a signature leak alone
    // doesn't let anyone forge new tokens.
    public static class HmacSignatureValidator
    {
        public static string Firmar(string payload, string secreto)
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(secreto);
            byte[] payloadBytes = Encoding.UTF8.GetBytes(payload);

            using var hmac = new HMACSHA256(keyBytes);
            byte[] hash = hmac.ComputeHash(payloadBytes);
            return Convert.ToHexString(hash);
        }

        // Always compare in constant time — a naive == leaks how many leading
        // bytes matched via response timing, turning signature guessing into a
        // byte-at-a-time oracle attack.
        public static bool EsValida(string payload, string secreto, string firmaRecibida)
        {
            string firmaEsperada = Firmar(payload, secreto);

            byte[] esperadaBytes = Encoding.UTF8.GetBytes(firmaEsperada);
            byte[] recibidaBytes = Encoding.UTF8.GetBytes(firmaRecibida ?? string.Empty);

            return CryptographicOperations.FixedTimeEquals(esperadaBytes, recibidaBytes);
        }
    }
}
