using FunerariaBackend.Models;

namespace FunerariaBackend.DTOs.Producto;

public record CrearProductoDto(
    string Codigo,
    string Nombre,
    string? Medidas,
    TipoProducto Tipo,
    decimal CostoCompra,
    decimal PrecioVenta
);