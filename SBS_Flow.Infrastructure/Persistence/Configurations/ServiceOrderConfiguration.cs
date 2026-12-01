using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SBS_Flow.Domain.Entities;

namespace SBS_Flow.Infrastructure.Persistence.Configurations
{
    public sealed class ServiceOrderConfiguration
    : IEntityTypeConfiguration<ServiceOrder>
    {
        public void Configure(EntityTypeBuilder<ServiceOrder> builder)
        {
            builder.ToTable("ServiceOrders");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Number)
                .IsRequired()
                .HasMaxLength(30);

            builder.HasIndex(x => x.Number)
                .IsUnique();

            builder.Property(x => x.Description)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(x => x.Location)
                .HasMaxLength(250);

            builder.Property(x => x.Status)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.EstimatedAmount)
                .HasPrecision(18, 2);

            builder.Property(x => x.FinalAmount)
                .HasPrecision(18, 2);

            builder.HasOne(x => x.Customer)
                .WithMany()
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
