namespace FunerariaBackend.DTOs.ServicioFunerario;

public record ItemServicioDto(
    int ProductoId,
    int Cantidad,
    decimal? PrecioCobradoOverride
);