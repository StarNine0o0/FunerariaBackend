namespace FunerariaBackend.DTOs.Inventario;

public record ProductoExistenciaDto(
    int Id,
    string Codigo,
    string Nombre,
    string Categoria, // "Ataúdes", "Urnas", "Insumos", "Equipos en Renta"
    int StockGuerrero,
    int StockCuauhtemoc,
    int StockTotal,
    int StockMinimo,
    decimal CostoCompra,
    decimal PrecioVenta,
    bool Activo
);