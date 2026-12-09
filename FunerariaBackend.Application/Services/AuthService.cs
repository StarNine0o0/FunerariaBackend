using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using FunerariaBackend.Application.Configuration;
using FunerariaBackend.Application.DTOs;
using FunerariaBackend.Application.Interfaces;
using FunerariaBackend.Domain.Entities;
using FunerariaBackend.Domain.Interfaces;

namespace FunerariaBackend.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly JwtSettings _jwtSettings;

    public AuthService(
        IUsuarioRepository usuarioRepository,
        IPasswordHasher passwordHasher,
        IOptions<JwtSettings> jwtSettings)
    {
        _usuarioRepository = usuarioRepository;
        _passwordHasher = passwordHasher;
        _jwtSettings = jwtSettings.Value;
    }

    public async Task<string> RegistrarAsync(RegistrarUsuarioCommand command, CancellationToken ct = default)
    {
        if (await _usuarioRepository.ExisteAsync(u => u.Email == command.Email.ToLowerInvariant(), ct))
            throw new InvalidOperationException("El email ya está registrado.");

        var usuario = new Usuario(
            0,
            command.Nombre,
            command.Email,
            _passwordHasher.Hash(command.Password),
            command.Rol ?? "Administrador"
        );

        await _usuarioRepository.AgregarAsync(usuario, ct);
        return "Usuario registrado exitosamente.";
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginCommand command, CancellationToken ct = default)
    {
        var usuario = await _usuarioRepository.ObtenerPorEmailAsync(command.Email, ct);
        if (usuario is null || !usuario.Activo || !usuario.VerificarPassword(command.Password, _passwordHasher))
            return null;

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.Nombre),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim(ClaimTypes.Role, usuario.Rol)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(_jwtSettings.ExpirationHours),
            signingCredentials: creds
        );

        var jwtString = new JwtSecurityTokenHandler().WriteToken(token);

        return new LoginResponseDto(
            jwtString,
            usuario.Nombre, // se serializa como 'usuario' gracias a CamelCase
            usuario.Rol,
            DateTime.UtcNow.AddHours(_jwtSettings.ExpirationHours)
        );
    }
}