using System.Linq.Expressions;
using FunerariaBackend.Domain.Entities;

namespace FunerariaBackend.Domain.Interfaces;

public interface IMovimientoInventarioRepository
{
    Task<IReadOnlyList<MovimientoInventario>> ObtenerAsync(
        int? productoId = null,
        int? sucursalId = null,
        TipoMovimientoInventario? tipoMovimiento = null,
        DateTime? fechaDesde = null,
        DateTime? fechaHasta = null,
        CancellationToken ct = default);

    Task<MovimientoInventario> AgregarAsync(MovimientoInventario movimiento, CancellationToken ct = default);
    Task<int> ContarAsync(Expression<Func<MovimientoInventario, bool>>? predicate = null, CancellationToken ct = default);
}