namespace FunerariaBackend.DTOs.Inventario;

public record KardexMovimientoDto(
    int Id,
    DateTime Fecha,
    int ProductoId,
    string ProductoNombre,
    string SucursalNombre,
    string TipoMovimiento, // "ENTRADA", "SALIDA_SERVICIO", "AJUSTE_MANUAL", "TRASPASO"
    string Referencia,
    int Cantidad,
    int StockAnterior,
    int StockNuevo,
    string Usuario
);