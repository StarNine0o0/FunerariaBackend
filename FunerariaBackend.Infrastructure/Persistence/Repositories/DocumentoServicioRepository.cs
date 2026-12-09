using Microsoft.EntityFrameworkCore;
using FunerariaBackend.Domain.Entities;
using FunerariaBackend.Domain.Interfaces;
using FunerariaBackend.Infrastructure.Persistence;

namespace FunerariaBackend.Infrastructure.Persistence.Repositories;

public class DocumentoServicioRepository : Repository<DocumentoServicio>, IDocumentoServicioRepository
{
    public DocumentoServicioRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<DocumentoServicio>> ObtenerPorServicioAsync(int servicioFunerarioId, CancellationToken ct = default)
    {
        return await _dbSet
            .Where(d => d.ServicioFunerarioId == servicioFunerarioId)
            .OrderByDescending(d => d.FechaSubida)
            .ToListAsync(ct);
    }
}