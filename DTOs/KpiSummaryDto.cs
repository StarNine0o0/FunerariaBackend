namespace FunerariaBackend.DTOs;

public record KpiSummaryDto(
    int TotalProductos,
    decimal ValorTotalInventario,
    int AlertasStockBajo,
    int MovimientosMes
);