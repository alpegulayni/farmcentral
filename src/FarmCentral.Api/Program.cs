using FarmCentral.Application;
using FarmCentral.Application.Abstractions;
using FarmCentral.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "FarmCentral API",
        Version = "v1",
        Description = "REST API for FarmCentral farm and livestock management."
    });
});
builder.Services.AddProblemDetails();

// Always register the DbContext so MediatR handlers can be constructed.
// The fallback matches the credentials in docker-compose.yml for local development.
// Production environments should provide ConnectionStrings__FarmCentral.
var connectionString = builder.Configuration.GetConnectionString("FarmCentral");
if (string.IsNullOrWhiteSpace(connectionString))
{
    connectionString = "Host=localhost;Port=5432;Database=farmcentral;Username=farmcentral;Password=local_dev_password";
}

builder.Services.AddDbContext<FarmCentralDbContext>(options =>
    options.UseNpgsql(connectionString));
builder.Services.AddScoped<IFarmCentralDbContext>(sp =>
    sp.GetRequiredService<FarmCentralDbContext>());

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "FarmCentral API v1");
        options.RoutePrefix = "swagger";
        options.DocumentTitle = "FarmCentral API Documentation";
    });
}

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new
{
    status = "Healthy",
    service = "FarmCentral.Api",
    timestamp = DateTimeOffset.UtcNow
})).WithName("HealthCheck").WithTags("Health");

app.Run();

public partial class Program { }
