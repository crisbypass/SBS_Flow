using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SBS_Flow.Infrastructure.Security.Authentication.Jwt;
using System.Security.Cryptography;

namespace SBS_Flow.Infrastructure.Security.Cryptography
{
    public sealed class JsonWebKeyProvider : IJsonWebKeyProvider, IDisposable
    {
        private readonly ECDsa _signingEcdsa;
        private readonly ECDsa _validationEcdsa;
        private readonly ECDsaSecurityKey _signingKey;
        private readonly ECDsaSecurityKey _validationKey;

        public JsonWebKeyProvider(IOptions<JwkOptions> options)
        {
            ArgumentNullException.ThrowIfNull(options);

            var jwk = options.Value.SigningKey;

            ValidateJwk(jwk);

            var x = Base64UrlEncoder.DecodeBytes(jwk.X);
            var y = Base64UrlEncoder.DecodeBytes(jwk.Y);
            var d = Base64UrlEncoder.DecodeBytes(jwk.D);

            if (x.Length != 32 || y.Length != 32 || d.Length != 32)
            {
                throw new InvalidOperationException(
                    "Invalid P-256 key parameter length.");
            }

            var publicParameters = new ECParameters
            {
                Curve = ECCurve.NamedCurves.nistP256,
                Q = new ECPoint
                {
                    X = x,
                    Y = y
                }
            };

            var privateParameters = new ECParameters
            {
                Curve = ECCurve.NamedCurves.nistP256,
                Q = new ECPoint
                {
                    X = x,
                    Y = y
                },
                D = d
            };

            _signingEcdsa = ECDsa.Create(privateParameters);

            _validationEcdsa = ECDsa.Create(publicParameters);

            _signingKey = new ECDsaSecurityKey(_signingEcdsa)
            {
                KeyId = jwk.Kid
            };

            _validationKey = new ECDsaSecurityKey(_validationEcdsa)
            {
                KeyId = jwk.Kid
            };
        }

        public ECDsaSecurityKey GetSigningKey()
        {
            return _signingKey;
        }

        public ECDsaSecurityKey GetValidationKey()
        {
            return _validationKey;
        }

        private static void ValidateJwk(SigningKeyOptions jwk)
        {
            ArgumentNullException.ThrowIfNull(jwk);

            if (jwk.Kty != "EC")
                throw new InvalidOperationException("Invalid JWK key type.");

            if (jwk.Crv != "P-256")
                throw new InvalidOperationException("Unsupported JWK curve.");

            if (jwk.Alg != "ES256")
                throw new InvalidOperationException("Unsupported JWK algorithm.");

            if (jwk.Use != "sig")
                throw new InvalidOperationException("Invalid JWK usage.");

            if (string.IsNullOrWhiteSpace(jwk.Kid) ||
                string.IsNullOrWhiteSpace(jwk.X) ||
                string.IsNullOrWhiteSpace(jwk.Y) ||
                string.IsNullOrWhiteSpace(jwk.D))
            {
                throw new InvalidOperationException(
                    "The JWK signing key is incomplete.");
            }
        }

        public void Dispose()
        {
            _signingEcdsa.Dispose();
            _validationEcdsa.Dispose();
        }
    }
}
