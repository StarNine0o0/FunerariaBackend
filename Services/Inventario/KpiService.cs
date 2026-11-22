using FunerariaBackend.Data;
using FunerariaBackend.DTOs;
using Microsoft.EntityFrameworkCore;

namespace FunerariaBackend.Services.Inventario;

public class KpiService : IKpiService
{
    private readonly AppDbContext _db;
    private const int UmbralStockBajo = 2; // Constante configurable o de dominio

    public KpiService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<KpiSummaryDto> GetInventoryKpisAsync(CancellationToken cancellationToken = default)
    {
        // 1. Conteo de productos activos
        var totalProductos = await _db.Productos
            .CountAsync(p => p.Activo, cancellationToken);

        // 2. Sumatoria optimizada a precio de costo (usando Join para traducir a SQL)
        var valorTotal = await _db.InventariosSucursales
            .Join(_db.Productos,
                i => i.ProductoId,
                p => p.Id,
                (i, p) => new { Inventario = i, Producto = p })
            .Where(x => x.Producto.Activo)
            .SumAsync(x => (decimal)x.Inventario.Stock * x.Producto.CostoCompra, cancellationToken);

        // 3. Conteo de productos distintos con stock bajo (usando Join)
        var alertasStockBajo = await _db.InventariosSucursales
            .Join(_db.Productos,
                i => i.ProductoId,
                p => p.Id,
                (i, p) => new { Inventario = i, Producto = p })
            .Where(x => x.Inventario.Stock <= UmbralStockBajo && x.Producto.Activo)
            .Select(x => x.Inventario.ProductoId)
            .Distinct()
            .CountAsync(cancellationToken);

        // 4. Cálculo del primer día del mes en UTC
        var now = DateTime.UtcNow;
        var inicioMes = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);

        var movimientosMes = await _db.MovimientosInventario
            .CountAsync(k => k.Fecha >= inicioMes && k.Fecha <= now, cancellationToken);

        return new KpiSummaryDto(
            totalProductos,
            valorTotal,
            alertasStockBajo,
            movimientosMes
        );
    }
}