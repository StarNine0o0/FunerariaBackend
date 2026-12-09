using FunerariaBackend.Application.DTOs;

namespace FunerariaBackend.Application.Interfaces;

public interface IServicioFunerarioService
{
    Task<ServicioFunerarioResponseDto?> ObtenerPorIdOFolioAsync(string idOrFolio, CancellationToken ct = default);
    Task<IReadOnlyList<ServicioFunerarioListDto>> ListarAsync(string? busqueda = null, CancellationToken ct = default);
    Task<CrearServicioResponseDto> CrearAsync(CrearServicioFunerarioCommand command, CancellationToken ct = default);
    Task<bool> MarcarComoPagadoAsync(int id, CancellationToken ct = default);
    Task<DocumentoServicioResponseDto> SubirDocumentoAsync(int servicioId, int tipoDoc, Stream archivo, string nombreArchivo, CancellationToken ct = default);
    Task<IReadOnlyList<DocumentoServicioResponseDto>> ObtenerDocumentosAsync(int servicioId, CancellationToken ct = default);
    Task<bool> EliminarDocumentoAsync(int documentoId, CancellationToken ct = default);
}