using FunerariaBackend.DTOs.Inventario;
using FunerariaBackend.DTOs.Producto;
using FunerariaBackend.Models;
using FunerariaBackend.Services.Interfaces;

namespace FunerariaBackend.Endpoints;

public static class ProductoEndpoints
{
    public static void MapProductoEndpoints(this IEndpointRouteBuilder routes)
    {
        var grupo = routes.MapGroup("/api/productos").WithTags("Productos").RequireAuthorization();

        // GET: Obtener todos los productos activos (formato básico - compatibilidad)
        grupo.MapGet("/", async (IProductoService service) =>
            await service.ObtenerTodosActivosAsync());

        // GET: Obtener productos con existencia por sucursal (para módulo Inventario)
        grupo.MapGet("/existencias", async (IProductoService service) =>
            await service.ObtenerExistenciasAsync());

        // GET: Buscar por ID
        grupo.MapGet("/{id:int}", async (int id, IProductoService service) =>
        {
            var producto = await service.ObtenerPorIdAsync(id);
            return producto is null
                ? Results.NotFound(new { mensaje = "Producto no encontrado" })
                : Results.Ok(producto);
        });

        // POST: Crear nuevo producto en el catálogo
        grupo.MapPost("/", async (CrearProductoDto dto, IProductoService service) =>
        {
            try
            {
                var producto = await service.CrearAsync(dto);
                return Results.Created($"/api/productos/{producto.Id}", producto);
            }
            catch (Exception)
            {
                return Results.Problem("Ocurrió un error al procesar la solicitud", statusCode: 500);
            }
        });

        // PUT: Actualizar precio o datos del producto
        grupo.MapPut("/{id:int}", async (int id, CrearProductoDto dto, IProductoService service) =>
        {
            try
            {
                var producto = await service.ActualizarAsync(id, dto);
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