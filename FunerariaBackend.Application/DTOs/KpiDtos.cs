namespace FunerariaBackend.Application.DTOs;

public record KpiSummaryDto(
    int TotalProductos,
    decimal ValorTotalInventario,
    int AlertasStockBajo,
    int MovimientosMesActual
);