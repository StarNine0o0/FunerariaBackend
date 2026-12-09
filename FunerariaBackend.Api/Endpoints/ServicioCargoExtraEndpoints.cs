using FluentValidation;
using FunerariaBackend.Application.DTOs;
using FunerariaBackend.Application.Interfaces;

namespace FunerariaBackend.Api.Endpoints;

public static class ServicioCargoExtraEndpoints
{
    public static IEndpointRouteBuilder MapServicioCargoExtraEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/servicios/{servicioId:int}/extras")
            .WithTags("Servicios - Cargos Extras")
            .RequireAuthorization();

        group.MapGet("/", async (
            int servicioId,
            IServicioCargoExtraService service,
            CancellationToken ct) =>
        {
            var extras = await service.ListarPorServicioAsync(servicioId, ct);
            return Results.Ok(extras);
        });

        group.MapPost("/", async (
            int servicioId,
            CrearCargoExtraDto dto,
            IValidator<CrearCargoExtraDto> validator,
            IServicioCargoExtraService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(dto, ct);
            if (!validation.IsValid)
                return Results.ValidationProblem(validation.ToDictionary());

            try
            {
                var creado = await service.AgregarAsync(servicioId, dto, ct);
                return Results.Created($"/api/servicios/{servicioId}/extras/{creado.Id}", creado);
            }
            catch (KeyNotFoundException ex)
            {
                return Results.NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { message = ex.Message });
            }
        });

        group.MapDelete("/{extraId:int}", async (
            int servicioId,
            int extraId,
            IServicioCargoExtraService service,
            CancellationToken ct) =>
        {
            try
            {
                await service.EliminarAsync(servicioId, extraId, ct);
                return Results.NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return Results.NotFound(new { message = ex.Message });
            }
        });

        return app;
    }
}