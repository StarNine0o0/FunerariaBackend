using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using FunerariaBackend.Data;
using FunerariaBackend.DTOs.ServicioFunerario;
using FunerariaBackend.Models;
using FunerariaBackend.Services.Interfaces;
using Microsoft.AspNetCore.Http;

namespace FunerariaBackend.Services.Implementations;

public class ServicioFunerarioService : IServicioFunerarioService
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;
    private const long MaxTamanoArchivo = 7 * 1024 * 1024; // 7 MB
    private static readonly string[] ExtensionesPermitidas = { ".pdf", ".jpg", ".jpeg", ".png" };

    public ServicioFunerarioService(AppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    public async Task<ServicioFunerarioResponseDto?> ObtenerPorIdOFolioAsync(string idOrFolio)
    {
        bool esId = int.TryParse(idOrFolio, out int id);

        var servicio = await _db.ServiciosFunerarios
            .Include(s => s.Sucursal)
            .Include(s => s.Detalles)
                .ThenInclude(d => d.Producto)
            .Include(s => s.Documentos)
            .FirstOrDefaultAsync(s => esId ? s.Id == id : s.Folio == idOrFolio);

        if (servicio is null)
            return null;

        return MapToResponseDto(servicio);
    }

    public async Task<List<ServicioFunerarioListDto>> ListarAsync(string? buscar = null)
    {
        var query = _db.ServiciosFunerarios
            .Include(s => s.Sucursal)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            query = query.Where(s => s.NombreFinado.Contains(buscar) ||
                                     s.FamiliarResponsable.Contains(buscar) ||
                                     s.Folio.Contains(buscar));
        }

        var lista = await query
            .OrderByDescending(s => s.FechaServicio)
            .Select(s => new ServicioFunerarioListDto(
                s.Id,
                s.Folio,
                s.SucursalId,
                s.Sucursal!.Nombre,
                s.NombreFinado,
                s.FamiliarResponsable,
                s.TipoDisposicion,
                s.LugarVelacion,
                s.FechaServicio,
                s.TotalCobrado,
                s.CostoTotal,
                s.TotalCobrado - s.CostoTotal,
                s.Pagado
            ))
            .ToListAsync();

        return lista;
    }

    public async Task<CrearServicioResponseDto> CrearAsync(CrearServicioDto dto)
    {
        using var transaccion = await _db.Database.BeginTransactionAsync();

        try
        {
            // Validar duplicidad de Folio
            var existeFolio = await _db.ServiciosFunerarios.AnyAsync(s => s.Folio == dto.Folio);
            if (existeFolio)
                throw new InvalidOperationException($"El folio '{dto.Folio}' ya se encuentra registrado.");

            decimal totalCobradoServicio = 0;
            decimal costoTotalServicio = 0;
            var detallesServicio = new List<DetalleServicio>();

            // Obtener el nombre de la sucursal para mensajes claros
            var sucursal = await _db.Sucursales.FindAsync(dto.SucursalId);
            string nombreSucursal = sucursal?.Nombre ?? $"ID {dto.SucursalId}";

            // Procesar cada producto asignado al servicio
            foreach (var item in dto.Productos)
            {
                var producto = await _db.Productos.FindAsync(item.ProductoId);
                if (producto is null)
                    throw new InvalidOperationException($"El producto ID {item.ProductoId} no existe.");

                bool esRenta = false;

                // Regla de Negocio de Inventario según la Disposición
                if (dto.TipoDisposicion == TipoDisposicion.Inhumacion)
                {
                    // En Inhumación: Salida definitiva del stock del almacén de la sucursal
                    var inventario = await _db.InventariosSucursales
                        .FirstOrDefaultAsync(i => i.SucursalId == dto.SucursalId && i.ProductoId == item.ProductoId);

                    if (inventario is null || inventario.Stock < item.Cantidad)
                        throw new InvalidOperationException($"Stock insuficiente de '{producto.Nombre}' en la {nombreSucursal}.");

                    inventario.Stock -= item.Cantidad;

                    // Registrar salida en Kárdex
                    _db.MovimientosInventario.Add(new MovimientoInventario
                    {
                        SucursalId = dto.SucursalId,
                        ProductoId = item.ProductoId,
                        Cantidad = -item.Cantidad,
                        TipoMovimiento = TipoMovimiento.SalidaVenta,
                        FolioReferencia = dto.Folio
                    });
                }
                else if (dto.TipoDisposicion == TipoDisposicion.Cremacion)
                {
                    // En Cremación: Si es ataúd se marca como RENTA (no descuenta stock). Si es urna, sí descuenta.
                    if (producto.Tipo != TipoProducto.Urna)
                    {
                        esRenta = true; // Se presta para la velación
                    }
                    else
                    {
                        var inventario = await _db.InventariosSucursales
                            .FirstOrDefaultAsync(i => i.SucursalId == dto.SucursalId && i.ProductoId == item.ProductoId);

                        if (inventario is null || inventario.Stock < item.Cantidad)
                            throw new InvalidOperationException($"Stock insuficiente de urnas '{producto.Nombre}' en la {nombreSucursal}.");

                        inventario.Stock -= item.Cantidad;

                        _db.MovimientosInventario.Add(new MovimientoInventario
                        {
                            SucursalId = dto.SucursalId,
                            ProductoId = item.ProductoId,
                            Cantidad = -item.Cantidad,
                            TipoMovimiento = TipoMovimiento.SalidaVenta,
                            FolioReferencia = dto.Folio
                        });
                    }
                }

                decimal precioCobrado = item.PrecioCobradoOverride ?? producto.PrecioVenta;
                totalCobradoServicio += precioCobrado * item.Cantidad;
                costoTotalServicio += producto.CostoCompra * item.Cantidad;

                detallesServicio.Add(new DetalleServicio
                {
                    ProductoId = item.ProductoId,
                    Cantidad = item.Cantidad,
                    EsRenta = esRenta,
                    CostoUnitario = producto.CostoCompra,
                    PrecioCobrado = precioCobrado
                });
            }

            // Instanciar y guardar la cabecera del servicio
            var nuevoServicio = new ServicioFunerario
            {
                Folio = dto.Folio,
                SucursalId = dto.SucursalId,
                NombreFinado = dto.NombreFinado,
                FamiliarResponsable = dto.FamiliarResponsable,
                TipoDisposicion = dto.TipoDisposicion,
                LugarVelacion = dto.LugarVelacion,
                FechaServicio = dto.FechaServicio ?? DateTime.UtcNow,
                TotalCobrado = totalCobradoServicio,
                CostoTotal = costoTotalServicio,
                Pagado = dto.Pagado,
                Detalles = detallesServicio
            };

            _db.ServiciosFunerarios.Add(nuevoServicio);
            await _db.SaveChangesAsync();
            await transaccion.CommitAsync();

            return new CrearServicioResponseDto(
                nuevoServicio.Id,
                nuevoServicio.Folio,
                nuevoServicio.NombreFinado,
                nuevoServicio.TotalCobrado,
                nuevoServicio.CostoTotal,
                nuevoServicio.TotalCobrado - nuevoServicio.CostoTotal,
                "Servicio guardado con éxito"
            );
        }
        catch
        {
            await transaccion.RollbackAsync();
            throw;
        }
    }

    public async Task<DocumentoCreadoResponseDto> SubirDocumentoAsync(int servicioId, int tipoDoc, IFormFile archivo)
    {
        // Validar que el expediente exista
        var servicio = await _db.ServiciosFunerarios.FindAsync(servicioId);
        if (servicio is null)
            throw new InvalidOperationException("El servicio funerario no existe.");

        // Validaciones de tamaño y formato
        if (archivo.Length > MaxTamanoArchivo)
            throw new InvalidOperationException("El archivo excede el tamaño máximo permitido de 7 MB.");

        var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();
        if (string.IsNullOrEmpty(extension) || !ExtensionesPermitidas.Contains(extension))
            throw new InvalidOperationException("Formato no permitido. Solo se aceptan archivos PDF e imágenes (JPG, PNG).");

        // Guardar en carpeta física segura (wwwroot/uploads/expedientes)
        var webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        var carpetaUploads = Path.Combine(webRoot, "uploads", "expedientes");

        if (!Directory.Exists(carpetaUploads))
            Directory.CreateDirectory(carpetaUploads);

        var nombreArchivoUnico = $"{servicio.Folio}_{Guid.NewGuid()}{extension}";
        var rutaFisicaCompleta = Path.Combine(carpetaUploads, nombreArchivoUnico);

        using (var stream = new FileStream(rutaFisicaCompleta, FileMode.Create))
        {
            await archivo.CopyToAsync(stream);
        }

        var rutaRelativaWeb = $"/uploads/expedientes/{nombreArchivoUnico}";

        var nuevoDocumento = new DocumentoServicio
        {
            ServicioFunerarioId = servicioId,
            TipoDoc = (TipoDocumento)tipoDoc,
            NombreArchivo = archivo.FileName,
            RutaAlmacenamiento = rutaRelativaWeb,
            FechaSubida = DateTime.UtcNow
        };

        _db.DocumentosServicio.Add(nuevoDocumento);
        await _db.SaveChangesAsync();

        return new DocumentoCreadoResponseDto(
            nuevoDocumento.Id,
            archivo.FileName,
            tipoDoc,
            nuevoDocumento.NombreArchivo,
            nuevoDocumento.RutaAlmacenamiento,
            nuevoDocumento.FechaSubida,
            "Documento adjuntado exitosamente."
        );
    }

    public async Task<List<DocumentoServicioResponseDto>> ObtenerDocumentosAsync(int servicioId)
    {
        var documentos = await _db.DocumentosServicio
            .Where(d => d.ServicioFunerarioId == servicioId)
            .Select(d => new DocumentoServicioResponseDto(
                d.Id,
                d.TipoDoc,
                d.NombreArchivo,
                d.RutaAlmacenamiento,
                d.FechaSubida
            ))
            .ToListAsync();

        return documentos;
    }

    public async Task<bool> EliminarDocumentoAsync(int documentoId)
    {
        var doc = await _db.DocumentosServicio.FindAsync(documentoId);
        if (doc is null)
            return false;

        // Intentar borrar el archivo físico del disco
        if (!string.IsNullOrEmpty(doc.RutaAlmacenamiento))
        {
            var webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var rutaRelativaLimpia = doc.RutaAlmacenamiento.TrimStart('/');
            var rutaFisica = Path.Combine(webRoot, rutaRelativaLimpia);

            if (File.Exists(rutaFisica))
            {
                File.Delete(rutaFisica);
            }
        }

        // Eliminar el registro en la base de datos
        _db.DocumentosServicio.Remove(doc);
        await _db.SaveChangesAsync();

        return true;
    }

    private static ServicioFunerarioResponseDto MapToResponseDto(ServicioFunerario servicio)
    {
        return new ServicioFunerarioResponseDto(
            servicio.Id,
            servicio.Folio,
            servicio.SucursalId,
            servicio.Sucursal?.Nombre ?? string.Empty,
            servicio.NombreFinado,
            servicio.FamiliarResponsable,
            servicio.TipoDisposicion,
            servicio.LugarVelacion,
            servicio.FechaServicio,
            servicio.TotalCobrado,
            servicio.CostoTotal,
            servicio.TotalCobrado - servicio.CostoTotal,
            servicio.Pagado,
            servicio.Detalles.Select(d => new DetalleServicioResponseDto(
                d.Id,
                d.ProductoId,
                d.Producto?.Nombre ?? string.Empty,
                d.Cantidad,
                d.EsRenta,
                d.CostoUnitario,
                d.PrecioCobrado
            )).ToList(),
            servicio.Documentos.Select(d => new DocumentoServicioResponseDto(
                d.Id,
                d.TipoDoc,
                d.NombreArchivo,
                d.RutaAlmacenamiento,
                d.FechaSubida
            )).ToList()
        );
    }
}