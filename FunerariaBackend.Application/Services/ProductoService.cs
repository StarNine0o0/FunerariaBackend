using FunerariaBackend.Application.DTOs;
using FunerariaBackend.Application.Interfaces;
using FunerariaBackend.Domain.Entities;
using FunerariaBackend.Domain.Interfaces;

namespace FunerariaBackend.Application.Services;

public class ProductoService : IProductoService
{
    private readonly IProductoRepository _productoRepository;

    public ProductoService(IProductoRepository productoRepository)
    {
        _productoRepository = productoRepository;
    }

    public async Task<IReadOnlyList<Producto>> ObtenerTodosActivosAsync(CancellationToken ct = default)
    {
        return await _productoRepository.ObtenerActivosAsync(ct);
    }

    public async Task<Producto?> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        return await _productoRepository.ObtenerPorIdAsync(id, ct);
    }

    public async Task<Producto> CrearAsync(CrearProductoCommand command, CancellationToken ct = default)
    {
        if (await _productoRepository.ExisteAsync(p => p.Codigo == command.Codigo.ToUpperInvariant(), ct))
            throw new InvalidOperationException($"El código '{command.Codigo}' ya existe.");

        var producto = new Producto(
            0,
            command.Codigo,
            command.Nombre,
            command.Medidas,
            command.Tipo,
            command.CostoCompra,
            command.PrecioVenta
        );

        await _productoRepository.AgregarAsync(producto, ct);
        return producto;
    }

    public async Task<Producto> ActualizarAsync(int id, CrearProductoCommand command, CancellationToken ct = default)
    {
        var producto = await _productoRepository.ObtenerPorIdAsync(id, ct);
        if (producto is null)
            throw new InvalidOperationException("Producto no encontrado");

        if (await _productoRepository.ExisteAsync(p => p.Codigo == command.Codigo.ToUpperInvariant() && p.Id != id, ct))
            throw new InvalidOperationException($"El código '{command.Codigo}' ya existe en otro producto.");

        producto.Actualizar(command.Codigo, command.Nombre, command.Medidas, command.Tipo, command.CostoCompra, command.PrecioVenta);
        await _productoRepository.ActualizarAsync(producto, ct);
        return producto;
    }
}