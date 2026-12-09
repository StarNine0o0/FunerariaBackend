using FunerariaBackend.Domain.ValueObjects;

namespace FunerariaBackend.Domain.Entities;

public class DetalleServicio
{
    public int Id { get; private set; }
    public int ServicioFunerarioId { get; private set; }
    public int ProductoId { get; private set; }
    public int Cantidad { get; private set; }
    public bool EsRenta { get; private set; }
    public Money CostoUnitario { get; private set; }
    public Money PrecioCobrado { get; private set; }

    // Navigation properties
    public ServicioFunerario? ServicioFunerario { get; private set; }
    public Producto? Producto { get; private set; }

    private DetalleServicio() { }

    public DetalleServicio(
        int id,
        int servicioFunerarioId,
        int productoId,
        int cantidad,
        bool esRenta,
        Money costoUnitario,
        Money precioCobrado)
    {
        if (id < 0) throw new ArgumentException("Id no puede ser negativo", nameof(id));
        if (servicioFunerarioId < 0) throw new ArgumentException("ServicioFunerarioId no puede ser negativo", nameof(servicioFunerarioId));
        if (productoId < 0) throw new ArgumentException("ProductoId no puede ser negativo", nameof(productoId));
        if (cantidad <= 0) throw new ArgumentException("Cantidad debe ser mayor a 0", nameof(cantidad));

        Id = id;
        ServicioFunerarioId = servicioFunerarioId;
        ProductoId = productoId;
        Cantidad = cantidad;
        EsRenta = esRenta;
        CostoUnitario = costoUnitario;
        PrecioCobrado = precioCobrado;
    }

    public Money CalcularCostoTotal() => CostoUnitario.Multiplicar(Cantidad);
    public Money CalcularIngresoTotal() => PrecioCobrado.Multiplicar(Cantidad);
    public Money CalcularUtilidad() => CalcularIngresoTotal().Restar(CalcularCostoTotal());

    public void SetProducto(Producto producto) => Producto = producto;
    public void SetServicioFunerario(ServicioFunerario servicio) => ServicioFunerario = servicio;
}