using FunerariaBackend.Application.DTOs;
using FunerariaBackend.Application.Interfaces;
using FunerariaBackend.Domain.Entities;

namespace FunerariaBackend.Api.Endpoints;

public static class ProductoEndpoints
{
    public static void MapProductoEndpoints(this IEndpointRouteBuilder routes)
    {
        var grupo = routes.MapGroup("/api/productos").WithTags("Productos").RequireAuthorization();

        grupo.MapGet("/", async (IProductoService service) =>
            await service.ObtenerTodosActivosAsync());

        grupo.MapGet("/existencias", async (IInventarioService service) =>
            await service.ObtenerExistenciasAsync());

        grupo.MapGet("/{id:int}", async (int id, IProductoService service) =>
        {
            var producto = await service.ObtenerPorIdAsync(id);
            return producto is null
                ? Results.NotFound(new { mensaje = "Producto no encontrado" })
                : Results.Ok(producto);
        });

        grupo.MapPost("/", async (CrearProductoCommand command, IProductoService service) =>
        {
            try
            {
                var producto = await service.CrearAsync(command);
                return Results.Created($"/api/productos/{producto.Id}", producto);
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

        grupo.MapPut("/{id:int}", async (int id, CrearProductoCommand command, IProductoService service) =>
        {
            try
            {
                var producto = await service.ActualizarAsync(id, command);
                return Results.NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return Results.NotFound(new { mensaje = ex.Message });
            }
            catch (Exception)
            {
                return Results.Problem("Ocurrió un error al procesar la solicitud", statusCode: 500);
            }
        });
    }
}