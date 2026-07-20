using PaymentService.Api.Middleware;
using PaymentService.Application;
using PaymentService.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// ── Servicios ──────────────────────────────────────────
builder.Services.AddControllers();

// MediatR, FluentValidation y Behaviors (misma arquitectura que el e-commerce)
builder.Services.AddApplication();

// Repositorio en memoria
builder.Services.AddInfrastructure();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title       = "MiApp PaymentService",
        Version     = "v1",
        Description = "Segundo servicio del sistema distribuido — procesa pagos del e-commerce. " +
                      "Regla: aprueba montos menores a 100.000; rechaza el resto."
    });
});

// ── Pipeline ───────────────────────────────────────────
var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "MiApp PaymentService v1");
        c.RoutePrefix = string.Empty; // Swagger en la raíz
    });
}

app.MapControllers();

app.Run();
