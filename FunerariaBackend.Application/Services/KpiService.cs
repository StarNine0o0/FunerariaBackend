using FunerariaBackend.Application.Configuration;
using FunerariaBackend.Application.DTOs;
using FunerariaBackend.Application.Interfaces;
using FunerariaBackend.Domain.Interfaces;
using FunerariaBackend.Domain.ValueObjects;
using Microsoft.Extensions.Options;

namespace FunerariaBackend.Application.Services;

public class KpiService : IKpiService
{
    private readonly IProductoRepository _productoRepository;
    private readonly IInventarioRepository _inventarioRepository;
    private readonly IMovimientoInventarioRepository _movimientoRepository;
    private readonly StockSettings _stockSettings;

    public KpiService(
        IProductoRepository productoRepository,
        IInventarioRepository inventarioRepository,
        IMovimientoInventarioRepository movimientoRepository,
        IOptions<StockSettings> stockSettings)
    {
        _productoRepository = productoRepository;
        _inventarioRepository = inventarioRepository;
        _movimientoRepository = movimientoRepository;
        _stockSettings = stockSettings.Value;
    }

    public async Task<KpiSummaryDto> GetInventoryKpisAsync(CancellationToken cancellationToken = default)
    {
        var productosActivos = await _productoRepository.ObtenerActivosAsync(cancellationToken);
        var inventarios = await _inventarioRepository.ObtenerTodosAsync(cancellationToken);

        var activosIds = productosActivos.Select(p => p.Id).ToHashSet();

        // Agrupar stock total por producto activo (si no tiene fila en sucursales, su stock es 0)
        var stockPorProducto = inventarios
            .Where(i => activosIds.Contains(i.ProductoId))
            .GroupBy(i => i.ProductoId)
            .ToDictionary(g => g.Key, g => g.Sum(i => i.Stock.Valor));

        var totalProductos = productosActivos.Count;

        var valorTotal = productosActivos.Sum(p =>
            stockPorProducto.GetValueOrDefault(p.Id, 0) * p.CostoCompra);

        var alertasStockBajo = productosActivos.Count(p =>
            stockPorProducto.GetValueOrDefault(p.Id, 0) <= _stockSettings.StockMinimoDefault);

        var inicioMes = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var movimientosMes = await _movimientoRepository.ContarAsync(
            m => m.Fecha >= inicioMes && m.Fecha <= DateTime.UtcNow, cancellationToken);

        return new KpiSummaryDto(
            totalProductos,
            valorTotal,
            alertasStockBajo,
            movimientosMes
        );
    }
}