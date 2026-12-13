namespace PlanCare.Api.Models;

public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public int CompanyId { get; set; }
    public Company Company { get; set; } = null!;

    public int HealthPlanId { get; set; }
    public HealthPlan HealthPlan { get; set; } = null!;
}