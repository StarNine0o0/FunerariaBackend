namespace FunerariaBackend.DTOs.Inventario;

public record RegistrarAjusteDto(
    int ProductoId,
    int SucursalId, // 1 = Guerrero, 2 = Cuauhtémoc
    string TipoMovimiento, // "ENTRADA", "SALIDA", "AJUSTE_DIRECTO"
    int Cantidad,
    string Motivo
);

public record RegistrarAjusteResponseDto(
    string Mensaje,
    int StockActual
);