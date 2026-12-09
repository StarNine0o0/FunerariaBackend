using System.Globalization;
using FunerariaBackend.Application.DTOs;
using FunerariaBackend.Application.Interfaces;

namespace FunerariaBackend.Application.Services;

public class ReporteFinancieroService : IReporteFinancieroService
{
    private readonly IReporteFinancieroReadRepository _readRepository;
    private static readonly CultureInfo CulturaMx = new("es-MX");

    public ReporteFinancieroService(IReporteFinancieroReadRepository readRepository)
    {
        _readRepository = readRepository;
    }

    public async Task<ReporteFinancieroResponseDto> GenerarReporteAsync(
        ReporteFinancieroQuery query,
        CancellationToken ct = default)
    {
        if (query.FechaDesde.HasValue && query.FechaHasta.HasValue &&
            query.FechaDesde.Value.Date > query.FechaHasta.Value.Date)
        {
            throw new InvalidOperationException("La fecha inicial no puede ser posterior a la fecha final.");
        }

        var servicios = await _readRepository.ObtenerServiciosParaReporteAsync(
            query.FechaDesde,
            query.FechaHasta,
            query.SucursalId,
            ct);

        // 1. Resumen Ejecutivo
        decimal ingresosTotales = servicios.Sum(s => s.TotalCobrado);
        decimal costosTotales = servicios.Sum(s => s.CostoTotal);
        decimal utilidadNeta = ingresosTotales - costosTotales;
        decimal margenPorcentaje = ingresosTotales > 0
            ? Math.Round((utilidadNeta / ingresosTotales) * 100m, 2)
            : 0m;

        decimal montoCobrado = servicios.Where(s => s.Pagado).Sum(s => s.TotalCobrado);
        decimal saldoPendiente = servicios.Where(s => !s.Pagado).Sum(s => s.TotalCobrado);
        int totalExpedientes = servicios.Count;
        int expedientesPendientes = servicios.Count(s => !s.Pagado);

        var resumen = new ResumenFinancieroDto(
            ingresosTotales,
            costosTotales,
            utilidadNeta,
            margenPorcentaje,
            montoCobrado,
            saldoPendiente,
            totalExpedientes,
            expedientesPendientes
        );

        // 2. Evolución Temporal (Granularidad dinámica: diaria <= 45 días, mensual > 45 días)
        bool agruparPorDia = DeterminarAgrupacionDiaria(query, servicios);

        var evolucionTemporal = servicios
            .OrderBy(s => s.FechaServicio)
            .GroupBy(s => agruparPorDia
                ? new DateTime(s.FechaServicio.Year, s.FechaServicio.Month, s.FechaServicio.Day)
                : new DateTime(s.FechaServicio.Year, s.FechaServicio.Month, 1))
            .Select(g =>
            {
                decimal ing = g.Sum(x => x.TotalCobrado);
                decimal cos = g.Sum(x => x.CostoTotal);
                string etiqueta = agruparPorDia
                    ? g.Key.ToString("dd MMM", CulturaMx)
                    : g.Key.ToString("MMM yyyy", CulturaMx);

                return new SerieTemporalFinancieraDto(
                    etiqueta,
                    ing,
                    cos,
                    ing - cos,
                    g.Count()
                );
            })
            .ToList();

        // 3. Rendimiento por Sucursal
        var porSucursal = servicios
            .GroupBy(s => new { s.SucursalId, s.SucursalNombre })
            .Select(g =>
            {
                decimal ing = g.Sum(x => x.TotalCobrado);
                decimal cos = g.Sum(x => x.CostoTotal);
                return new DesgloseSucursalFinancieroDto(
                    g.Key.SucursalId,
                    g.Key.SucursalNombre,
                    ing,
                    ing - cos,
                    g.Count()
                );
            })
            .OrderByDescending(x => x.Ingresos)
            .ToList();

        // 4. Mezcla por Tipo de Disposición
        var porDisposicion = servicios
            .GroupBy(s => s.TipoDisposicion)
            .Select(g =>
            {
                decimal ing = g.Sum(x => x.TotalCobrado);
                decimal cos = g.Sum(x => x.CostoTotal);
                return new DesgloseDisposicionFinancieroDto(
                    g.Key,
                    ing,
                    ing - cos,
                    g.Count()
                );
            })
            .OrderByDescending(x => x.Ingresos)
            .ToList();

        // 5. Corte Detallado por Expediente
        var corteServicios = servicios
            .OrderByDescending(s => s.FechaServicio)
            .Select(s =>
            {
                decimal util = s.TotalCobrado - s.CostoTotal;
                decimal margen = s.TotalCobrado > 0
                    ? Math.Round((util / s.TotalCobrado) * 100m, 2)
                    : 0m;

                return new DetalleCorteServicioDto(
                    s.Id,
                    s.Folio,
                    s.FechaServicio,
                    s.NombreFinado,
                    s.SucursalNombre,
                    s.TipoDisposicion,
                    s.TotalCobrado,
                    s.CostoTotal,
                    util,
                    margen,
                    s.Pagado
                );
            })
            .ToList();

        return new ReporteFinancieroResponseDto(
            resumen,
            evolucionTemporal,
            porSucursal,
            porDisposicion,
            corteServicios
        );
    }

    private static bool DeterminarAgrupacionDiaria(
        ReporteFinancieroQuery query,
        IReadOnlyList<ServicioFinancieroProyeccionDto> servicios)
    {
        if (query.FechaDesde.HasValue && query.FechaHasta.HasValue)
        {
            return (query.FechaHasta.Value.Date - query.FechaDesde.Value.Date).TotalDays <= 45;
        }

        if (servicios.Count < 2) return true;

        var minFecha = servicios.Min(s => s.FechaServicio);
        var maxFecha = servicios.Max(s => s.FechaServicio);
        return (maxFecha - minFecha).TotalDays <= 45;
    }
}