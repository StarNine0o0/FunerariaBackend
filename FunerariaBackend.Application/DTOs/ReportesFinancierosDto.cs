namespace FunerariaBackend.Application.DTOs;

public record ReporteFinancieroQuery(
    DateTime? FechaDesde,
    DateTime? FechaHasta,
    int? SucursalId
);

public record ServicioFinancieroProyeccionDto(
    int Id,
    string Folio,
    int SucursalId,
    string SucursalNombre,
    string NombreFinado,
    string TipoDisposicion,
    DateTime FechaServicio,
    decimal TotalCobrado,
    decimal CostoTotal,
    bool Pagado
);

public record ResumenFinancieroDto(
    decimal IngresosTotales,
    decimal CostosTotales,
    decimal UtilidadNeta,
    decimal MargenPorcentaje,
    decimal MontoCobrado,
    decimal SaldoPendiente,
    int TotalExpedientes,
    int ExpedientesPendientes
);

public record SerieTemporalFinancieraDto(
    string Etiqueta,
    decimal Ingresos,
    decimal Costos,
    decimal Utilidad,
    int CantidadServicios
);

public record DesgloseSucursalFinancieroDto(
    int SucursalId,
    string SucursalNombre,
    decimal Ingresos,
    decimal Utilidad,
    int CantidadServicios
);

public record DesgloseDisposicionFinancieroDto(
    string TipoDisposicion,
    decimal Ingresos,
    decimal Utilidad,
    int CantidadServicios
);

public record DetalleCorteServicioDto(
    int Id,
    string Folio,
    DateTime FechaServicio,
    string NombreFinado,
    string SucursalNombre,
    string TipoDisposicion,
    decimal TotalCobrado,
    decimal CostoTotal,
    decimal Utilidad,
    decimal MargenPorcentaje,
    bool Pagado
);

public record ReporteFinancieroResponseDto(
    ResumenFinancieroDto Resumen,
    IReadOnlyList<SerieTemporalFinancieraDto> EvolucionTemporal,
    IReadOnlyList<DesgloseSucursalFinancieroDto> PorSucursal,
    IReadOnlyList<DesgloseDisposicionFinancieroDto> PorDisposicion,
    IReadOnlyList<DetalleCorteServicioDto> CorteServicios
);