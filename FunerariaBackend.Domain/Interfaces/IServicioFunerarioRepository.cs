using FunerariaBackend.Domain.Entities;

namespace FunerariaBackend.Domain.Interfaces;

public interface IServicioFunerarioRepository : IRepository<ServicioFunerario>
{
    Task<ServicioFunerario?> ObtenerPorFolioAsync(string folio, CancellationToken ct = default);
    Task<ServicioFunerario?> ObtenerConDetallesAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<ServicioFunerario>> ListarAsync(string? busqueda, CancellationToken ct = default);
}