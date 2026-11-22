using FunerariaBackend.DTOs.Inventario;
using FunerariaBackend.DTOs.Producto;
using FunerariaBackend.Models;

namespace FunerariaBackend.Services.Interfaces;

public interface IProductoService
{
    Task<List<Producto>> ObtenerTodosActivosAsync();
    Task<Producto?> ObtenerPorIdAsync(int id);
    Task<Producto> CrearAsync(CrearProductoDto dto);
    Task<Producto> ActualizarAsync(int id, CrearProductoDto dto);

    // Nuevo: Obtener productos con existencia combinada (para frontend Inventario)
    Task<List<ProductoExistenciaDto>> ObtenerExistenciasAsync();
}