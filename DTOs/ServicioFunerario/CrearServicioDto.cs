using FunerariaBackend.Models;

namespace FunerariaBackend.DTOs.ServicioFunerario;

public record CrearServicioDto(
    string Folio,
    int SucursalId,
    string NombreFinado,
    string FamiliarResponsable,
    TipoDisposicion TipoDisposicion,
    LugarVelacion LugarVelacion,
    bool Pagado,
    List<ItemServicioDto> Productos,
    DateTime? FechaServicio
);