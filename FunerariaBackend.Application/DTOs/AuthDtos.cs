namespace FunerariaBackend.Application.DTOs;

public record RegistrarUsuarioCommand(
    string Nombre,
    string Email,
    string Password,
    string? Rol
);

public record LoginCommand(
    string Email,
    string Password
);

public record LoginResponseDto(
    string Token,
    string Usuario,
    string Rol,
    DateTime Expiracion
);