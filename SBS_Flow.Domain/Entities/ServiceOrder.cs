using SBS_Flow.Domain.Enums;
using SBS_Flow.Domain.Exceptions;

namespace SBS_Flow.Domain.Entities
{
    public sealed class ServiceOrder
    {
        public Guid Id { get; private set; }

        public string Number { get; private set; } = string.Empty;

        public Guid CustomerId { get; private set; }

        public Customer Customer { get; private set; } = null!;

        public string Description { get; private set; } = string.Empty;

        public string? Location { get; private set; }

        public DateTimeOffset CreatedAt { get; private set; }

        public DateTimeOffset? ScheduledAt { get; private set; }

        public DateTimeOffset? CompletedAt { get; private set; }

        public ServiceOrderStatus Status { get; private set; }

        public decimal EstimatedAmount { get; private set; }

        public decimal? FinalAmount { get; private set; }

        private ServiceOrder() { }

        public ServiceOrder(
            string number,
            Guid customerId,
            string description,
            string? location,
            DateTimeOffset? scheduledAt,
            decimal estimatedAmount)
        {
            if (string.IsNullOrWhiteSpace(number))
                throw new DomainRuleException(
                    "O número da ordem é obrigatório.");

            if (customerId == Guid.Empty)
                throw new DomainRuleException(
                    "O cliente informado é inválido.");

            ValidateDescription(description);
            ValidateAmount(estimatedAmount);

            Id = Guid.NewGuid();
            Number = number.Trim();
            CustomerId = customerId;
            Description = description.Trim();
            Location = Normalize(location);
            ScheduledAt = scheduledAt;
            EstimatedAmount = estimatedAmount;
            CreatedAt = DateTimeOffset.UtcNow;
            Status = ServiceOrderStatus.Pending;
        }

        public void UpdateDetails(
            string description,
            string? location,
            DateTimeOffset? scheduledAt,
            decimal estimatedAmount)
        {
            EnsureOpen();

            ValidateDescription(description);
            ValidateAmount(estimatedAmount);

            Description = description.Trim();
            Location = Normalize(location);
            ScheduledAt = scheduledAt;
            EstimatedAmount = estimatedAmount;
        }

        public void Start()
        {
            if (Status != ServiceOrderStatus.Pending)
                throw new DomainRuleException(
                    "Somente ordens pendentes podem ser iniciadas.");

            Status = ServiceOrderStatus.InProgress;
        }

        public void Complete(decimal finalAmount)
        {
            if (Status != ServiceOrderStatus.InProgress)
                throw new DomainRuleException(
                    "Somente ordens em andamento podem ser concluídas.");

            ValidateAmount(finalAmount);

            FinalAmount = finalAmount;
            CompletedAt = DateTimeOffset.UtcNow;
            Status = ServiceOrderStatus.Completed;
        }

        public void Cancel()
        {
            if (Status is ServiceOrderStatus.Completed
                or ServiceOrderStatus.Cancelled)
            {
                throw new DomainRuleException(
                    "Esta ordem não pode mais ser cancelada.");
            }

            Status = ServiceOrderStatus.Cancelled;
        }

        private void EnsureOpen()
        {
            if (Status is ServiceOrderStatus.Completed
                or ServiceOrderStatus.Cancelled)
            {
                throw new DomainRuleException(
                    "Ordens encerradas não podem ser alteradas.");
            }
        }

        private static void ValidateDescription(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                throw new DomainRuleException(
                    "A descrição do serviço é obrigatória.");

            if (description.Length > 500)
                throw new DomainRuleException(
                    "A descrição deve ter no máximo 500 caracteres.");
        }

        private static void ValidateAmount(decimal amount)
        {
            if (amount < 0)
                throw new DomainRuleException(
                    "O valor informado não pode ser negativo.");
        }

        private static string? Normalize(string? value)
            => string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
    }
}
