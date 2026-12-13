namespace PlanCare.Api.Dtos;

public record HealthPlanResponse(
    int Id,
    string Name,
    string Coverage,
    decimal MonthlyPrice);