using FunerariaBackend.Application.DTOs;
using FunerariaBackend.Application.Interfaces;

namespace FunerariaBackend.Api.Endpoints;

public static class ReporteEndpoints
{
    public static void MapReporteEndpoints(this IEndpointRouteBuilder routes)
    {
        var grupo = routes.MapGroup("/api/reportes")
            .WithTags("Reportes Financieros")
            .RequireAuthorization();

        grupo.MapGet("/financieros", async (
            DateTime? fechaDesde,
            DateTime? fechaHasta,
            int? sucursalId,
            IReporteFinancieroService reporteService,
            CancellationToken ct) =>
        {
            var query = new ReporteFinancieroQuery(fechaDesde, fechaHasta, sucursalId);
            var reporte = await reporteService.GenerarReporteAsync(query, ct);
            return Results.Ok(reporte);
        });
    }
}