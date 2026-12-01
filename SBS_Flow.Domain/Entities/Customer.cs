using SBS_Flow.Domain.Exceptions;

namespace SBS_Flow.Domain.Entities
{
    public sealed class Customer
    {
        public Guid Id { get; private set; }

        public string Name { get; private set; } = string.Empty;

        public string? Phone { get; private set; }

        public string? Email { get; private set; }

        public DateTimeOffset CreatedAt { get; private set; }

        private Customer() { }

        public Customer(
            string name,
            string? phone = null,
            string? email = null)
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTimeOffset.UtcNow;

            Update(name, phone, email);
        }

        public void Update(
            string name,
            string? phone,
            string? email)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainRuleException(
                    "O nome do cliente é obrigatório.");

            Name = name.Trim();
            Phone = Normalize(phone);
            Email = Normalize(email);
        }

        private static string? Normalize(string? value)
            => string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
    }
}
