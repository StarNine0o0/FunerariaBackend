using Microsoft.EntityFrameworkCore;
using FunerariaBackend.Data;
using FunerariaBackend.DTOs.Reportes;
using FunerariaBackend.Models;
using FunerariaBackend.Services.Interfaces;

namespace FunerariaBackend.Services.Implementations;

public class ReporteService : IReporteService
{
    private readonly AppDbContext _db;

    public ReporteService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ReporteFinancieroDto> ObtenerReporteFinancieroAsync(DateTime? fechaInicio, DateTime? fechaFin, int? sucursalId)
    {
        var query = _db.ServiciosFunerarios.AsQueryable();

        if (fechaInicio.HasValue)
            query = query.Where(s => s.FechaServicio >= fechaInicio.Value);

        if (fechaFin.HasValue)
            query = query.Where(s => s.FechaServicio <= fechaFin.Value);

        if (sucursalId.HasValue)
            query = query.Where(s => s.SucursalId == sucursalId.Value);

        var totalServicios = await query.CountAsync();
        var ingresosTotales = await query.SumAsync(s => (decimal?)s.TotalCobrado) ?? 0;
        var costosTotales = await query.SumAsync(s => (decimal?)s.CostoTotal) ?? 0;
        var utilidadNeta = ingresosTotales - costosTotales;
        var margenGananciaPorcentaje = ingresosTotales > 0
            ? Math.Round((utilidadNeta / ingresosTotales) * 100, 2)
            : 0;

        // Desglose por disposición (Inhumaciones vs Cremaciones)
        var resumenDisposicion = await query
            .GroupBy(s => s.TipoDisposicion)
            .Select(g => new DisposicionResumenDto(
                g.Key.ToString(),
                g.Count(),
                g.Sum(s => s.TotalCobrado)
            ))
            .ToListAsync();

        return new ReporteFinancieroDto(
            totalServicios,
            ingresosTotales,
            costosTotales,
            utilidadNeta,
            $"{margenGananciaPorcentaje}%",
            resumenDisposicion
        );
    }

    public async Task<List<SucursalComparativoDto>> ObtenerComparativoSucursalesAsync()
    {
        var comparativo = await _db.Sucursales
            .Select(suc => new SucursalComparativoDto(
                suc.Id,
                suc.Nombre,
                _db.ServiciosFunerarios.Count(s => s.SucursalId == suc.Id),
                _db.ServiciosFunerarios.Where(s => s.SucursalId == suc.Id).Sum(s => (decimal?)s.TotalCobrado) ?? 0,
                _db.ServiciosFunerarios.Where(s => s.SucursalId == suc.Id).Sum(s => (decimal?)s.CostoTotal) ?? 0,
                (_db.ServiciosFunerarios.Where(s => s.SucursalId == suc.Id).Sum(s => (decimal?)s.TotalCobrado) ?? 0) -
                (_db.ServiciosFunerarios.Where(s => s.SucursalId == suc.Id).Sum(s => (decimal?)s.CostoTotal) ?? 0)
            ))
            .ToListAsync();

        return comparativo;
    }

    public async Task<List<TopProductoDto>> ObtenerTopProductosAsync(int limit)
    {
        int limiteResultados = limit > 0 ? limit : 5;

        // Obtener datos crudos y agrupar en memoria para evitar problemas de traducción LINQ
        var datos = await _db.DetallesServicios
            .Join(_db.Productos,
                d => d.ProductoId,
                p => p.Id,
                (d, p) => new { Detalle = d, Producto = p })
            .Where(x => x.Producto.Activo)
            .Select(x => new
            {
                x.Producto.Id,
                x.Producto.Nombre,
                x.Producto.Codigo,
                x.Producto.Tipo,
                x.Detalle.Cantidad,
                x.Detalle.PrecioCobrado
            })
            .ToListAsync();

        var topProductos = datos
            .GroupBy(x => new { x.Id, x.Nombre, x.Codigo, x.Tipo })
            .Select(g => new TopProductoDto(
                g.Key.Id,
                g.Key.Nombre,
                g.Key.Codigo,
                g.Key.Tipo.ToString(),
                g.Sum(x => x.Cantidad),
                g.Sum(x => x.PrecioCobrado * x.Cantidad)
            ))
            .OrderByDescending(p => p.TotalUnidadesVendidas)
            .Take(limiteResultados)
            .ToList();

        return topProductos;
    }

    public async Task<List<KardexMovimientoDto>> ObtenerKardexAsync(int? sucursalId, int? productoId)
    {
        var query = _db.MovimientosInventario
            .Include(m => m.Sucursal)
            .Include(m => m.Producto)
            .AsQueryable();

        if (sucursalId.HasValue)
            query = query.Where(m => m.SucursalId == sucursalId.Value);

        if (productoId.HasValue)
            query = query.Where(m => m.ProductoId == productoId.Value);

        var kardex = await query
            .OrderByDescending(m => m.Fecha)
            .Select(m => new KardexMovimientoDto(
                m.Id,
                m.Sucursal!.Nombre,
                m.Producto!.Nombre,
                m.Cantidad,
                m.TipoMovimiento.ToString(),
                m.FolioReferencia,
                m.Fecha
            ))
            .ToListAsync();

        return kardex;
    }
}