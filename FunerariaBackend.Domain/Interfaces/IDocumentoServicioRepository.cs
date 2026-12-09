using FunerariaBackend.Domain.Entities;

namespace FunerariaBackend.Domain.Interfaces;

public interface IDocumentoServicioRepository : IRepository<DocumentoServicio>
{
    Task<IReadOnlyList<DocumentoServicio>> ObtenerPorServicioAsync(int servicioFunerarioId, CancellationToken ct = default);
}