using Microsoft.Extensions.Options;
using MongoDB.Driver;
using GestionNOU.Models;
namespace GestionNOU.Services;
public class GastoService
{
    private readonly IMongoCollection<Gasto> _gastosCollection;

    public GastoService(IOptions<DatabaseSettings> databaseSettings)
    {
        var mongoClient = new MongoClient(databaseSettings.Value.ConnectionString);
        var mongoDatabase = mongoClient.GetDatabase(databaseSettings.Value.DatabaseName);
        _gastosCollection = mongoDatabase.GetCollection<Gasto>(databaseSettings.Value.GastosCollectionName);
    }

    public async Task<List<Gasto>> GetGastosAsync() =>
        await _gastosCollection.Find(_ => true).ToListAsync();

    // Metodo asincrono para guardar un nuevo gasto
    public async Task CreateGastoAsync(Gasto nuevoGasto) =>
        await _gastosCollection.InsertOneAsync(nuevoGasto);

    //Metodo para generar el resumen por categoria
    public async Task<object> GetResumenPorCategoriaAsync()
    {
        var gastos = await _gastosCollection.Find(_ => true).ToListAsync();

        // 2. Usamos LINQ para agrupar y calcular
        var resumen = gastos
            .GroupBy(g => g.Categoria) // Agrupamos la lista por la propiedad 'Categoria'
            .Select(grupo => new       // Por cada grupo, creamos un objeto nuevo al vuelo
            {
                Categoria = grupo.Key, // La 'Key' es el nombre de la categoría (ej: "Comida")
                TotalGastado = grupo.Sum(g => g.Monto), // Sumamos todos los montos de ese grupo
                CantidadTransacciones = grupo.Count()   // Contamos cuántos tickets hay en esa categoría
            })
            .OrderByDescending(r => r.TotalGastado) // Ordenamos para que el mayor gasto quede arriba
            .ToList();

        return resumen;
    }
}
