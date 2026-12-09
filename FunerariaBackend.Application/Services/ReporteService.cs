using FunerariaBackend.Application.DTOs;
using FunerariaBackend.Application.Interfaces;
using FunerariaBackend.Domain.Interfaces;

namespace FunerariaBackend.Application.Services;

public class ReporteService : IReporteService
{
    private readonly IServicioFunerarioRepository _servicioRepository;
    private readonly ISucursalRepository _sucursalRepository;
    private readonly IInventarioService _inventarioService;

    public ReporteService(
        IServicioFunerarioRepository servicioRepository,
        ISucursalRepository sucursalRepository,
        IInventarioService inventarioService)
    {
        _servicioRepository = servicioRepository;
        _sucursalRepository = sucursalRepository;
        _inventarioService = inventarioService;
    }

    public async Task<ReporteFinancieroDto> ObtenerReporteFinancieroAsync(ObtenerReporteFinancieroQuery query, CancellationToken ct = default)
    {
        var servicios = await _servicioRepository.ListarAsync(null, ct);

        if (query.FechaInicio.HasValue)
            servicios = servicios.Where(s => s.FechaServicio >= query.FechaInicio.Value).ToList();

        if (query.FechaFin.HasValue)
            servicios = servicios.Where(s => s.FechaServicio <= query.FechaFin.Value).ToList();

        if (query.SucursalId.HasValue)
            servicios = servicios.Where(s => s.SucursalId == query.SucursalId.Value).ToList();

        var totalServicios = servicios.Count;
        var ingresosTotales = servicios.Sum(s => s.TotalCobrado);
        var costosTotales = servicios.Sum(s => s.CostoTotal);
        var utilidadNeta = ingresosTotales - costosTotales;
        var margenGananciaPorcentaje = ingresosTotales > 0
            ? Math.Round((utilidadNeta / ingresosTotales) * 100, 2)
            : 0;

        var resumenDisposicion = servicios
            .GroupBy(s => s.TipoDisposicion)
            .Select(g => new DisposicionResumenDto(
                g.Key.ToString(),
                g.Count(),
                g.Sum(s => s.TotalCobrado)
            ))
            .ToList();

        return new ReporteFinancieroDto(
            totalServicios,
            ingresosTotales,
            costosTotales,
            utilidadNeta,
            $"{margenGananciaPorcentaje}%",
            resumenDisposicion
        );
    }

    public async Task<IReadOnlyList<SucursalComparativoDto>> ObtenerComparativoSucursalesAsync(CancellationToken ct = default)
    {
        var sucursales = await _sucursalRepository.ObtenerTodosAsync(ct);
        var servicios = await _servicioRepository.ListarAsync(null, ct);

        return sucursales.Select(suc =>
        {
            var serviciosSucursal = servicios.Where(s => s.SucursalId == suc.Id).ToList();
            var ingresos = serviciosSucursal.Sum(s => s.TotalCobrado);
            var costos = serviciosSucursal.Sum(s => s.CostoTotal);

            return new SucursalComparativoDto(
                suc.Id,
                suc.Nombre,
                serviciosSucursal.Count,
                ingresos,
                costos,
                ingresos - costos
            );
        }).ToList();
    }

    public async Task<IReadOnlyList<TopProductoDto>> ObtenerTopProductosAsync(int limite, CancellationToken ct = default)
    {
        var servicios = await _servicioRepository.ListarAsync(null, ct);
        var limiteResultados = limite > 0 ? limite : 5;

        var datos = servicios
            .SelectMany(s => s.Detalles.Select(d => new
            {
                d.ProductoId,
                d.Producto?.Nombre,
                d.Producto?.Codigo,
                d.Producto?.Tipo,
                d.Cantidad,
                d.PrecioCobrado
            }))
            .Where(x => x.ProductoId > 0)
            .ToList();

        return datos
            .GroupBy(x => new { x.ProductoId, x.Nombre, x.Codigo, x.Tipo })
            .Select(g => new TopProductoDto(
                g.Key.ProductoId,
                g.Key.Nombre ?? string.Empty,
                g.Key.Codigo ?? string.Empty,
                g.Key.Tipo?.ToString() ?? string.Empty,
                g.Sum(x => x.Cantidad),
                g.Sum(x => x.PrecioCobrado * x.Cantidad)
            ))
            .OrderByDescending(p => p.TotalUnidadesVendidas)
            .Take(limiteResultados)
            .ToList();
    }

    public async Task<IReadOnlyList<KardexMovimientoDto>> ObtenerKardexAsync(int? sucursalId, int? productoId, CancellationToken ct = default)
    {
        return await _inventarioService.ObtenerKardexAsync(productoId, sucursalId, null, null, null, ct);
    }
}