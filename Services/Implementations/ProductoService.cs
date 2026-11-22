using Microsoft.EntityFrameworkCore;
using FunerariaBackend.Data;
using FunerariaBackend.DTOs.Inventario;
using FunerariaBackend.DTOs.Producto;
using FunerariaBackend.Models;
using FunerariaBackend.Services.Interfaces;

namespace FunerariaBackend.Services.Implementations;

public class ProductoService : IProductoService
{
    private readonly AppDbContext _db;

    public ProductoService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Producto>> ObtenerTodosActivosAsync()
    {
        return await _db.Productos.Where(p => p.Activo).ToListAsync();
    }

    public async Task<Producto?> ObtenerPorIdAsync(int id)
    {
        return await _db.Productos.FindAsync(id);
    }

    public async Task<Producto> CrearAsync(CrearProductoDto dto)
    {
        var producto = new Producto
        {
            Codigo = dto.Codigo,
            Nombre = dto.Nombre,
            Medidas = dto.Medidas,
            Tipo = dto.Tipo,
            CostoCompra = dto.CostoCompra,
            PrecioVenta = dto.PrecioVenta
        };

        _db.Productos.Add(producto);
        await _db.SaveChangesAsync();

        return producto;
    }

    public async Task<Producto> ActualizarAsync(int id, CrearProductoDto dto)
    {
        var producto = await _db.Productos.FindAsync(id);
        if (producto is null)
            throw new InvalidOperationException("Producto no encontrado");

        producto.Codigo = dto.Codigo;
        producto.Nombre = dto.Nombre;
        producto.Medidas = dto.Medidas;
        producto.Tipo = dto.Tipo;
        producto.CostoCompra = dto.CostoCompra;
        producto.PrecioVenta = dto.PrecioVenta;

        await _db.SaveChangesAsync();
        return producto;
    }

    // Nuevo: Obtener productos con existencia combinada (para frontend Inventario)
    public async Task<List<ProductoExistenciaDto>> ObtenerExistenciasAsync()
    {
        // Obtener stock por sucursal
        var stockGuerrero = await _db.InventariosSucursales
            .Where(i => i.SucursalId == 1)
            .ToDictionaryAsync(i => i.ProductoId, i => i.Stock);

        var stockCuauhtemoc = await _db.InventariosSucursales
            .Where(i => i.SucursalId == 2)
            .ToDictionaryAsync(i => i.ProductoId, i => i.Stock);

        // Obtener productos activos y proyectar a DTO con stock
        var productos = await _db.Productos
            .Where(p => p.Activo)
            .Select(p => new ProductoExistenciaDto(
                p.Id,
                p.Codigo,
                p.Nombre,
                MapearCategoria(p.Tipo),
                stockGuerrero.GetValueOrDefault(p.Id, 0),
                stockCuauhtemoc.GetValueOrDefault(p.Id, 0),
                stockGuerrero.GetValueOrDefault(p.Id, 0) + stockCuauhtemoc.GetValueOrDefault(p.Id, 0),
                2, // Stock mínimo por defecto (configurable)
                p.CostoCompra,
                p.PrecioVenta,
                p.Activo
            ))
            .ToListAsync();

        return productos;
    }

    private static string MapearCategoria(TipoProducto tipo)
    {
        return tipo switch
        {
            TipoProducto.AtaudMadera or TipoProducto.AtaudMetalico or TipoProducto.AtaudJumbo
                or TipoProducto.AtaudInfantilMadera or TipoProducto.AtaudInfantilMetalico => "Ataúdes",
            TipoProducto.Urna => "Urnas",
            _ => "Insumos"
        };
    }
}