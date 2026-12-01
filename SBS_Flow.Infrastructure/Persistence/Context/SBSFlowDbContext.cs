using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SBS_Flow.Domain.Entities;
using SBS_Flow.Infrastructure.Security.Authentication.Identity;

namespace SBS_Flow.Infrastructure.Persistence.Context
{
    public sealed class SBSFlowDbContext(
    DbContextOptions<SBSFlowDbContext> options)
    : IdentityDbContext<AppUser, AppRole, string>(options)
    {
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<ServiceOrder> ServiceOrders => Set<ServiceOrder>();
        public DbSet<ServiceExpense> ServiceExpenses => Set<ServiceExpense>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(SBSFlowDbContext).Assembly);
        }
    }
}
