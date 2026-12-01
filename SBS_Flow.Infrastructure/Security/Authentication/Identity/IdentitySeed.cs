using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace SBS_Flow.Infrastructure.Security.Authentication.Identity
{
    public sealed class IdentitySeed
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly IdentitySeedOptions _options;

        public IdentitySeed(
            UserManager<AppUser> userManager,
            RoleManager<AppRole> roleManager,
            IOptions<IdentitySeedOptions> options)
        {
            ArgumentNullException.ThrowIfNull(userManager);
            ArgumentNullException.ThrowIfNull(roleManager);
            ArgumentNullException.ThrowIfNull(options);

            _userManager = userManager;
            _roleManager = roleManager;
            _options = options.Value;
        }

        public async Task InitializeAsync(
            CancellationToken cancellationToken = default)
        {
            await SeedRolesAsync();
            await SeedUsersAsync();
        }

        private async Task SeedRolesAsync()
        {
            foreach (var roleOptions in _options.Roles)
            {
                var role = await _roleManager.FindByNameAsync(roleOptions.Name);

                if (role is null)
                {
                    role = new AppRole
                    {
                        Id = roleOptions.Id,
                        Name = roleOptions.Name
                    };

                    var result = await _roleManager.CreateAsync(role);

                    EnsureSuccess(result, $"creating role '{roleOptions.Name}'");
                }

                var existingClaims = await _roleManager.GetClaimsAsync(role);

                foreach (var claimOptions in roleOptions.Claims)
                {
                    var exists = existingClaims.Any(claim =>
                        claim.Type == claimOptions.Type &&
                        claim.Value == claimOptions.Value);

                    if (exists)
                        continue;

                    var result = await _roleManager.AddClaimAsync(
                        role,
                        new System.Security.Claims.Claim(
                            claimOptions.Type,
                            claimOptions.Value));

                    EnsureSuccess(result,
                        $"adding claim '{claimOptions.Type}={claimOptions.Value}' to role '{roleOptions.Name}'");
                }
            }
        }

        private async Task SeedUsersAsync()
        {
            foreach (var userOptions in _options.Users)
            {
                var user = await _userManager.FindByNameAsync(userOptions.UserName);

                if (user is null)
                {
                    user = new AppUser
                    {
                        Id = userOptions.Id,
                        UserName = userOptions.UserName,
                        Email = userOptions.Email
                    };

                    var result = await _userManager.CreateAsync(
                        user,
                        userOptions.Password);

                    EnsureSuccess(result, $"creating user '{userOptions.UserName}'");
                }

                foreach (var roleName in userOptions.Roles)
                {
                    if (!await _roleManager.RoleExistsAsync(roleName))
                    {
                        throw new InvalidOperationException(
                            $"Role '{roleName}' referenced by user '{userOptions.UserName}' does not exist.");
                    }

                    if (await _userManager.IsInRoleAsync(user, roleName))
                        continue;

                    var result = await _userManager.AddToRoleAsync(user, roleName);

                    EnsureSuccess(result,
                        $"assigning role '{roleName}' to user '{userOptions.UserName}'");
                }
            }
        }

        private static void EnsureSuccess(
            IdentityResult result,
            string operation)
        {
            if (result.Succeeded)
                return;

            var errors = string.Join(
                "; ",
                result.Errors.Select(error =>
                    $"{error.Code}: {error.Description}"));

            throw new InvalidOperationException(
                $"Identity seed failed while {operation}. Errors: {errors}");
        }
    }
}
