using FunerariaBackend.Domain.Entities;

namespace FunerariaBackend.Application.DTOs;

public record CrearServicioFunerarioCommand(
    string Folio,
    int SucursalId,
    string NombreFinado,
    string FamiliarResponsable,
    TipoDisposicion TipoDisposicion,
    LugarVelacion LugarVelacion,
    bool Pagado,
    List<ItemServicioDto> Productos,
    DateTime? FechaServicio,
    List<CrearCargoExtraDto>? CargosExtras = null
);

public record ItemServicioDto(
    int ProductoId,
    int Cantidad,
    decimal? PrecioCobradoOverride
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
    List<DocumentoServicioResponseDto> Documentos,
    List<CargoExtraResponseDto> CargosExtras
);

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
    TipoDocumentoServicio TipoDoc,
    string NombreArchivoOriginal,
    string RutaAlmacenamiento,
    DateTime FechaSubida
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