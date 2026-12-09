namespace FunerariaBackend.Application.DTOs;

public record CrearCargoExtraDto(
    string Concepto,
    decimal Monto
);

public record CargoExtraResponseDto(
    int Id,
    int ServicioFunerarioId,
    string Concepto,
    decimal Monto,
    DateTime FechaRegistro
);