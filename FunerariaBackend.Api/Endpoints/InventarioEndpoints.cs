using FunerariaBackend.Application.DTOs;
using FunerariaBackend.Application.Interfaces;

namespace FunerariaBackend.Api.Endpoints;

public static class InventarioEndpoints
{
    public static void MapInventarioEndpoints(this IEndpointRouteBuilder routes)
    {
        var grupo = routes.MapGroup("/api/inventario").WithTags("Inventario y Almacenes")
            .RequireAuthorization();

        grupo.MapGet("/kpis", async (IKpiService service, CancellationToken ct) =>
        {
            var kpis = await service.GetInventoryKpisAsync(ct);
            return Results.Ok(kpis);
        });

        grupo.MapGet("/sucursal/{sucursalId:int}", async (int sucursalId, IInventarioService service) =>
        {
            var stock = await service.ObtenerStockPorSucursalAsync(sucursalId);
            return Results.Ok(stock);
        });

        grupo.MapGet("/kardex", async (
            IInventarioService service,
            int? productoId,
            int? sucursalId,
            string? tipoMovimiento,
            DateTime? fechaDesde,
            DateTime? fechaHasta) =>
        {
            var movimientos = await service.ObtenerKardexAsync(productoId, sucursalId, tipoMovimiento, fechaDesde, fechaHasta);
            return Results.Ok(movimientos);
        });

        grupo.MapGet("/existencias", async (IInventarioService service) =>
        {
            var existencias = await service.ObtenerExistenciasAsync();
            return Results.Ok(existencias);
        });

        grupo.MapPost("/entrada", async (RegistrarEntradaCommand command, IInventarioService service) =>
        {
            try
            {
                var resultado = await service.RegistrarEntradaAsync(command);
                return Results.Ok(resultado);
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { mensaje = ex.Message });
            }
            catch (Exception)
            {
                return Results.Problem("Ocurrió un error al procesar la solicitud", statusCode: 500);
            }
        });

        grupo.MapPost("/ajuste", async (RegistrarAjusteCommand command, IInventarioService service) =>
        {
            try
            {
                var resultado = await service.RegistrarAjusteAsync(command);
                return Results.Ok(resultado);
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { mensaje = ex.Message });
            }
        });

        grupo.MapPost("/traslado", async (TrasladoCommand command, IInventarioService service) =>
        {
            try
            {
                var resultado = await service.TrasladoEntreSucursalesAsync(command);
                return Results.Ok(resultado);
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { mensaje = ex.Message });
            }
            catch (Exception)
            {
                return Results.Problem("Ocurrió un error al procesar la solicitud", statusCode: 500);
            }
        });
    }
}