using FunerariaBackend.DTOs.Inventario;
using FunerariaBackend.DTOs;
using FunerariaBackend.Services.Interfaces;
using FunerariaBackend.Services.Inventario;

namespace FunerariaBackend.Endpoints;

public static class InventarioEndpoints
{
    public static void MapInventarioEndpoints(this IEndpointRouteBuilder routes)
    {
        var grupo = routes.MapGroup("/api/inventario").WithTags("Inventario y Almacenes")
            .RequireAuthorization();

        // GET: KPIs de inventario
        grupo.MapGet("/kpis", async (IKpiService service, CancellationToken ct) =>
        {
            var kpis = await service.GetInventoryKpisAsync(ct);
            return Results.Ok(kpis);
        });

        // GET: Consultar existencias por sucursal (Guerrero o Cuauhtémoc)
        grupo.MapGet("/sucursal/{sucursalId:int}", async (int sucursalId, IInventarioService service) =>
        {
            var stock = await service.ObtenerStockPorSucursalAsync(sucursalId);
            return Results.Ok(stock);
        });

        // GET: Kárdex / Auditoría de movimientos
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

        // POST: Registrar entrada de mercancía (Compra a proveedor)
        grupo.MapPost("/entrada", async (RegistrarEntradaDto dto, IInventarioService service) =>
        {
            try
            {
                var resultado = await service.RegistrarEntradaAsync(dto);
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

        // POST: Registrar ajuste de stock (entrada/salida/ajuste directo)
        grupo.MapPost("/ajuste", async (RegistrarAjusteDto dto, IInventarioService service) =>
        {
            try
            {
                var resultado = await service.RegistrarAjusteAsync(dto);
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

        // POST: Traslado entre sucursales (Guerrero <-> Cuauhtémoc)
        grupo.MapPost("/traslado", async (TrasladoDto dto, IInventarioService service) =>
        {
            try
            {
                var resultado = await service.TrasladoEntreSucursalesAsync(dto);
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

