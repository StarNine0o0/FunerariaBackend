namespace FunerariaBackend.Models
{
    public class KardexMovimiento
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public Producto? Producto { get; set; }
        public int SucursalId { get; set; }
        public Sucursal? Sucursal { get; set; }
        public string TipoMovimiento { get; set; } = string.Empty; // "ENTRADA", "SALIDA_SERVICIO", "AJUSTE", "TRASPASO"
        public int Cantidad { get; set; }
        public int StockAnterior { get; set; }
        public int StockNuevo { get; set; }
        public string? Referencia { get; set; } // Ej: "FOL-2026-001" o "COMPRA-402"
        public DateTime Fecha { get; set; } = DateTime.Now;
        public string? Usuario { get; set; }
    }
}
