using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using FunerariaBackend.Domain.Entities;
using FunerariaBackend.Domain.Interfaces;
using FunerariaBackend.Infrastructure.Persistence;

namespace FunerariaBackend.Infrastructure.Persistence.Repositories;

public class MovimientoInventarioRepository : IMovimientoInventarioRepository
{
    private readonly AppDbContext _context;

    public MovimientoInventarioRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<MovimientoInventario>> ObtenerAsync(
        int? productoId = null,
        int? sucursalId = null,
        FunerariaBackend.Domain.Entities.TipoMovimientoInventario? tipoMovimiento = null,
        DateTime? fechaDesde = null,
        DateTime? fechaHasta = null,
        CancellationToken ct = default)
    {
        var query = _context.MovimientosInventario
            .Include(m => m.Sucursal)
            .Include(m => m.Producto)
            .AsQueryable();

        if (productoId.HasValue)
            query = query.Where(m => m.ProductoId == productoId.Value);

        if (sucursalId.HasValue)
            query = query.Where(m => m.SucursalId == sucursalId.Value);

        if (tipoMovimiento.HasValue)
            query = query.Where(m => m.TipoMovimiento == tipoMovimiento.Value);

        if (fechaDesde.HasValue)
            query = query.Where(m => m.Fecha >= fechaDesde.Value);

        if (fechaHasta.HasValue)
            query = query.Where(m => m.Fecha <= fechaHasta.Value);

        return await query
            .OrderByDescending(m => m.Fecha)
            .ToListAsync(ct);
    }

    public async Task<MovimientoInventario> AgregarAsync(MovimientoInventario movimiento, CancellationToken ct = default)
    {
        await _context.MovimientosInventario.AddAsync(movimiento, ct);
        await _context.SaveChangesAsync(ct);
        return movimiento;
    }

    public async Task<int> ContarAsync(Expression<Func<MovimientoInventario, bool>>? predicate = null, CancellationToken ct = default)
    {
        if (predicate is null)
            return await _context.MovimientosInventario.CountAsync(ct);
        return await _context.MovimientosInventario.CountAsync(predicate, ct);
    }
}