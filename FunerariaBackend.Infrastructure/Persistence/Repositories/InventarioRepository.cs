using Microsoft.EntityFrameworkCore;
using FunerariaBackend.Domain.Entities;
using FunerariaBackend.Domain.Interfaces;
using FunerariaBackend.Infrastructure.Persistence;

namespace FunerariaBackend.Infrastructure.Persistence.Repositories;

public class InventarioRepository : IInventarioRepository
{
    private readonly AppDbContext _context;

    public InventarioRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<InventarioSucursal?> ObtenerAsync(int sucursalId, int productoId, CancellationToken ct = default)
    {
        return await _context.InventariosSucursales
            .Include(i => i.Sucursal)
            .Include(i => i.Producto)
            .FirstOrDefaultAsync(i => i.SucursalId == sucursalId && i.ProductoId == productoId, ct);
    }

    public async Task<IReadOnlyList<InventarioSucursal>> ObtenerPorSucursalAsync(int sucursalId, CancellationToken ct = default)
    {
        return await _context.InventariosSucursales
            .Include(i => i.Producto)
            .Include(i => i.Sucursal)
            .Where(i => i.SucursalId == sucursalId)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<InventarioSucursal>> ObtenerTodosAsync(CancellationToken ct = default)
    {
        return await _context.InventariosSucursales
            .Include(i => i.Producto)
            .Include(i => i.Sucursal)
            .ToListAsync(ct);
    }

    public async Task<InventarioSucursal> AgregarAsync(InventarioSucursal inventario, CancellationToken ct = default)
    {
        await _context.InventariosSucursales.AddAsync(inventario, ct);
        await _context.SaveChangesAsync(ct);
        return inventario;
    }

    public async Task ActualizarAsync(InventarioSucursal inventario, CancellationToken ct = default)
    {
        _context.InventariosSucursales.Update(inventario);
        await _context.SaveChangesAsync(ct);
    }
}