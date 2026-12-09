using Microsoft.EntityFrameworkCore;
using FunerariaBackend.Domain.Entities;
using FunerariaBackend.Domain.Interfaces;
using FunerariaBackend.Infrastructure.Persistence;

namespace FunerariaBackend.Infrastructure.Persistence.Repositories;

public class ProductoRepository : Repository<Producto>, IProductoRepository
{
    public ProductoRepository(AppDbContext context) : base(context) { }

    public async Task<Producto?> ObtenerPorCodigoAsync(string codigo, CancellationToken ct = default)
    {
        return await _dbSet.FirstOrDefaultAsync(p => p.Codigo == codigo.ToUpperInvariant(), ct);
    }

    public async Task<IReadOnlyList<Producto>> ObtenerActivosAsync(CancellationToken ct = default)
    {
        return await _dbSet.Where(p => p.Activo).ToListAsync(ct);
    }
}