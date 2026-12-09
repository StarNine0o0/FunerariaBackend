using FunerariaBackend.Domain.ValueObjects;

namespace FunerariaBackend.Application.Interfaces;

public interface IFileStorage
{
    Task<FilePath> GuardarAsync(Stream contenido, string nombreArchivo, string carpeta, CancellationToken ct = default);
    Task EliminarAsync(FilePath ruta, CancellationToken ct = default);
    Task<bool> ExisteAsync(FilePath ruta, CancellationToken ct = default);
    Stream Abrir(FilePath ruta);
    string ObtenerUrlPublica(FilePath ruta);
}