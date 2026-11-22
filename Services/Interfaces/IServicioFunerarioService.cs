using FunerariaBackend.DTOs.ServicioFunerario;
using Microsoft.AspNetCore.Http;

namespace FunerariaBackend.Services.Interfaces;

public interface IServicioFunerarioService
{
    Task<ServicioFunerarioResponseDto?> ObtenerPorIdOFolioAsync(string idOrFolio);
    Task<List<ServicioFunerarioListDto>> ListarAsync(string? buscar = null);
    Task<CrearServicioResponseDto> CrearAsync(CrearServicioDto dto);
    Task<DocumentoCreadoResponseDto> SubirDocumentoAsync(int servicioId, int tipoDoc, IFormFile archivo);
    Task<List<DocumentoServicioResponseDto>> ObtenerDocumentosAsync(int servicioId);
    Task<bool> EliminarDocumentoAsync(int documentoId);
}