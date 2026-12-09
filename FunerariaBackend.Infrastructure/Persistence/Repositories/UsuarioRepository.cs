using Microsoft.EntityFrameworkCore;
using FunerariaBackend.Domain.Entities;
using FunerariaBackend.Domain.Interfaces;
using FunerariaBackend.Infrastructure.Persistence;

namespace FunerariaBackend.Infrastructure.Persistence.Repositories;

public class UsuarioRepository : Repository<Usuario>, IUsuarioRepository
{
    public UsuarioRepository(AppDbContext context) : base(context) { }

    public async Task<Usuario?> ObtenerPorEmailAsync(string email, CancellationToken ct = default)
    {
        return await _dbSet.FirstOrDefaultAsync(u => u.Email == email.ToLowerInvariant(), ct);
    }
}