using FarmCentral.Api.Users;
using FarmCentral.Application;
using FarmCentral.Infrastructure;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddSingleton<InMemoryUserStore>();
builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("FarmCentralFrontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173", "http://127.0.0.1:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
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
app.UseCors("FarmCentralFrontend");
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new
{
    status = "Healthy",
    service = "FarmCentral.Api",
    timestamp = DateTimeOffset.UtcNow
})).WithName("HealthCheck").WithTags("Health");

app.Run();

public partial class Program { }
