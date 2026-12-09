using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using FunerariaBackend.Application.DTOs;
using FunerariaBackend.Application.Interfaces;

namespace FunerariaBackend.Api.Endpoints;

public static class ServicioFunerarioEndpoints
{
    public static void MapServicioFunerarioEndpoints(this IEndpointRouteBuilder routes)
    {
        var grupo = routes.MapGroup("/api/servicios").WithTags("Servicios Funerarios y Expedientes");

        grupo.MapGet("/{idOrFolio}", async (string idOrFolio, IServicioFunerarioService service) =>
        {
            var servicio = await service.ObtenerPorIdOFolioAsync(idOrFolio);
            return servicio is null
                ? Results.NotFound(new { mensaje = "Expediente del servicio no encontrado." })
                : Results.Ok(servicio);
        });

        grupo.MapGet("/", async (string? buscar, IServicioFunerarioService service) =>
        {
            var lista = await service.ListarAsync(buscar);
            return Results.Ok(lista);
        });

        grupo.MapGet("/kpis", async (IKpiService kpiService, CancellationToken ct) =>
        {
            var kpis = await kpiService.GetInventoryKpisAsync(ct);
            return Results.Ok(kpis);
        });

        grupo.MapPost("/", async (CrearServicioFunerarioCommand command, IServicioFunerarioService service) =>
        {
            try
            {
                var resultado = await service.CrearAsync(command);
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

        grupo.MapPatch("/{id:int}/pagar", async (int id, IServicioFunerarioService service, CancellationToken ct) =>
        {
            try
            {
                var actualizado = await service.MarcarComoPagadoAsync(id, ct);
                return actualizado
                    ? Results.NoContent()
                    : Results.NotFound(new { mensaje = $"No se encontró el servicio funerario con ID {id}." });
            }
            catch (Exception)
            {
                return Results.Problem("Ocurrió un error al actualizar el estatus de pago.", statusCode: 500);
            }
        });

        grupo.MapPost("/{id:int}/documentos", async (int id, HttpRequest request, IServicioFunerarioService service) =>
        {
            try
            {
                if (!request.HasFormContentType)
                    return Results.BadRequest(new { mensaje = "La petición debe ser FormData (multipart/form-data)." });

                var form = await request.ReadFormAsync();
                var archivo = form.Files.GetFile("archivo");

                if (archivo is null || archivo.Length == 0)
                    return Results.BadRequest(new { mensaje = "Debe adjuntar un archivo válido." });

                int tipoDocInt = 0;
                if (form.TryGetValue("tipoDoc", out var tipoDocStr) && int.TryParse(tipoDocStr, out int parsedVal))
                {
                    tipoDocInt = parsedVal;
                }

                using var stream = archivo.OpenReadStream();
                var resultado = await service.SubirDocumentoAsync(id, tipoDocInt, stream, archivo.FileName);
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

        grupo.MapGet("/{id:int}/documentos", async (int id, IServicioFunerarioService service) =>
        {
            var documentos = await service.ObtenerDocumentosAsync(id);
            return Results.Ok(documentos);
        });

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