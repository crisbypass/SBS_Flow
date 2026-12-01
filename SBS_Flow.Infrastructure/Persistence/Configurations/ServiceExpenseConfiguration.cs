using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SBS_Flow.Domain.Entities;

namespace SBS_Flow.Infrastructure.Persistence.Configurations
{
    public sealed class ServiceExpenseConfiguration
    : IEntityTypeConfiguration<ServiceExpense>
    {
        public void Configure(EntityTypeBuilder<ServiceExpense> builder)
        {
            builder.ToTable("ServiceExpenses");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Description)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(x => x.Category)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Amount)
                .HasPrecision(18, 2);

            builder.HasOne(x => x.ServiceOrder)
                .WithMany()
                .HasForeignKey(x => x.ServiceOrderId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
