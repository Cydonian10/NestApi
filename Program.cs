using MinimalNow.Features.Autores;
using MinimalNow.Features.Libros;
using MinimalNow.Database;
using Microsoft.EntityFrameworkCore;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        var problema = context.ProblemDetails;
        problema.Instance ??= context.HttpContext.Request.Path;
        problema.Extensions.TryAdd("traceId", context.HttpContext.TraceIdentifier);
        if (problema.Status == 500)
        {
            problema.Title = "Error interno del servidor";
            problema.Detail = "No se pudo completar la solicitud.";
            problema.Extensions["code"] = "Servidor.ErrorInterno";
        }
    };
});

builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IEliminarAutorUseCase, EliminarAutorUseCase>();
builder.Services.AddScoped<IValidator<CrearAutorDto>, CrearAutorValidator>();
builder.Services.AddScoped<ICrearAutorUseCase, CrearAutorUseCase>();
builder.Services.AddScoped<IListarAutoresUseCase, ListarAutoresUseCase>();
builder.Services.AddScoped<IObtenerAutorPorIdUseCase, ObtenerAutorPorIdUseCase>();
builder.Services.AddScoped<IListarAutoresConLibrosUseCase, ListarAutoresConLibrosUseCase>();
builder.Services.AddScoped<ICrearAutorConLibrosUseCase, CrearAutorConLibrosUseCase>();
builder.Services.AddScoped<IAgregarLibrosAutorUseCase, AgregarLibrosAutorUseCase>();
builder.Services.AddScoped<IValidator<AgregarLibrosAutorDto>, AgregarLibrosAutorValidator>();
builder.Services.AddScoped<IValidator<CrearAutorConLibrosDto>, CrearAutorConLibrosValidator>();

builder.Services.AddScoped<ICrearLibroUseCase, CrearLibroUseCase>();
builder.Services.AddScoped<IListarLibrosUseCase, ListarLibrosUseCase>();
builder.Services.AddScoped<IValidator<CrearLibroDto>, CrearLibroValidator>();

builder.Services.AddScoped<IAutorRepository, AutorRepository>();
builder.Services.AddScoped<ILibroRepository, LibroRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapAutoresEndpoints();
app.MapLibrosEndpoints();

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
