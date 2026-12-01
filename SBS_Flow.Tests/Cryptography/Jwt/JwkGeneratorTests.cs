using SBS_Flow.Infrastructure.Security.Cryptography;
using Xunit.Abstractions;

namespace SBS_Flow.Tests.Cryptography.Jwt
{
    public class JwkGeneratorTests(ITestOutputHelper output)
    {
        private readonly ITestOutputHelper _output = output;

        [Fact]
        public void GenerateJwtSigningKey()
        {
            var jwk = JwtKeyGenerator.Generate();

            Assert.NotNull(jwk);
            Assert.NotEmpty(jwk);

            _output.WriteLine(jwk);
        }
    }
}
