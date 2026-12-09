using FunerariaBackend.Application.DTOs;
using FunerariaBackend.Application.Interfaces;

namespace FunerariaBackend.Api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder routes)
    {
        var grupo = routes.MapGroup("/api/auth").WithTags("Autenticación y Usuarios");

        grupo.MapPost("/registro", async (RegistrarUsuarioCommand command, IAuthService service) =>
        {
            try
            {
                var mensaje = await service.RegistrarAsync(command);
                return Results.Ok(new { mensaje });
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

        grupo.MapPost("/login", async (LoginCommand command, IAuthService service) =>
        {
            try
            {
                var resultado = await service.LoginAsync(command);
                return resultado is null
                    ? Results.Unauthorized()
                    : Results.Ok(resultado);
            }
            catch (Exception)
            {
                return Results.Problem("Ocurrió un error al procesar la solicitud", statusCode: 500);
            }
        });
    }
}