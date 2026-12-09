using FunerariaBackend.Application.DTOs;
using FunerariaBackend.Domain.Entities;

namespace FunerariaBackend.Application.Interfaces;

public interface IProductoService
{
    Task<IReadOnlyList<Producto>> ObtenerTodosActivosAsync(CancellationToken ct = default);
    Task<Producto?> ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<Producto> CrearAsync(CrearProductoCommand command, CancellationToken ct = default);
    Task<Producto> ActualizarAsync(int id, CrearProductoCommand command, CancellationToken ct = default);
}

public record CrearProductoCommand(
    string Codigo,
    string Nombre,
    string Medidas,
    TipoProducto Tipo,
    decimal CostoCompra,
    decimal PrecioVenta
);