using FunerariaBackend.Application.DTOs;
using FunerariaBackend.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FunerariaBackend.Infrastructure.Persistence.Repositories;

public class ReporteFinancieroReadRepository : IReporteFinancieroReadRepository
{
    private readonly AppDbContext _db;

    public ReporteFinancieroReadRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<ServicioFinancieroProyeccionDto>> ObtenerServiciosParaReporteAsync(
        DateTime? fechaDesde,
        DateTime? fechaHasta,
        int? sucursalId,
        CancellationToken ct = default)
    {
        var query = _db.ServiciosFunerarios
            .AsNoTracking()
            .Include(s => s.Sucursal)
            .AsQueryable();

        if (fechaDesde.HasValue)
        {
            var desde = fechaDesde.Value.Date;
            query = query.Where(s => s.FechaServicio >= desde);
        }

        if (fechaHasta.HasValue)
        {
            var hastaExclusivo = fechaHasta.Value.Date.AddDays(1);
            query = query.Where(s => s.FechaServicio < hastaExclusivo);
        }

        if (sucursalId.HasValue && sucursalId.Value > 0)
        {
            query = query.Where(s => s.SucursalId == sucursalId.Value);
        }

        // Proyección ligera de columnas para evitar cargar Detalles y Documentos
        var registros = await query
            .Select(s => new
            {
                s.Id,
                s.Folio,
                s.SucursalId,
                SucursalNombre = s.Sucursal != null ? s.Sucursal.Nombre : "Sin Sucursal",
                s.NombreFinado,
                s.TipoDisposicion,
                s.FechaServicio,
                s.TotalCobrado,
                s.CostoTotal,
                s.Pagado
            })
            .ToListAsync(ct);

        // Desempaquetado seguro de Value Objects (Folio, Money) en memoria
        return registros.Select(r => new ServicioFinancieroProyeccionDto(
            r.Id,
            r.Folio.Valor,
            r.SucursalId,
            r.SucursalNombre,
            r.NombreFinado,
            r.TipoDisposicion.ToString(),
            r.FechaServicio,
            r.TotalCobrado.Valor,
            r.CostoTotal.Valor,
            r.Pagado
        )).ToList();
    }
}