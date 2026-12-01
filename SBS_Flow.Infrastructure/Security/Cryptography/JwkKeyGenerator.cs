using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;

namespace SBS_Flow.Infrastructure.Security.Cryptography
{
    public static class JwtKeyGenerator
    {
        public static string Generate()
        {
            using var ecdsa = ECDsa.Create(
                ECCurve.NamedCurves.nistP256);

            var parameters = ecdsa.ExportParameters(
                includePrivateParameters: true);

            var key = new JsonWebKey
            {
                Kty = "EC",
                Crv = "P-256",
                X = Base64UrlEncoder.Encode(parameters.Q.X),
                Y = Base64UrlEncoder.Encode(parameters.Q.Y),
                D = Base64UrlEncoder.Encode(parameters.D),
                Kid = "sbs-flow-signing-key",
                Alg = SecurityAlgorithms.EcdsaSha256,
                Use = "sig"
            };

            return System.Text.Json.JsonSerializer.Serialize(
                key,
                new System.Text.Json.JsonSerializerOptions
                {
                    WriteIndented = true
                });
        }
    }
}
