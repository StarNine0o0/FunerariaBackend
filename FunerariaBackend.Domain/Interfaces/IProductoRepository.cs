using FunerariaBackend.Domain.Entities;

namespace FunerariaBackend.Domain.Interfaces;

public interface IProductoRepository : IRepository<Producto>
{
    Task<Producto?> ObtenerPorCodigoAsync(string codigo, CancellationToken ct = default);
    Task<IReadOnlyList<Producto>> ObtenerActivosAsync(CancellationToken ct = default);
}