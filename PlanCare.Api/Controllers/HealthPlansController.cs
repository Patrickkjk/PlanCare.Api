using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlanCare.Api.Data;
using PlanCare.Api.Dtos;

namespace PlanCare.Api.Controllers;

[ApiController]
[Route("api/health-plans")]
[Produces("application/json")]
public class HealthPlansController(PlanCareDbContext db) : ControllerBase
{
    /// <summary>
    /// Retorna o plano de saúde de um usuário a partir do nome e da empresa.
    /// </summary>
    /// <param name="name">Nome do usuário (ex.: Maria Silva)</param>
    /// <param name="company">Nome da empresa (ex.: Acme)</param>
    [HttpGet]
    [ProducesResponseType<HealthPlanResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<HealthPlanResponse>> GetByEmployee(
        [FromQuery] string name,
        [FromQuery] string company,
        CancellationToken ct)
    {
        var normalizedName = name.Trim().ToLower();
        var normalizedCompany = company.Trim().ToLower();

        var plan = await db.Employees
            .AsNoTracking()
            .Where(e => e.Name.ToLower() == normalizedName
                     && e.Company.Name.ToLower() == normalizedCompany)
            .Select(e => new HealthPlanResponse(
                e.HealthPlan.Id,
                e.HealthPlan.Name,
                e.HealthPlan.Coverage,
                e.HealthPlan.MonthlyPrice))
            .FirstOrDefaultAsync(ct);

        return plan is null
            ? NotFound(new ProblemDetails
            {
                Title = "Plano não encontrado",
                Detail = $"Nenhum usuário '{name}' encontrado na empresa '{company}'.",
                Status = StatusCodes.Status404NotFound
            })
            : Ok(plan);
    }
}