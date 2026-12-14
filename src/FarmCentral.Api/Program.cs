using FarmCentral.Application;
using FarmCentral.Application.Abstractions;
using FarmCentral.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();

var connectionString = builder.Configuration.GetConnectionString("FarmCentral");
if (!string.IsNullOrWhiteSpace(connectionString))
{
    builder.Services.AddDbContext<FarmCentralDbContext>(options =>
        options.UseNpgsql(connectionString));
    builder.Services.AddScoped<IFarmCentralDbContext>(sp =>
        sp.GetRequiredService<FarmCentralDbContext>());
}

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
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
