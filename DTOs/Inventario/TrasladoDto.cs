namespace FunerariaBackend.DTOs.Inventario;

public record TrasladoDto(
    int SucursalOrigenId,
    int SucursalDestinoId,
    int ProductoId,
    int Cantidad
);