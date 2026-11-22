using FunerariaBackend.Models;

namespace FunerariaBackend.DTOs.ServicioFunerario;

public record SubirDocumentoDto(
    int TipoDoc,
    IFormFile Archivo
);

public record DocumentoCreadoResponseDto(
    int Id,
    string NombreOriginal,
    int TipoDoc,
    string NombreArchivo,
    string RutaAlmacenamiento,
    DateTime FechaSubida,
    string Mensaje
);