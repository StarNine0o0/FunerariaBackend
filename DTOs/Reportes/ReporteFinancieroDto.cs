namespace FunerariaBackend.DTOs.Reportes;

public record DisposicionResumenDto(
    string Tipo,
    int Cantidad,
    decimal TotalCobrado
);

public record ReporteFinancieroDto(
    int TotalServicios,
    decimal IngresosTotales,
    decimal CostosTotales,
    decimal UtilidadNeta,
    string MargenGananciaPorcentaje,
    List<DisposicionResumenDto> DesglosePorDisposicion
);

public record SucursalComparativoDto(
    int Id,
    string Sucursal,
    int TotalServicios,
    decimal Ingresos,
    decimal Costos,
    decimal Utilidad
);

public record TopProductoDto(
    int ProductoId,
    string Producto,
    string Codigo,
    string Tipo,
    int TotalUnidadesVendidas,
    decimal TotalGenerado
);

public record KardexMovimientoDto(
    int Id,
    string Sucursal,
    string Producto,
    int Cantidad,
    string TipoMovimiento,
    string? FolioReferencia,
    DateTime Fecha
);