namespace FunerariaBackend.Application.DTOs;

public record ObtenerReporteFinancieroQuery(
    DateTime? FechaInicio,
    DateTime? FechaFin,
    int? SucursalId
);

public record ReporteFinancieroDto(
    int TotalServicios,
    decimal IngresosTotales,
    decimal CostosTotales,
    decimal UtilidadNeta,
    string MargenGananciaPorcentaje,
    List<DisposicionResumenDto> ResumenDisposicion
);

public record DisposicionResumenDto(
    string TipoDisposicion,
    int Cantidad,
    decimal TotalIngresos
);

public record SucursalComparativoDto(
    int Id,
    string Nombre,
    int TotalServicios,
    decimal IngresosTotales,
    decimal CostosTotales,
    decimal UtilidadNeta
);

public record TopProductoDto(
    int Id,
    string Nombre,
    string Codigo,
    string Tipo,
    int TotalUnidadesVendidas,
    decimal TotalIngresos
);