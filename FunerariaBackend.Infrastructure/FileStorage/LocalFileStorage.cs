using System.IO;
using Microsoft.Extensions.Options;
using FunerariaBackend.Application.Configuration;
using FunerariaBackend.Application.Interfaces;
using FunerariaBackend.Domain.ValueObjects;

namespace FunerariaBackend.Infrastructure.FileStorage;

public class LocalFileStorage : IFileStorage
{
    private readonly FileStorageSettings _settings;

    public LocalFileStorage(IOptions<FileStorageSettings> settings)
    {
        _settings = settings.Value;
    }

    public async Task<FilePath> GuardarAsync(Stream contenido, string nombreArchivo, string carpeta, CancellationToken ct = default)
    {
        if (contenido.Length > _settings.MaxFileSizeBytes)
            throw new InvalidOperationException($"El archivo excede el tamaño máximo permitido de {_settings.MaxFileSizeBytes / (1024 * 1024)} MB.");

        var extension = Path.GetExtension(nombreArchivo).ToLowerInvariant();
        if (!_settings.AllowedExtensions.Contains(extension))
            throw new InvalidOperationException($"Formato no permitido. Extensiones permitidas: {string.Join(", ", _settings.AllowedExtensions)}");

        var basePath = Path.GetFullPath(_settings.BasePath);
        var carpetaCompleta = Path.Combine(basePath, carpeta);

        if (!Directory.Exists(carpetaCompleta))
            Directory.CreateDirectory(carpetaCompleta);

        var nombreUnico = $"{Guid.NewGuid()}{extension}";
        var rutaFisica = Path.Combine(carpetaCompleta, nombreUnico);

        using (var stream = new FileStream(rutaFisica, FileMode.Create))
        {
            await contenido.CopyToAsync(stream, ct);
        }

        var rutaRelativa = Path.Combine(carpeta, nombreUnico).Replace('\\', '/');
        return new FilePath(rutaRelativa);
    }

    public async Task EliminarAsync(FilePath ruta, CancellationToken ct = default)
    {
        var basePath = Path.GetFullPath(_settings.BasePath);
        var rutaFisica = Path.Combine(basePath, ruta.Valor);

        if (File.Exists(rutaFisica))
        {
            await Task.Run(() => File.Delete(rutaFisica), ct);
        }
    }

    public async Task<bool> ExisteAsync(FilePath ruta, CancellationToken ct = default)
    {
        var basePath = Path.GetFullPath(_settings.BasePath);
        var rutaFisica = Path.Combine(basePath, ruta.Valor);
        return await Task.FromResult(File.Exists(rutaFisica));
    }

    public Stream Abrir(FilePath ruta)
    {
        var basePath = Path.GetFullPath(_settings.BasePath);
        var rutaFisica = Path.Combine(basePath, ruta.Valor);
        return new FileStream(rutaFisica, FileMode.Open, FileAccess.Read);
    }

    public string ObtenerUrlPublica(FilePath ruta)
    {
        return $"/{_settings.BasePath.TrimStart('w', 'w', 'w', 'r', 'o', 'o', 't', '/')}/{ruta.Valor}".Replace("//", "/");
    }
}