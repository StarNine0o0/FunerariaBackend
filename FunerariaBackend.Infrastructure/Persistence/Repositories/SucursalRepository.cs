using FunerariaBackend.Domain.Entities;
using FunerariaBackend.Domain.Interfaces;
using FunerariaBackend.Infrastructure.Persistence;

namespace FunerariaBackend.Infrastructure.Persistence.Repositories;

public class SucursalRepository : Repository<Sucursal>, ISucursalRepository
{
    public SucursalRepository(AppDbContext context) : base(context) { }
}