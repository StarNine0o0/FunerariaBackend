using Microsoft.EntityFrameworkCore;
using FunerariaBackend.Domain.Entities;
using FunerariaBackend.Domain.Interfaces;
using FunerariaBackend.Domain.ValueObjects;
using FunerariaBackend.Infrastructure.Persistence;

namespace FunerariaBackend.Infrastructure.Persistence.Repositories;

public class ServicioFunerarioRepository : Repository<ServicioFunerario>, IServicioFunerarioRepository
{
    public ServicioFunerarioRepository(AppDbContext context) : base(context) { }

    public async Task<ServicioFunerario?> ObtenerPorFolioAsync(string folio, CancellationToken ct = default)
    {
        var folioVo = new Folio(folio);
        return await _dbSet
            .Include(s => s.Sucursal)
            .Include(s => s.Detalles).ThenInclude(d => d.Producto)
            .Include(s => s.Documentos)
            .Include(s => s.CargosExtras)
            .FirstOrDefaultAsync(s => s.Folio == folioVo, ct);
    }

    public async Task<ServicioFunerario?> ObtenerConDetallesAsync(int id, CancellationToken ct = default)
    {
        return await _dbSet
            .Include(s => s.Sucursal)
            .Include(s => s.Detalles).ThenInclude(d => d.Producto)
            .Include(s => s.Documentos)
            .Include(s => s.CargosExtras)
            .FirstOrDefaultAsync(s => s.Id == id, ct);
    }

    public async Task<IReadOnlyList<ServicioFunerario>> ListarAsync(string? busqueda, CancellationToken ct = default)
    {
        var query = _dbSet.Include(s => s.Sucursal).AsQueryable();

        if (!string.IsNullOrWhiteSpace(busqueda))
        {
            var termino = busqueda.Trim();
            query = query.Where(s =>
                s.NombreFinado.ToLower().Contains(termino.ToLower()) ||
                s.FamiliarResponsable.ToLower().Contains(termino.ToLower()) ||
                EF.Functions.Like(EF.Property<string>(s, "Folio"), $"%{termino}%"));
        }

        return await query
            .OrderByDescending(s => s.FechaServicio)
            .ToListAsync(ct);
    }
}