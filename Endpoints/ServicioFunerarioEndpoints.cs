using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using FunerariaBackend.DTOs.ServicioFunerario;
using FunerariaBackend.Services.Interfaces;
using FunerariaBackend.Services.Inventario;

namespace FunerariaBackend.Endpoints;

public static class ServicioFunerarioEndpoints
{
    public static void MapServicioFunerarioEndpoints(this IEndpointRouteBuilder routes)
    {
        var grupo = routes.MapGroup("/api/servicios").WithTags("Servicios Funerarios y Expedientes");

        // 1. GET: Consultar expediente completo por ID o Folio
        grupo.MapGet("/{idOrFolio}", async (string idOrFolio, IServicioFunerarioService service) =>
        {
            var servicio = await service.ObtenerPorIdOFolioAsync(idOrFolio);
            return servicio is null
                ? Results.NotFound(new { mensaje = "Expediente del servicio no encontrado." })
                : Results.Ok(servicio);
        });

        // GET: Listar todos los servicios (con filtro opcional por nombre de finado)
        grupo.MapGet("/", async (string? buscar, IServicioFunerarioService service) =>
        {
            var lista = await service.ListarAsync(buscar);
            return Results.Ok(lista);
        });

        // GET: KPIs de inventario
        grupo.MapGet("/kpis", async (IKpiService kpiService, CancellationToken ct) =>
        {
            var kpis = await kpiService.GetInventoryKpisAsync(ct);
            return Results.Ok(kpis);
        });

        // 3. POST: Aperturar Servicio Funerario (Aplica lógica de Inhumación vs Cremación)
        grupo.MapPost("/", async (CrearServicioDto dto, IServicioFunerarioService service) =>
        {
            try
            {
                var resultado = await service.CrearAsync(dto);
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

        // POST: Subir un documento (Certificado, Recibo, Factura, Nota) a un expediente
        grupo.MapPost("/{id:int}/documentos", async (int id, HttpContext context, IServicioFunerarioService service) =>
        {
            try
            {
                // Leer manualmente el formulario multipart/form-data
                if (!context.Request.HasFormContentType)
                    return Results.BadRequest(new { mensaje = "La petición debe ser FormData (multipart/form-data)." });

                var form = await context.Request.ReadFormAsync();
                var archivo = form.Files.GetFile("archivo");

                if (archivo is null || archivo.Length == 0)
                    return Results.BadRequest(new { mensaje = "Debe adjuntar un archivo válido." });

                // Extraer tipoDoc desde el FormData de forma segura
                int tipoDocInt = 0;
                if (form.TryGetValue("tipoDoc", out var tipoDocStr) && int.TryParse(tipoDocStr, out int parsedVal))
                {
                    tipoDocInt = parsedVal;
                }

                var resultado = await service.SubirDocumentoAsync(id, tipoDocInt, archivo);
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
        }).DisableAntiforgery();

        // GET: Consultar todos los documentos adjuntos de un expediente
        grupo.MapGet("/{id:int}/documentos", async (int id, IServicioFunerarioService service) =>
        {
            var documentos = await service.ObtenerDocumentosAsync(id);
            return Results.Ok(documentos);
        });

        // DELETE: Eliminar un documento específico por Id
        grupo.MapDelete("/documentos/{documentoId:int}", async (int documentoId, IServicioFunerarioService service) =>
        {
            try
            {
                var eliminado = await service.EliminarDocumentoAsync(documentoId);
                return eliminado
                    ? Results.Ok(new { mensaje = "Documento eliminado correctamente." })
                    : Results.NotFound(new { mensaje = "El documento no existe." });
            }
            catch (Exception)
            {
                return Results.Problem("Ocurrió un error al procesar la solicitud", statusCode: 500);
            }
        });
    }
}