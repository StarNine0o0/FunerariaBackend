using FunerariaBackend.Domain.Entities;

namespace FunerariaBackend.Domain.Interfaces;

public interface IUsuarioRepository : IRepository<Usuario>
{
    Task<Usuario?> ObtenerPorEmailAsync(string email, CancellationToken ct = default);
}