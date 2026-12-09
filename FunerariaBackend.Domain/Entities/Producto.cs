namespace FunerariaBackend.Domain.Entities;

public enum TipoProducto
{
    AtaudMadera,
    AtaudMetalico,
    AtaudJumbo,
    AtaudInfantilMadera,
    AtaudInfantilMetalico,
    Urna
}

public class Producto
{
    public int Id { get; private set; }
    public string Codigo { get; private set; } = string.Empty;
    public string Nombre { get; private set; } = string.Empty;
    public string? Medidas { get; private set; }
    public TipoProducto Tipo { get; private set; }
    public decimal CostoCompra { get; private set; }
    public decimal PrecioVenta { get; private set; }
    public bool Activo { get; private set; } = true;

    private Producto() { }

    public Producto(int id, string codigo, string nombre, string? medidas, TipoProducto tipo, decimal costoCompra, decimal precioVenta)
    {
        if (id < 0) throw new ArgumentException("Id no puede ser negativo", nameof(id));
        if (string.IsNullOrWhiteSpace(codigo)) throw new ArgumentException("Código es requerido", nameof(codigo));
        if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("Nombre es requerido", nameof(nombre));
        if (costoCompra < 0) throw new ArgumentException("Costo de compra no puede ser negativo", nameof(costoCompra));
        if (precioVenta < 0) throw new ArgumentException("Precio de venta no puede ser negativo", nameof(precioVenta));

        Id = id;
        Codigo = codigo.Trim().ToUpperInvariant();
        Nombre = nombre.Trim();
        Medidas = medidas?.Trim();
        Tipo = tipo;
        CostoCompra = costoCompra;
        PrecioVenta = precioVenta;
    }

    public void Actualizar(string codigo, string nombre, string? medidas, TipoProducto tipo, decimal costoCompra, decimal precioVenta)
    {
        if (string.IsNullOrWhiteSpace(codigo)) throw new ArgumentException("Código es requerido", nameof(codigo));
        if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("Nombre es requerido", nameof(nombre));
        if (costoCompra < 0) throw new ArgumentException("Costo de compra no puede ser negativo", nameof(costoCompra));
        if (precioVenta < 0) throw new ArgumentException("Precio de venta no puede ser negativo", nameof(precioVenta));

        Codigo = codigo.Trim().ToUpperInvariant();
        Nombre = nombre.Trim();
        Medidas = medidas?.Trim();
        Tipo = tipo;
        CostoCompra = costoCompra;
        PrecioVenta = precioVenta;
    }

    public void Activar() => Activo = true;
    public void Desactivar() => Activo = false;

    public string ObtenerCategoria()
    {
        return Tipo switch
        {
            TipoProducto.AtaudMadera or TipoProducto.AtaudMetalico or TipoProducto.AtaudJumbo
                or TipoProducto.AtaudInfantilMadera or TipoProducto.AtaudInfantilMetalico => "Ataúdes",
            TipoProducto.Urna => "Urnas",
            _ => "Insumos"
        };
    }

    public bool EsAtaud() => Tipo != TipoProducto.Urna;
    public bool EsUrna() => Tipo == TipoProducto.Urna;
}