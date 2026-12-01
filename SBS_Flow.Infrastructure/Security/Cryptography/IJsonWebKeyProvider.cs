using Microsoft.IdentityModel.Tokens;

namespace SBS_Flow.Infrastructure.Security.Cryptography
{
    public interface IJsonWebKeyProvider
    {
        ECDsaSecurityKey GetSigningKey();

        ECDsaSecurityKey GetValidationKey();
    }
}
