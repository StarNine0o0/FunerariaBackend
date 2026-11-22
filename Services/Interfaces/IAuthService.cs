using FunerariaBackend.DTOs.Auth;

namespace FunerariaBackend.Services.Interfaces;

public interface IAuthService
{
    Task<string> RegistrarAsync(RegistroDto dto);
    Task<LoginResponseDto?> LoginAsync(LoginDto dto);
}