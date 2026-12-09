using FunerariaBackend.Application.DTOs;

namespace FunerariaBackend.Application.Interfaces;

public interface IAuthService
{
    Task<string> RegistrarAsync(RegistrarUsuarioCommand command, CancellationToken ct = default);
    Task<LoginResponseDto?> LoginAsync(LoginCommand command, CancellationToken ct = default);
}