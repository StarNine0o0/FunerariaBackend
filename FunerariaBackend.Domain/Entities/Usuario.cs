using FunerariaBackend.Domain.Interfaces;

namespace FunerariaBackend.Domain.Entities;

public class Usuario
{
    public int Id { get; private set; }
    public string Nombre { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string Rol { get; private set; } = string.Empty;
    public bool Activo { get; private set; } = true;

    private Usuario() { }

    public Usuario(int id, string nombre, string email, string passwordHash, string rol = "Administrador")
    {
        if (id < 0) throw new ArgumentException("Id no puede ser negativo", nameof(id));
        if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("Nombre es requerido", nameof(nombre));
        if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Email es requerido", nameof(email));
        if (string.IsNullOrWhiteSpace(passwordHash)) throw new ArgumentException("PasswordHash es requerido", nameof(passwordHash));

        Id = id;
        Nombre = nombre.Trim();
        Email = email.Trim().ToLowerInvariant();
        PasswordHash = passwordHash;
        Rol = rol.Trim();
        Activo = true;
    }

    public void ActualizarNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("Nombre es requerido", nameof(nombre));
        Nombre = nombre.Trim();
    }

    public void ActualizarEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Email es requerido", nameof(email));
        Email = email.Trim().ToLowerInvariant();
    }

    public void CambiarPassword(string nuevoPasswordHash)
    {
        if (string.IsNullOrWhiteSpace(nuevoPasswordHash)) throw new ArgumentException("PasswordHash es requerido", nameof(nuevoPasswordHash));
        PasswordHash = nuevoPasswordHash;
    }

    public void CambiarRol(string rol)
    {
        if (string.IsNullOrWhiteSpace(rol)) throw new ArgumentException("Rol es requerido", nameof(rol));
        Rol = rol.Trim();
    }

    public void Activar() => Activo = true;
    public void Desactivar() => Activo = false;

    public bool VerificarPassword(string password, IPasswordHasher passwordHasher)
    {
        return passwordHasher.Verificar(password, PasswordHash);
    }
}