using FunerariaBackend.Models;

namespace FunerariaBackend.DTOs.ServicioFunerario;

public record DetalleServicioResponseDto(
    int Id,
    int ProductoId,
    string ProductoNombre,
    int Cantidad,
    bool EsRenta,
    decimal CostoUnitario,
    decimal PrecioCobrado
);

public record DocumentoServicioResponseDto(
    int Id,
    TipoDocumento TipoDoc,
    string NombreArchivo,
    string RutaAlmacenamiento,
    DateTime FechaSubida
);

public record ServicioFunerarioResponseDto(
    int Id,
    string Folio,
    int SucursalId,
    string SucursalNombre,
    string NombreFinado,
    string FamiliarResponsable,
    TipoDisposicion TipoDisposicion,
    LugarVelacion LugarVelacion,
    DateTime FechaServicio,
    decimal TotalCobrado,
    decimal CostoTotal,
    decimal Utilidad,
    bool Pagado,
    List<DetalleServicioResponseDto> Detalles,
    List<DocumentoServicioResponseDto> Documentos
);

public record ServicioFunerarioListDto(
    int Id,
    string Folio,
    int SucursalId,
    string SucursalNombre,
    string NombreFinado,
    string FamiliarResponsable,
    TipoDisposicion TipoDisposicion,
    LugarVelacion LugarVelacion,
    DateTime FechaServicio,
    decimal TotalCobrado,
    decimal CostoTotal,
    decimal Utilidad,
    bool Pagado
);

public record CrearServicioResponseDto(
    int Id,
    string Folio,
    string NombreFinado,
    decimal TotalCobrado,
    decimal CostoTotal,
    decimal Utilidad,
    string Mensaje
);