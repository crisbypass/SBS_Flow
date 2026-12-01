using SBS_Flow.Domain.Exceptions;

namespace SBS_Flow.Domain.Entities
{
    public sealed class ServiceExpense
    {
        public Guid Id { get; private set; }

        public Guid ServiceOrderId { get; private set; }

        public ServiceOrder ServiceOrder { get; private set; } = null!;

        public string Description { get; private set; } = string.Empty;

        public string Category { get; private set; } = string.Empty;

        public decimal Amount { get; private set; }

        public DateTimeOffset IncurredAt { get; private set; }

        private ServiceExpense() { }

        public ServiceExpense(
            Guid serviceOrderId,
            string description,
            string category,
            decimal amount,
            DateTimeOffset incurredAt)
        {
            if (serviceOrderId == Guid.Empty)
                throw new DomainRuleException(
                    "A ordem de serviço é inválida.");

            if (string.IsNullOrWhiteSpace(description))
                throw new DomainRuleException(
                    "A descrição da despesa é obrigatória.");

            if (string.IsNullOrWhiteSpace(category))
                throw new DomainRuleException(
                    "A categoria da despesa é obrigatória.");

            if (amount <= 0)
                throw new DomainRuleException(
                    "O valor da despesa deve ser maior que zero.");

            Id = Guid.NewGuid();
            ServiceOrderId = serviceOrderId;
            Description = description.Trim();
            Category = category.Trim();
            Amount = amount;
            IncurredAt = incurredAt;
        }

        public void Update(
            string description,
            string category,
            decimal amount,
            DateTimeOffset incurredAt)
        {
            if (string.IsNullOrWhiteSpace(description))
                throw new DomainRuleException(
                    "A descrição da despesa é obrigatória.");

            if (string.IsNullOrWhiteSpace(category))
                throw new DomainRuleException(
                    "A categoria da despesa é obrigatória.");

            if (amount <= 0)
                throw new DomainRuleException(
                    "O valor da despesa deve ser maior que zero.");

            Description = description.Trim();
            Category = category.Trim();
            Amount = amount;
            IncurredAt = incurredAt;
        }
    }
}
