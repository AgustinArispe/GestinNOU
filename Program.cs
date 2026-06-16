using GestionNOU.Models;
using GestionNOU.Services;

var builder = WebApplication.CreateBuilder(args);

// Configuracion e inyeccion de dependencias 
builder.Services.Configure<DatabaseSettings>(
    builder.Configuration.GetSection("DatabaseSettings"));

// Inyectamos el servicio de gastos para que pueda ser utilizado en los endpoints
builder.Services.AddSingleton<GastoService>();

// Dejamos el CORS listo para cuando enchufemos el frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// =====================================
// MIDDLEWARES (Interceptores)
// =====================================
// ACÁ ESTABA EL DETALLE: Hay que decirle a la app que efectivamente USE la regla que creamos
app.UseCors("AllowAll"); 


// =====================================
// ENDPOINTS
// =====================================

app.MapGet("/api/ping", () => "¡La API de GestionNOU está viva y responde!");

// GET: Traer todos los gastos (Agregamos /api/)
app.MapGet("/api/gastos", async (GastoService gastoService) =>
{
    var gastos = await gastoService.GetGastosAsync();
    return Results.Ok(gastos);
});

app.MapGet("/api/gasts/resumen", async (GastoService gastoService) =>
{
    var resumen = await gastoService.GetResumenPorCategoriaAsync();
    return Results.Ok(resumen);
})

// POST: Crear un nuevo gasto (Agregamos /api/)
app.MapPost("/api/gastos", async (GastoService gastoService, Gasto nuevoGasto) =>
{
    await gastoService.CreateGastoAsync(nuevoGasto);
    return Results.Created($"/api/gastos/{nuevoGasto.Id}", nuevoGasto);
});

app.Run();