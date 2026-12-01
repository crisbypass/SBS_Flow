using Microsoft.Extensions.Options;

namespace SBS_Flow.Infrastructure.Security.Authentication.Identity
{
    public sealed class IdentitySeedOptionsValidator
    : IValidateOptions<IdentitySeedOptions>
    {
        public ValidateOptionsResult Validate(
            string? name,
            IdentitySeedOptions options)
        {
            ArgumentNullException.ThrowIfNull(options);

            var failures = new List<string>();

            ValidateRoles(options, failures);
            ValidateUsers(options, failures);

            return failures.Count > 0
                ? ValidateOptionsResult.Fail(failures)
                : ValidateOptionsResult.Success;
        }

        private static void ValidateRoles(
            IdentitySeedOptions options,
            List<string> failures)
        {
            var roleNames = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            var roleIds = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            foreach (var role in options.Roles)
            {
                if (string.IsNullOrWhiteSpace(role.Id))
                    failures.Add("A role must have a valid Id.");

                else if (!roleIds.Add(role.Id))
                    failures.Add($"Duplicate role Id: '{role.Id}'.");

                if (string.IsNullOrWhiteSpace(role.Name))
                    failures.Add("A role must have a valid Name.");

                else if (!roleNames.Add(role.Name))
                    failures.Add($"Duplicate role Name: '{role.Name}'.");

                var claims = new HashSet<string>();

                foreach (var claim in role.Claims)
                {
                    if (string.IsNullOrWhiteSpace(claim.Type))
                        failures.Add(
                            $"Role '{role.Name}' contains a claim without Type.");

                    if (string.IsNullOrWhiteSpace(claim.Value))
                        failures.Add(
                            $"Role '{role.Name}' contains a claim without Value.");

                    if (!string.IsNullOrWhiteSpace(claim.Type) &&
                        !string.IsNullOrWhiteSpace(claim.Value))
                    {
                        var key = $"{claim.Type}\0{claim.Value}";

                        if (!claims.Add(key))
                        {
                            failures.Add(
                                $"Role '{role.Name}' contains duplicate claim " +
                                $"'{claim.Type}={claim.Value}'.");
                        }
                    }
                }
            }
        }

        private static void ValidateUsers(
            IdentitySeedOptions options,
            List<string> failures)
        {
            var userNames = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            var userIds = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            var roleNames = options.Roles
                .Where(role => !string.IsNullOrWhiteSpace(role.Name))
                .Select(role => role.Name)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var user in options.Users)
            {
                if (string.IsNullOrWhiteSpace(user.Id))
                    failures.Add("A user must have a valid Id.");

                else if (!userIds.Add(user.Id))
                    failures.Add($"Duplicate user Id: '{user.Id}'.");

                if (string.IsNullOrWhiteSpace(user.UserName))
                    failures.Add("A user must have a valid UserName.");

                else if (!userNames.Add(user.UserName))
                    failures.Add(
                        $"Duplicate user UserName: '{user.UserName}'.");

                if (string.IsNullOrWhiteSpace(user.Email))
                    failures.Add(
                        $"User '{user.UserName}' must have a valid Email.");

                if (string.IsNullOrWhiteSpace(user.Password))
                    failures.Add(
                        $"User '{user.UserName}' must have a Password.");

                foreach (var roleName in user.Roles)
                {
                    if (!roleNames.Contains(roleName))
                    {
                        failures.Add(
                            $"User '{user.UserName}' references unknown role " +
                            $"'{roleName}'.");
                    }
                }
            }
        }
    }
}
