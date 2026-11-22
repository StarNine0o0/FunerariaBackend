using FunerariaBackend.DTOs.Reportes;
using FunerariaBackend.Services.Interfaces;

namespace FunerariaBackend.Endpoints;

public static class ReportesEndpoints
{
    public static void MapReportesEndpoints(this IEndpointRouteBuilder routes)
    {
        var grupo = routes.MapGroup("/api/reportes").WithTags("Dashboard y Reportes Financieros").RequireAuthorization();

        // 1. GET: Resumen Financiero General (Filtrable por fechas y sucursal)
        grupo.MapGet("/financiero", async (DateTime? fechaInicio, DateTime? fechaFin, int? sucursalId, IReporteService service) =>
        {
            var reporte = await service.ObtenerReporteFinancieroAsync(fechaInicio, fechaFin, sucursalId);
            return Results.Ok(reporte);
        });

        // 2. GET: Métricas por Sucursal (Comparativo Guerrero vs Cuauhtémoc)
        grupo.MapGet("/sucursales-comparativo", async (IReporteService service) =>
        {
            var comparativo = await service.ObtenerComparativoSucursalesAsync();
            return Results.Ok(comparativo);
        });

        // 3. GET: Top Productos Más Vendidos / Utilizados
        grupo.MapGet("/top-productos", async (int limit, IReporteService service) =>
        {
            var topProductos = await service.ObtenerTopProductosAsync(limit);
            return Results.Ok(topProductos);
        });

        // 4. GET: Kárdex e Histórico de Movimientos de Inventario
        grupo.MapGet("/kardex", async (int? sucursalId, int? productoId, IReporteService service) =>
        {
            var kardex = await service.ObtenerKardexAsync(sucursalId, productoId);
            return Results.Ok(kardex);
        });
    }
}