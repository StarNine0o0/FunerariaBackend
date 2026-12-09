using FunerariaBackend.Application.DTOs;
using FunerariaBackend.Application.Interfaces;
using FunerariaBackend.Domain.Entities;
using FunerariaBackend.Domain.Interfaces;
using FunerariaBackend.Domain.ValueObjects;

namespace FunerariaBackend.Application.Services;

public class ServicioFunerarioService : IServicioFunerarioService
{
    private readonly IServicioFunerarioRepository _servicioRepository;
    private readonly IProductoRepository _productoRepository;
    private readonly IInventarioRepository _inventarioRepository;
    private readonly IMovimientoInventarioRepository _movimientoRepository;
    private readonly IDocumentoServicioRepository _documentoRepository;
    private readonly IInventarioService _inventarioService;
    private readonly IFileStorage _fileStorage;

    public ServicioFunerarioService(
        IServicioFunerarioRepository servicioRepository,
        IProductoRepository productoRepository,
        IInventarioRepository inventarioRepository,
        IMovimientoInventarioRepository movimientoRepository,
        IDocumentoServicioRepository documentoRepository,
        IInventarioService inventarioService,
        IFileStorage fileStorage)
    {
        _servicioRepository = servicioRepository;
        _productoRepository = productoRepository;
        _inventarioRepository = inventarioRepository;
        _movimientoRepository = movimientoRepository;
        _documentoRepository = documentoRepository;
        _inventarioService = inventarioService;
        _fileStorage = fileStorage;
    }

    public async Task<ServicioFunerarioResponseDto?> ObtenerPorIdOFolioAsync(string idOrFolio, CancellationToken ct = default)
    {
        if (int.TryParse(idOrFolio, out var id))
        {
            var servicio = await _servicioRepository.ObtenerConDetallesAsync(id, ct);
            return servicio is null ? null : MapearAResponseDto(servicio);
        }

        var servicioFolio = await _servicioRepository.ObtenerPorFolioAsync(idOrFolio, ct);
        return servicioFolio is null ? null : MapearAResponseDto(servicioFolio);
    }

    public async Task<IReadOnlyList<ServicioFunerarioListDto>> ListarAsync(string? busqueda = null, CancellationToken ct = default)
    {
        var servicios = await _servicioRepository.ListarAsync(busqueda, ct);
        return servicios.Select(MapearAListDto).ToList();
    }

    public async Task<CrearServicioResponseDto> CrearAsync(CrearServicioFunerarioCommand command, CancellationToken ct = default)
    {
        // Validar duplicidad de folio
        var folioVo = new Folio(command.Folio);
        if (await _servicioRepository.ExisteAsync(s => s.Folio == folioVo, ct))
            throw new InvalidOperationException($"El folio '{command.Folio}' ya se encuentra registrado.");

        // Validar productos y obtener información
        var productosInfo = new List<(Producto Producto, int Cantidad, decimal PrecioCobrado)>();
        decimal totalCobrado = 0;
        decimal costoTotal = 0;

        foreach (var item in command.Productos)
        {
            var producto = await _productoRepository.ObtenerPorIdAsync(item.ProductoId, ct);
            if (producto is null)
                throw new InvalidOperationException($"El producto ID {item.ProductoId} no existe.");

            if (!producto.Activo)
                throw new InvalidOperationException($"El producto '{producto.Nombre}' no está activo.");

            var precioCobrado = item.PrecioCobradoOverride ?? producto.PrecioVenta;
            productosInfo.Add((producto, item.Cantidad, precioCobrado));

            totalCobrado += precioCobrado * item.Cantidad;
            costoTotal += producto.CostoCompra * item.Cantidad;
        }

        // Validar cargos extra (sin sumarlos aquí para no duplicar el monto al agregarlos a la entidad)
        if (command.CargosExtras is not null)
        {
            foreach (var cargo in command.CargosExtras)
            {
                if (string.IsNullOrWhiteSpace(cargo.Concepto))
                    throw new InvalidOperationException("El concepto del cargo extra es obligatorio.");
                if (cargo.Monto <= 0)
                    throw new InvalidOperationException("El monto del cargo extra debe ser mayor a cero.");
            }
        }

        // Crear el servicio funerario (totalCobrado inicial corresponde solo a productos)
        var servicio = new ServicioFunerario(
            0, // Id se asigna al guardar
            new Folio(command.Folio),
            command.SucursalId,
            command.NombreFinado,
            command.FamiliarResponsable,
            command.TipoDisposicion,
            command.LugarVelacion,
            command.FechaServicio ?? DateTime.UtcNow,
            new Money(totalCobrado),
            new Money(costoTotal),
            command.Pagado
        );

        // Agregar cargos extra al servicio (aquí se suman una sola vez a TotalCobrado)
        if (command.CargosExtras is not null)
        {
            foreach (var cargo in command.CargosExtras)
            {
                servicio.AgregarCargoExtra(cargo.Concepto, cargo.Monto, revertirPagadoSiAplica: false);
            }
        }

        // Procesar inventario usando el servicio de inventario (delegar lógica de stock)
        await _inventarioService.ProcesarProductosServicioAsync(
            command.SucursalId,
            command.TipoDisposicion,
            command.Folio,
            productosInfo.Select(p => (p.Producto.Id, p.Cantidad, p.Producto.EsUrna())).ToList(),
            ct);

        // Agregar detalles al servicio
        foreach (var (producto, cantidad, precioCobrado) in productosInfo)
        {
            var esRenta = command.TipoDisposicion == TipoDisposicion.Cremacion && producto.EsAtaud();
            var detalle = new DetalleServicio(
                0,
                servicio.Id,
                producto.Id,
                cantidad,
                esRenta,
                new Money(producto.CostoCompra),
                new Money(precioCobrado)
            );
            detalle.SetProducto(producto);
            servicio.AgregarDetalle(detalle);
        }

        // Guardar servicio
        await _servicioRepository.AgregarAsync(servicio, ct);

        return new CrearServicioResponseDto(
            servicio.Id,
            servicio.Folio.Valor,
            servicio.NombreFinado,
            servicio.TotalCobrado.Valor,
            servicio.CostoTotal.Valor,
            servicio.CalcularUtilidad().Valor,
            "Servicio guardado con éxito"
        );
    }

    public async Task<bool> MarcarComoPagadoAsync(int id, CancellationToken ct = default)
    {
        var servicio = await _servicioRepository.ObtenerPorIdAsync(id, ct);
        if (servicio is null)
            return false;

        if (!servicio.Pagado)
        {
            servicio.MarcarComoPagado();
            await _servicioRepository.ActualizarAsync(servicio, ct);
        }

        return true;
    }

    public async Task<DocumentoServicioResponseDto> SubirDocumentoAsync(
        int servicioId, int tipoDoc, Stream archivo, string nombreArchivo, CancellationToken ct = default)
    {
        var servicio = await _servicioRepository.ObtenerPorIdAsync(servicioId, ct);
        if (servicio is null)
            throw new InvalidOperationException("El servicio funerario no existe.");

        var ruta = await _fileStorage.GuardarAsync(archivo, nombreArchivo, "expedientes", ct);

        var documento = new DocumentoServicio(
            0,
            servicioId,
            (TipoDocumentoServicio)tipoDoc,
            nombreArchivo,
            ruta
        );

        await _documentoRepository.AgregarAsync(documento, ct);

        return new DocumentoServicioResponseDto(
            documento.Id,
            documento.TipoDoc,
            documento.NombreArchivoOriginal,
            documento.RutaAlmacenamiento.Valor,
            documento.FechaSubida
        );
    }

    public async Task<IReadOnlyList<DocumentoServicioResponseDto>> ObtenerDocumentosAsync(int servicioId, CancellationToken ct = default)
    {
        var documentos = await _documentoRepository.ObtenerPorServicioAsync(servicioId, ct);
        return documentos.Select(d => new DocumentoServicioResponseDto(
            d.Id,
            d.TipoDoc,
            d.NombreArchivoOriginal,
            d.RutaAlmacenamiento.Valor,
            d.FechaSubida
        )).ToList();
    }

    public async Task<bool> EliminarDocumentoAsync(int documentoId, CancellationToken ct = default)
    {
        var documento = await _documentoRepository.ObtenerPorIdAsync(documentoId, ct);
        if (documento is null)
            return false;

        await _fileStorage.EliminarAsync(documento.RutaAlmacenamiento, ct);
        await _documentoRepository.EliminarAsync(documento, ct);
        return true;
    }

    private static ServicioFunerarioResponseDto MapearAResponseDto(ServicioFunerario servicio)
    {
        return new ServicioFunerarioResponseDto(
            servicio.Id,
            servicio.Folio.Valor,
            servicio.SucursalId,
            servicio.Sucursal?.Nombre ?? string.Empty,
            servicio.NombreFinado,
            servicio.FamiliarResponsable,
            servicio.TipoDisposicion,
            servicio.LugarVelacion,
            servicio.FechaServicio,
            servicio.TotalCobrado.Valor,
            servicio.CostoTotal.Valor,
            servicio.CalcularUtilidad().Valor,
            servicio.Pagado,
            servicio.Detalles.Select(d => new DetalleServicioResponseDto(
                d.Id,
                d.ProductoId,
                d.Producto?.Nombre ?? string.Empty,
                d.Cantidad,
                d.EsRenta,
                d.CostoUnitario.Valor,
                d.PrecioCobrado.Valor
            )).ToList(),
            servicio.Documentos.Select(d => new DocumentoServicioResponseDto(
                d.Id,
                d.TipoDoc,
                d.NombreArchivoOriginal,
                d.RutaAlmacenamiento.Valor,
                d.FechaSubida
            )).ToList(),
            servicio.CargosExtras.Select(c => new CargoExtraResponseDto(
                c.Id,
                c.ServicioFunerarioId,
                c.Concepto,
                c.Monto,
                c.FechaRegistro
            )).ToList()
        );
    }

    private static ServicioFunerarioListDto MapearAListDto(ServicioFunerario servicio)
    {
        return new ServicioFunerarioListDto(
            servicio.Id,
            servicio.Folio.Valor,
            servicio.SucursalId,
            servicio.Sucursal?.Nombre ?? string.Empty,
            servicio.NombreFinado,
            servicio.FamiliarResponsable,
            servicio.TipoDisposicion,
            servicio.LugarVelacion,
            servicio.FechaServicio,
            servicio.TotalCobrado.Valor,
            servicio.CostoTotal.Valor,
            servicio.CalcularUtilidad().Valor,
            servicio.Pagado
        );
    }
}