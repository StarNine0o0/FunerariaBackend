using FunerariaBackend.Application.Configuration;
using FunerariaBackend.Application.DTOs;
using FunerariaBackend.Application.Interfaces;
using FunerariaBackend.Domain.Entities;
using FunerariaBackend.Domain.Interfaces;
using Microsoft.Extensions.Options;

namespace FunerariaBackend.Application.Services;

public class InventarioService : IInventarioService
{
    private readonly IInventarioRepository _inventarioRepository;
    private readonly IProductoRepository _productoRepository;
    private readonly IMovimientoInventarioRepository _movimientoRepository;
    private readonly ISucursalRepository _sucursalRepository;
    private readonly StockSettings _stockSettings;

    public InventarioService(
        IInventarioRepository inventarioRepository,
        IProductoRepository productoRepository,
        IMovimientoInventarioRepository movimientoRepository,
        ISucursalRepository sucursalRepository,
        IOptions<StockSettings> stockSettings)
    {
        _inventarioRepository = inventarioRepository;
        _productoRepository = productoRepository;
        _movimientoRepository = movimientoRepository;
        _sucursalRepository = sucursalRepository;
        _stockSettings = stockSettings.Value;
    }

    public async Task<IReadOnlyList<InventarioStockDto>> ObtenerStockPorSucursalAsync(int sucursalId, CancellationToken ct = default)
    {
        var inventarios = await _inventarioRepository.ObtenerPorSucursalAsync(sucursalId, ct);
        return inventarios.Select(i => new InventarioStockDto(
            i.ProductoId,
            i.Producto!.Nombre,
            i.Producto.Codigo,
            i.Stock.Valor
        )).ToList();
    }

    public async Task<EntradaInventarioResponseDto> RegistrarEntradaAsync(RegistrarEntradaCommand command, CancellationToken ct = default)
    {
        var inventario = await _inventarioRepository.ObtenerAsync(command.SucursalId, command.ProductoId, ct);

        if (inventario is null)
        {
            inventario = new InventarioSucursal(0, command.SucursalId, command.ProductoId, command.Cantidad);
            await _inventarioRepository.AgregarAsync(inventario, ct);
        }
        else
        {
            inventario.Entrada(command.Cantidad);
            await _inventarioRepository.ActualizarAsync(inventario, ct);
        }

        var movimiento = new MovimientoInventario(
            0,
            command.SucursalId,
            command.ProductoId,
            command.Cantidad,
            TipoMovimientoInventario.EntradaCompra,
            command.NotaRemision,
            inventario.Stock.Valor - command.Cantidad,
            inventario.Stock.Valor
        );

        await _movimientoRepository.AgregarAsync(movimiento, ct);

        return new EntradaInventarioResponseDto("Entrada de mercancía registrada exitosamente", inventario.Stock.Valor);
    }

    public async Task<TrasladoResponseDto> TrasladoEntreSucursalesAsync(TrasladoCommand command, CancellationToken ct = default)
    {
        // Obtener origen
        var origen = await _inventarioRepository.ObtenerAsync(command.SucursalOrigenId, command.ProductoId, ct);
        if (origen is null || !origen.TieneStockDisponible(command.Cantidad))
            throw new InvalidOperationException("Stock insuficiente en la sucursal de origen");

        // Obtener o crear destino
        var destino = await _inventarioRepository.ObtenerAsync(command.SucursalDestinoId, command.ProductoId, ct);
        if (destino is null)
        {
            destino = new InventarioSucursal(0, command.SucursalDestinoId, command.ProductoId, 0);
            await _inventarioRepository.AgregarAsync(destino, ct);
        }

        int stockOrigenAnterior = origen.Stock.Valor;
        int stockDestinoAnterior = destino.Stock.Valor;

        origen.Salida(command.Cantidad);
        destino.Entrada(command.Cantidad);

        await _inventarioRepository.ActualizarAsync(origen, ct);
        await _inventarioRepository.ActualizarAsync(destino, ct);

        // Registrar movimientos
        var movimientoSalida = new MovimientoInventario(
            0,
            command.SucursalOrigenId,
            command.ProductoId,
            -command.Cantidad,
            TipoMovimientoInventario.TrasladoSalida,
            $"TRASLADO-{command.SucursalDestinoId}",
            stockOrigenAnterior,
            origen.Stock.Valor
        );

        var movimientoEntrada = new MovimientoInventario(
            0,
            command.SucursalDestinoId,
            command.ProductoId,
            command.Cantidad,
            TipoMovimientoInventario.TrasladoEntrada,
            $"TRASLADO-{command.SucursalOrigenId}",
            stockDestinoAnterior,
            destino.Stock.Valor
        );

        await _movimientoRepository.AgregarAsync(movimientoSalida, ct);
        await _movimientoRepository.AgregarAsync(movimientoEntrada, ct);

        return new TrasladoResponseDto("Traslado entre sucursales realizado con éxito");
    }

    public async Task<IReadOnlyList<KardexMovimientoDto>> ObtenerKardexAsync(
        int? productoId = null,
        int? sucursalId = null,
        string? tipoMovimiento = null,
        DateTime? fechaDesde = null,
        DateTime? fechaHasta = null,
        CancellationToken ct = default)
    {
        TipoMovimientoInventario? tipoMov = null;
        if (!string.IsNullOrWhiteSpace(tipoMovimiento) && Enum.TryParse<TipoMovimientoInventario>(tipoMovimiento, true, out var parsed))
            tipoMov = parsed;

        var movimientos = await _movimientoRepository.ObtenerAsync(productoId, sucursalId, tipoMov, fechaDesde, fechaHasta, ct);

        return movimientos.Select(m => new KardexMovimientoDto(
            m.Id,
            m.Fecha,
            m.ProductoId,
            m.Producto!.Nombre,
            m.Sucursal!.Nombre,
            m.TipoMovimiento.ToString(),
            m.Referencia ?? string.Empty,
            m.Cantidad,
            m.StockAnterior,
            m.StockNuevo,
            m.Usuario ?? "Sistema"
        )).ToList();
    }

    public async Task<AjusteInventarioResponseDto> RegistrarAjusteAsync(RegistrarAjusteCommand command, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(command.TipoMovimiento))
            throw new InvalidOperationException("El tipo de movimiento es obligatorio.");

        var tipoMov = command.TipoMovimiento.Trim().ToUpperInvariant();
        var inventario = await _inventarioRepository.ObtenerAsync(command.SucursalId, command.ProductoId, ct);

        int stockAnterior;
        int stockNuevo;
        TipoMovimientoInventario tipoMovimientoKardex;
        int cantidadMovimiento;

        if (inventario is null)
        {
            if (tipoMov is "SALIDA" or "AJUSTE_DIRECTO")
                throw new InvalidOperationException("No hay stock registrado para este producto en la sucursal");

            if (tipoMov != "ENTRADA")
                throw new InvalidOperationException($"Tipo de movimiento no válido: {command.TipoMovimiento}");

            if (command.Cantidad <= 0)
                throw new InvalidOperationException("La cantidad debe ser mayor a 0");

            stockAnterior = 0;
            stockNuevo = command.Cantidad;
            tipoMovimientoKardex = TipoMovimientoInventario.AjusteEntrada;
            cantidadMovimiento = command.Cantidad;

            inventario = new InventarioSucursal(0, command.SucursalId, command.ProductoId, command.Cantidad);
            await _inventarioRepository.AgregarAsync(inventario, ct);
        }
        else
        {
            stockAnterior = inventario.Stock.Valor;

            switch (tipoMov)
            {
                case "ENTRADA":
                    inventario.Entrada(command.Cantidad);
                    stockNuevo = inventario.Stock.Valor;
                    tipoMovimientoKardex = TipoMovimientoInventario.AjusteEntrada;
                    cantidadMovimiento = command.Cantidad;
                    break;
                case "SALIDA":
                    if (!inventario.TieneStockDisponible(command.Cantidad))
                        throw new InvalidOperationException($"Stock insuficiente. Disponible: {stockAnterior}");
                    inventario.Salida(command.Cantidad);
                    stockNuevo = inventario.Stock.Valor;
                    tipoMovimientoKardex = TipoMovimientoInventario.AjusteSalida;
                    cantidadMovimiento = -command.Cantidad;
                    break;
                case "AJUSTE_DIRECTO":
                    inventario.AjusteDirecto(command.Cantidad);
                    stockNuevo = inventario.Stock.Valor;
                    tipoMovimientoKardex = TipoMovimientoInventario.AjusteDirecto;
                    cantidadMovimiento = command.Cantidad - stockAnterior;
                    break;
                default:
                    throw new InvalidOperationException($"Tipo de movimiento no válido: {command.TipoMovimiento}");
            }

            await _inventarioRepository.ActualizarAsync(inventario, ct);
        }

        var movimiento = new MovimientoInventario(
            0,
            command.SucursalId,
            command.ProductoId,
            cantidadMovimiento,
            tipoMovimientoKardex,
            $"AJU-{command.Motivo}",
            stockAnterior,
            stockNuevo
        );

        await _movimientoRepository.AgregarAsync(movimiento, ct);

        return new AjusteInventarioResponseDto("Ajuste de stock registrado exitosamente", stockNuevo);
    }

    public async Task<IReadOnlyList<ProductoExistenciaDto>> ObtenerExistenciasAsync(CancellationToken ct = default)
    {
        var stockGuerrero = await _inventarioRepository.ObtenerPorSucursalAsync(1, ct);
        var stockCuauhtemoc = await _inventarioRepository.ObtenerPorSucursalAsync(2, ct);

        var dictGuerrero = stockGuerrero.ToDictionary(i => i.ProductoId, i => i.Stock.Valor);
        var dictCuauhtemoc = stockCuauhtemoc.ToDictionary(i => i.ProductoId, i => i.Stock.Valor);

        var productos = await _productoRepository.ObtenerActivosAsync(ct);

        return productos.Select(p => new ProductoExistenciaDto(
            p.Id,
            p.Codigo,
            p.Nombre,
            p.ObtenerCategoria(),
            dictGuerrero.GetValueOrDefault(p.Id, 0),
            dictCuauhtemoc.GetValueOrDefault(p.Id, 0),
            dictGuerrero.GetValueOrDefault(p.Id, 0) + dictCuauhtemoc.GetValueOrDefault(p.Id, 0),
            _stockSettings.StockMinimoDefault,
            p.CostoCompra,
            p.PrecioVenta,
            p.Activo
        )).ToList();
    }

    public async Task ProcesarProductosServicioAsync(
        int sucursalId,
        TipoDisposicion tipoDisposicion,
        string folioReferencia,
        List<(int ProductoId, int Cantidad, bool EsUrna)> productos,
        CancellationToken ct = default)
    {
        var sucursal = await _sucursalRepository.ObtenerPorIdAsync(sucursalId, ct);
        var nombreSucursal = sucursal?.Nombre ?? $"Sucursal #{sucursalId}";

        foreach (var (productoId, cantidad, esUrna) in productos)
        {
            var producto = await _productoRepository.ObtenerPorIdAsync(productoId, ct);
            var nombreProducto = producto?.Nombre ?? $"Producto #{productoId}";

            var inventario = await _inventarioRepository.ObtenerAsync(sucursalId, productoId, ct);
            if (inventario is null)
                throw new InvalidOperationException(
                    $"No hay inventario configurado para \"{nombreProducto}\" en {nombreSucursal}.");

            bool esRenta = false;

            if (tipoDisposicion == TipoDisposicion.Inhumacion)
            {
                // Inhumación: Salida definitiva
                if (!inventario.TieneStockDisponible(cantidad))
                    throw new InvalidOperationException(
                        $"Stock insuficiente para \"{nombreProducto}\" en {nombreSucursal}. Disponible: {inventario.Stock.Valor}, solicitado: {cantidad}.");

                int stockAnterior = inventario.Stock.Valor;
                inventario.Salida(cantidad);

                var movimiento = new MovimientoInventario(
                    0,
                    sucursalId,
                    productoId,
                    -cantidad,
                    TipoMovimientoInventario.SalidaVenta,
                    folioReferencia,
                    stockAnterior,
                    inventario.Stock.Valor
                );

                await _movimientoRepository.AgregarAsync(movimiento, ct);
            }
            else if (tipoDisposicion == TipoDisposicion.Cremacion)
            {
                if (!esUrna)
                {
                    // En cremación, ataúdes son renta (no descuenta stock)
                    esRenta = true;
                }
                else
                {
                    // Urnas sí descuentan stock
                    if (!inventario.TieneStockDisponible(cantidad))
                        throw new InvalidOperationException(
                            $"Stock insuficiente de urnas para \"{nombreProducto}\" en {nombreSucursal}. Disponible: {inventario.Stock.Valor}, solicitado: {cantidad}.");

                    int stockAnterior = inventario.Stock.Valor;
                    inventario.Salida(cantidad);

                    var movimiento = new MovimientoInventario(
                        0,
                        sucursalId,
                        productoId,
                        -cantidad,
                        TipoMovimientoInventario.SalidaVenta,
                        folioReferencia,
                        stockAnterior,
                        inventario.Stock.Valor
                    );

                    await _movimientoRepository.AgregarAsync(movimiento, ct);
                }
            }

            await _inventarioRepository.ActualizarAsync(inventario, ct);
        }
    }
}