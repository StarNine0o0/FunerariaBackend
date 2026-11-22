namespace FunerariaBackend.DTOs.Auth;

public record LoginDto(
    string Email,
    string Password
);

public record LoginResponseDto(
    string Token,
    string Usuario,
    string Rol,
    DateTime Expiracion
);