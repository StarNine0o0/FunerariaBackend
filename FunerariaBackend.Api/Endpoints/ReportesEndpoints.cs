using FunerariaBackend.Application.DTOs;
using FunerariaBackend.Application.Interfaces;

namespace FunerariaBackend.Api.Endpoints;

public static class ReportesEndpoints
{
    public static void MapReportesEndpoints(this IEndpointRouteBuilder routes)
    {
        var grupo = routes.MapGroup("/api/reportes").WithTags("Dashboard y Reportes Financieros").RequireAuthorization();

        grupo.MapGet("/financiero", async (DateTime? fechaInicio, DateTime? fechaFin, int? sucursalId, IReporteService service) =>
        {
            var query = new ObtenerReporteFinancieroQuery(fechaInicio, fechaFin, sucursalId);
            var reporte = await service.ObtenerReporteFinancieroAsync(query);
            return Results.Ok(reporte);
        });

        grupo.MapGet("/sucursales-comparativo", async (IReporteService service) =>
        {
            var comparativo = await service.ObtenerComparativoSucursalesAsync();
            return Results.Ok(comparativo);
        });

        grupo.MapGet("/top-productos", async (int limit, IReporteService service) =>
        {
            var topProductos = await service.ObtenerTopProductosAsync(limit);
            return Results.Ok(topProductos);
        });

        grupo.MapGet("/kardex", async (int? sucursalId, int? productoId, IReporteService service) =>
        {
            var kardex = await service.ObtenerKardexAsync(sucursalId, productoId);
            return Results.Ok(kardex);
        });
    }
}