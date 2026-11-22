namespace FunerariaBackend.DTOs.Auth;

public record RegistroDto(
    string Nombre,
    string Email,
    string Password,
    string? Rol
);