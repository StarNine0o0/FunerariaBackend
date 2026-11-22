using Microsoft.EntityFrameworkCore;
using FunerariaBackend.Data;
using FunerariaBackend.DTOs.Inventario;
using FunerariaBackend.Models;
using FunerariaBackend.Services.Interfaces;

namespace FunerariaBackend.Services.Implementations;

public class InventarioService : IInventarioService
{
    private readonly AppDbContext _db;

    public InventarioService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<InventarioStockDto>> ObtenerStockPorSucursalAsync(int sucursalId)
    {
        var stock = await _db.InventariosSucursales
            .Include(i => i.Producto)
            .Include(i => i.Sucursal)
            .Where(i => i.SucursalId == sucursalId)
            .Select(i => new InventarioStockDto(
                i.ProductoId,
                i.Producto!.Nombre,
                i.Producto.Codigo,
                i.Stock
            ))
            .ToListAsync();

        return stock;
    }

    public async Task<EntradaInventarioResponseDto> RegistrarEntradaAsync(RegistrarEntradaDto dto)
    {
        var inventario = await _db.InventariosSucursales
            .FirstOrDefaultAsync(i => i.SucursalId == dto.SucursalId && i.ProductoId == dto.ProductoId);

        if (inventario is null)
        {
            inventario = new InventarioSucursal
            {
                SucursalId = dto.SucursalId,
                ProductoId = dto.ProductoId,
                Stock = dto.Cantidad
            };
            _db.InventariosSucursales.Add(inventario);
        }
        else
        {
            inventario.Stock += dto.Cantidad;
        }

        // Registrar movimiento en Kárdex
        var movimiento = new MovimientoInventario
        {
            SucursalId = dto.SucursalId,
            ProductoId = dto.ProductoId,
            Cantidad = dto.Cantidad,
            TipoMovimiento = TipoMovimiento.EntradaCompra,
            FolioReferencia = dto.NotaRemision
        };
        _db.MovimientosInventario.Add(movimiento);

        await _db.SaveChangesAsync();
        return new EntradaInventarioResponseDto("Entrada de mercancía registrada exitosamente", inventario.Stock);
    }

    public async Task<TrasladoResponseDto> TrasladoEntreSucursalesAsync(TrasladoDto dto)
    {
        using var transaccion = await _db.Database.BeginTransactionAsync();

        try
        {
            // 1. Validar y descontar del origen
            var origen = await _db.InventariosSucursales
                .FirstOrDefaultAsync(i => i.SucursalId == dto.SucursalOrigenId && i.ProductoId == dto.ProductoId);

            if (origen is null || origen.Stock < dto.Cantidad)
                throw new InvalidOperationException("Stock insuficiente en la sucursal de origen");

            origen.Stock -= dto.Cantidad;

            // 2. Incrementar en destino
            var destino = await _db.InventariosSucursales
                .FirstOrDefaultAsync(i => i.SucursalId == dto.SucursalDestinoId && i.ProductoId == dto.ProductoId);

            if (destino is null)
            {
                destino = new InventarioSucursal
                {
                    SucursalId = dto.SucursalDestinoId,
                    ProductoId = dto.ProductoId,
                    Stock = dto.Cantidad
                };
                _db.InventariosSucursales.Add(destino);
            }
            else
            {
                destino.Stock += dto.Cantidad;
            }

            // 3. Registrar los dos movimientos en Kárdex
            _db.MovimientosInventario.Add(new MovimientoInventario
            {
                SucursalId = dto.SucursalOrigenId,
                ProductoId = dto.ProductoId,
                Cantidad = -dto.Cantidad,
                TipoMovimiento = TipoMovimiento.TrasladoSalida
            });

            _db.MovimientosInventario.Add(new MovimientoInventario
            {
                SucursalId = dto.SucursalDestinoId,
                ProductoId = dto.ProductoId,
                Cantidad = dto.Cantidad,
                TipoMovimiento = TipoMovimiento.TrasladoEntrada
            });

            await _db.SaveChangesAsync();
            await transaccion.CommitAsync();

            return new TrasladoResponseDto("Traslado entre sucursales realizado con éxito");
        }
        catch
        {
            await transaccion.RollbackAsync();
            throw;
        }
    }

    // Nuevos métodos para el frontend
    public async Task<List<KardexMovimientoDto>> ObtenerKardexAsync(
        int? productoId,
        int? sucursalId,
        string? tipoMovimiento,
        DateTime? fechaDesde,
        DateTime? fechaHasta)
    {
        var query = _db.KardexMovimientos
            .Include(k => k.Producto)
            .Include(k => k.Sucursal)
            .AsQueryable();

        if (productoId.HasValue)
            query = query.Where(k => k.ProductoId == productoId.Value);

        if (sucursalId.HasValue)
            query = query.Where(k => k.SucursalId == sucursalId.Value);

        if (!string.IsNullOrWhiteSpace(tipoMovimiento))
            query = query.Where(k => k.TipoMovimiento == tipoMovimiento);

        if (fechaDesde.HasValue)
            query = query.Where(k => k.Fecha >= fechaDesde.Value);

        if (fechaHasta.HasValue)
            query = query.Where(k => k.Fecha <= fechaHasta.Value);

        var movimientos = await query
            .OrderByDescending(k => k.Fecha)
            .Select(k => new KardexMovimientoDto(
                k.Id,
                k.Fecha,
                k.ProductoId,
                k.Producto!.Nombre,
                k.Sucursal!.Nombre,
                k.TipoMovimiento,
                k.Referencia ?? string.Empty,
                k.Cantidad,
                k.StockAnterior,
                k.StockNuevo,
                k.Usuario ?? "Sistema"
            ))
            .ToListAsync();

        return movimientos;
    }

    public async Task<RegistrarAjusteResponseDto> RegistrarAjusteAsync(RegistrarAjusteDto dto)
    {
        using var transaccion = await _db.Database.BeginTransactionAsync();

        try
        {
            // 1. Obtener o crear registro de inventario en la sucursal
            var inventario = await _db.InventariosSucursales
                .FirstOrDefaultAsync(i => i.SucursalId == dto.SucursalId && i.ProductoId == dto.ProductoId);

            if (inventario is null)
            {
                if (dto.TipoMovimiento == "SALIDA" || dto.TipoMovimiento == "AJUSTE_DIRECTO")
                    throw new InvalidOperationException("No hay stock registrado para este producto en la sucursal");

                inventario = new InventarioSucursal
                {
                    SucursalId = dto.SucursalId,
                    ProductoId = dto.ProductoId,
                    Stock = 0
                };
                _db.InventariosSucursales.Add(inventario);
            }

            int stockAnterior = inventario.Stock;
            int stockNuevo = stockAnterior;

            // 2. Aplicar el ajuste según el tipo
            switch (dto.TipoMovimiento)
            {
                case "ENTRADA":
                    stockNuevo = stockAnterior + dto.Cantidad;
                    break;
                case "SALIDA":
                    if (stockAnterior < dto.Cantidad)
                        throw new InvalidOperationException($"Stock insuficiente. Disponible: {stockAnterior}");
                    stockNuevo = stockAnterior - dto.Cantidad;
                    break;
                case "AJUSTE_DIRECTO":
                    stockNuevo = dto.Cantidad; // Ajuste directo al valor indicado
                    break;
                default:
                    throw new InvalidOperationException($"Tipo de movimiento no válido: {dto.TipoMovimiento}");
            }

            inventario.Stock = stockNuevo;

            // 3. Registrar en Kárdex
            var tipoMovimientoKardex = dto.TipoMovimiento switch
            {
                "ENTRADA" => "ENTRADA",
                "SALIDA" => "AJUSTE_MANUAL",
                "AJUSTE_DIRECTO" => "AJUSTE_MANUAL",
                _ => "AJUSTE_MANUAL"
            };

            _db.KardexMovimientos.Add(new KardexMovimiento
            {
                ProductoId = dto.ProductoId,
                SucursalId = dto.SucursalId,
                TipoMovimiento = tipoMovimientoKardex,
                Cantidad = dto.Cantidad * (dto.TipoMovimiento == "SALIDA" ? -1 : 1),
                StockAnterior = stockAnterior,
                StockNuevo = stockNuevo,
                Referencia = $"AJU-{dto.Motivo}",
                Fecha = DateTime.UtcNow,
                Usuario = "Usuario" // TODO: Obtener del token JWT
            });

            await _db.SaveChangesAsync();
            await transaccion.CommitAsync();

            return new RegistrarAjusteResponseDto("Ajuste de stock registrado exitosamente", stockNuevo);
        }
        catch
        {
            await transaccion.RollbackAsync();
            throw;
        }
    }
}