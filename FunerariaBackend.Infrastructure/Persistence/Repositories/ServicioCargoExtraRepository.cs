using Microsoft.EntityFrameworkCore;
using FunerariaBackend.Domain.Entities;
using FunerariaBackend.Domain.Interfaces;
using FunerariaBackend.Infrastructure.Persistence;

namespace FunerariaBackend.Infrastructure.Persistence.Repositories;

public class ServicioCargoExtraRepository : Repository<ServicioCargoExtra>, IServicioCargoExtraRepository
{
    public ServicioCargoExtraRepository(AppDbContext context) : base(context) { }

    public async Task<ServicioFunerario?> ObtenerServicioConExtrasAsync(
        int servicioFunerarioId,
        CancellationToken ct = default)
    {
        return await _context.Set<ServicioFunerario>()
            .Include(s => s.Sucursal)
            .Include(s => s.Detalles).ThenInclude(d => d.Producto)
            .Include(s => s.Documentos)
            .Include(s => s.CargosExtras)
            .FirstOrDefaultAsync(s => s.Id == servicioFunerarioId, ct);
    }

    public async Task<IReadOnlyList<ServicioCargoExtra>> ObtenerPorServicioIdAsync(
        int servicioFunerarioId,
        CancellationToken ct = default)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(e => e.ServicioFunerarioId == servicioFunerarioId)
            .OrderByDescending(e => e.FechaRegistro)
            .ToListAsync(ct);
    }

    public async Task GuardarCambiosAsync(CancellationToken ct = default)
    {
        await _context.SaveChangesAsync(ct);
    }
}