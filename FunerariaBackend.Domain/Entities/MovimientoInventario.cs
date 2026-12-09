using FunerariaBackend.Domain.ValueObjects;

namespace FunerariaBackend.Domain.Entities;

public class MovimientoInventario
{
    public int Id { get; private set; }
    public int SucursalId { get; private set; }
    public int ProductoId { get; private set; }
    public int Cantidad { get; private set; } // Positivo = entrada, Negativo = salida
    public TipoMovimientoInventario TipoMovimiento { get; private set; }
    public DateTime Fecha { get; private set; }
    public string? Referencia { get; private set; }
    public int StockAnterior { get; private set; }
    public int StockNuevo { get; private set; }
    public string? Usuario { get; private set; }

    // Navigation properties
    public Sucursal? Sucursal { get; private set; }
    public Producto? Producto { get; private set; }

    private MovimientoInventario() { }

    public MovimientoInventario(
        int id,
        int sucursalId,
        int productoId,
        int cantidad,
        TipoMovimientoInventario tipoMovimiento,
        string? referencia,
        int stockAnterior,
        int stockNuevo,
        string? usuario = null)
    {
        if (id < 0) throw new ArgumentException("Id no puede ser negativo", nameof(id));
        if (sucursalId < 0) throw new ArgumentException("SucursalId no puede ser negativo", nameof(sucursalId));
        if (productoId < 0) throw new ArgumentException("ProductoId no puede ser negativo", nameof(productoId));
        if (cantidad == 0) throw new ArgumentException("Cantidad no puede ser 0", nameof(cantidad));
        if (stockAnterior < 0) throw new ArgumentException("Stock anterior no puede ser negativo", nameof(stockAnterior));
        if (stockNuevo < 0) throw new ArgumentException("Stock nuevo no puede ser negativo", nameof(stockNuevo));

        Id = id;
        SucursalId = sucursalId;
        ProductoId = productoId;
        Cantidad = cantidad;
        TipoMovimiento = tipoMovimiento;
        Fecha = DateTime.UtcNow;
        Referencia = referencia?.Trim();
        StockAnterior = stockAnterior;
        StockNuevo = stockNuevo;
        Usuario = usuario?.Trim();
    }

    public bool EsEntrada => Cantidad > 0;
    public bool EsSalida => Cantidad < 0;
    public int CantidadAbsoluta => Math.Abs(Cantidad);

    public void SetSucursal(Sucursal sucursal) => Sucursal = sucursal;
    public void SetProducto(Producto producto) => Producto = producto;
}