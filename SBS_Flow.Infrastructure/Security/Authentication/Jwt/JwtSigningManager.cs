using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SBS_Flow.Infrastructure.Security.Cryptography;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace SBS_Flow.Infrastructure.Security.Authentication.Jwt
{
    public sealed class JwtSigningManager : IJwtSigningManager
    {
        private readonly JwkOptions _options;
        private readonly IJsonWebKeyProvider _keyProvider;

        public JwtSigningManager(
            IOptions<JwkOptions> options,
            IJsonWebKeyProvider keyProvider)
        {
            ArgumentNullException.ThrowIfNull(options);
            ArgumentNullException.ThrowIfNull(keyProvider);

            _options = options.Value;
            _keyProvider = keyProvider;

            if (string.IsNullOrWhiteSpace(_options.Issuer))
                throw new InvalidOperationException("JWT issuer is required.");

            if (string.IsNullOrWhiteSpace(_options.Audience))
                throw new InvalidOperationException("JWT audience is required.");

            if (_options.AccessTokenLifetimeMinutes <= 0)
                throw new InvalidOperationException(
                    "JWT lifetime must be greater than zero.");
        }

        public string CreateAccessToken(IEnumerable<Claim> claims)
        {
            ArgumentNullException.ThrowIfNull(claims);

            var now = DateTime.UtcNow;
            var expires = now.AddMinutes(
                _options.AccessTokenLifetimeMinutes);

            var tokenClaims = claims.ToList();

            tokenClaims.Add(new Claim(
                JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString()));

            tokenClaims.Add(new Claim(
                JwtRegisteredClaimNames.Iat,
                EpochTime.GetIntDate(now).ToString(
                    CultureInfo.InvariantCulture),
                ClaimValueTypes.Integer64));

            var credentials = new SigningCredentials(
                _keyProvider.GetSigningKey(),
                SecurityAlgorithms.EcdsaSha256);

            var token = new JwtSecurityToken(
                issuer: _options.Issuer,
                audience: _options.Audience,
                claims: tokenClaims,
                notBefore: now,
                expires: expires,
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
