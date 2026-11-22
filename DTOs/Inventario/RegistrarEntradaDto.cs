namespace FunerariaBackend.DTOs.Inventario;

public record RegistrarEntradaDto(
    int SucursalId,
    int ProductoId,
    int Cantidad,
    string? NotaRemision
);