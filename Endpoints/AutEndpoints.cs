using FunerariaBackend.DTOs.Auth;
using FunerariaBackend.Services.Interfaces;

namespace FunerariaBackend.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder routes)
    {
        var grupo = routes.MapGroup("/api/auth").WithTags("Autenticación y Usuarios");

        // POST: Registrar primer usuario (Semilla)
        grupo.MapPost("/registro", async (RegistroDto dto, IAuthService service) =>
        {
            try
            {
                var mensaje = await service.RegistrarAsync(dto);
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

        // POST: Login para obtener el Token JWT
        grupo.MapPost("/login", async (LoginDto dto, IAuthService service) =>
        {
            try
            {
                var resultado = await service.LoginAsync(dto);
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