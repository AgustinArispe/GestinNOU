using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace GestionNOU.Models
{
    public class Gasto
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string Concepto {get; set;} = null!;
        public decimal Monto { get; set;} 
        public string Categoria { get; set;} = null!;
        public DateTime Fecha { get; set;} = DateTime.UtcNow;

        public DetallesFactura? Factura { get; set;}
    }

    public class DetallesFactura
    {
        public string? NumeroComprobante { get; set;}
        public string? RutaArchivoAdjunto {get; set;}
    }
}