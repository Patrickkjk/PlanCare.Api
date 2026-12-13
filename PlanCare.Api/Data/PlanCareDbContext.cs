using Microsoft.EntityFrameworkCore;
using PlanCare.Api.Models;

namespace PlanCare.Api.Data;

public class PlanCareDbContext(DbContextOptions<PlanCareDbContext> options) : DbContext(options)
{
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<HealthPlan> HealthPlans => Set<HealthPlan>();
    public DbSet<Employee> Employees => Set<Employee>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Company>(e =>
        {
            e.Property(c => c.Name).HasMaxLength(150).IsRequired();
            e.HasIndex(c => c.Name).IsUnique();
        });

        modelBuilder.Entity<HealthPlan>(e =>
        {
            e.Property(p => p.Name).HasMaxLength(100).IsRequired();
            e.Property(p => p.Coverage).HasMaxLength(300).IsRequired();
            e.Property(p => p.MonthlyPrice).HasPrecision(10, 2);
        });

        modelBuilder.Entity<Employee>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(150).IsRequired();
            e.HasIndex(x => new { x.CompanyId, x.Name });
        });

        // Dados iniciais para testar
        modelBuilder.Entity<HealthPlan>().HasData(
            new HealthPlan { Id = 1, Name = "Plano Básico", Coverage = "Consultas e exames simples", MonthlyPrice = 199.90m },
            new HealthPlan { Id = 2, Name = "Plano Standard", Coverage = "Consultas, exames e internação", MonthlyPrice = 349.90m },
            new HealthPlan { Id = 3, Name = "Plano Premium", Coverage = "Cobertura completa nacional", MonthlyPrice = 599.90m });

        modelBuilder.Entity<Company>().HasData(
            new Company { Id = 1, Name = "Acme" },
            new Company { Id = 2, Name = "Globex" });

        modelBuilder.Entity<Employee>().HasData(
            new Employee { Id = 1, Name = "Maria Silva", CompanyId = 1, HealthPlanId = 2 },
            new Employee { Id = 2, Name = "João Souza", CompanyId = 1, HealthPlanId = 1 },
            new Employee { Id = 3, Name = "Ana Lima", CompanyId = 2, HealthPlanId = 3 });
    }
}