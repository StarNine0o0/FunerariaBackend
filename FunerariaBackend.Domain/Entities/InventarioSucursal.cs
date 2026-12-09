using FunerariaBackend.Domain.ValueObjects;

namespace FunerariaBackend.Domain.Entities;

public class InventarioSucursal
{
    public int Id { get; private set; }
    public int SucursalId { get; private set; }
    public int ProductoId { get; private set; }
    public Stock Stock { get; private set; }

    // Navigation properties (not loaded by default, for domain logic only)
    public Sucursal? Sucursal { get; private set; }
    public Producto? Producto { get; private set; }

    private InventarioSucursal() { }

    public InventarioSucursal(int id, int sucursalId, int productoId, int stockInicial = 0)
    {
        if (id < 0) throw new ArgumentException("Id debe ser mayor a 0", nameof(id));
        if (sucursalId <= 0) throw new ArgumentException("SucursalId debe ser mayor a 0", nameof(sucursalId));
        if (productoId <= 0) throw new ArgumentException("ProductoId debe ser mayor a 0", nameof(productoId));
        if (stockInicial < 0) throw new ArgumentException("Stock inicial no puede ser negativo", nameof(stockInicial));

        Id = id;
        SucursalId = sucursalId;
        ProductoId = productoId;
        Stock = new Stock(stockInicial);
    }

    public void Entrada(int cantidad, string motivo = "Entrada")
    {
        if (cantidad <= 0) throw new ArgumentException("Cantidad debe ser mayor a 0", nameof(cantidad));
        Stock = Stock.Sumar(cantidad);
    }

    public void Salida(int cantidad, string motivo = "Salida")
    {
        if (cantidad <= 0) throw new ArgumentException("Cantidad debe ser mayor a 0", nameof(cantidad));
        Stock = Stock.Restar(cantidad);
    }

    public void AjusteDirecto(int nuevoStock, string motivo = "Ajuste directo")
    {
        if (nuevoStock < 0) throw new ArgumentException("Stock no puede ser negativo", nameof(nuevoStock));
        Stock = new Stock(nuevoStock);
    }

    public bool TieneStockDisponible(int cantidad) => Stock.Valor >= cantidad;

    public void SetSucursal(Sucursal sucursal) => Sucursal = sucursal;
    public void SetProducto(Producto producto) => Producto = producto;
}