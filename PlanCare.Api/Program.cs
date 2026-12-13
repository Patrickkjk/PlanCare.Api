using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using PlanCare.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<PlanCareDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PlanCare")));

builder.Services.AddHealthChecks()
    .AddDbContextCheck<PlanCareDbContext>("postgres");

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "PlanCare API",
        Version = "v1",
        Description = "API para consulta de planos de saúde de usuários por empresa."
    });

    // Inclui os comentários /// na documentação
    var xmlFile = $"{typeof(Program).Assembly.GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFile));
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();