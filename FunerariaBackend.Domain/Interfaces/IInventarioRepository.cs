using FunerariaBackend.Domain.Entities;

namespace FunerariaBackend.Domain.Interfaces;

public interface IInventarioRepository
{
    Task<InventarioSucursal?> ObtenerAsync(int sucursalId, int productoId, CancellationToken ct = default);
    Task<IReadOnlyList<InventarioSucursal>> ObtenerPorSucursalAsync(int sucursalId, CancellationToken ct = default);
    Task<IReadOnlyList<InventarioSucursal>> ObtenerTodosAsync(CancellationToken ct = default);
    Task<InventarioSucursal> AgregarAsync(InventarioSucursal inventario, CancellationToken ct = default);
    Task ActualizarAsync(InventarioSucursal inventario, CancellationToken ct = default);
}