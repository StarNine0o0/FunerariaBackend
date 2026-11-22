using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using FunerariaBackend.Data;
using FunerariaBackend.DTOs.Auth;
using FunerariaBackend.Models;
using FunerariaBackend.Services.Interfaces;

namespace FunerariaBackend.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public AuthService(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    public async Task<string> RegistrarAsync(RegistroDto dto)
    {
        if (await _db.Usuarios.AnyAsync(u => u.Email == dto.Email))
            throw new InvalidOperationException("El email ya está registrado.");

        var usuario = new Usuario
        {
            Nombre = dto.Nombre,
            Email = dto.Email,
            PasswordHash = HashPassword(dto.Password),
            Rol = dto.Rol ?? "Administrador"
        };

        _db.Usuarios.Add(usuario);
        await _db.SaveChangesAsync();

        return "Usuario registrado exitosamente.";
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginDto dto)
    {
        var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Email == dto.Email && u.Activo);
        if (usuario is null || !VerificarPassword(dto.Password, usuario.PasswordHash))
            return null;

        // Crear los Claims (Datos guardados dentro del token)
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.Nombre),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim(ClaimTypes.Role, usuario.Rol)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: creds
        );

        var jwtString = new JwtSecurityTokenHandler().WriteToken(token);

        return new LoginResponseDto(
            jwtString,
            usuario.Nombre,
            usuario.Rol,
            DateTime.UtcNow.AddHours(8)
        );
    }

    private static string HashPassword(string password) =>
        BCrypt.Net.BCrypt.HashPassword(password);

    private static bool VerificarPassword(string password, string storedHash) =>
        BCrypt.Net.BCrypt.Verify(password, storedHash);
}