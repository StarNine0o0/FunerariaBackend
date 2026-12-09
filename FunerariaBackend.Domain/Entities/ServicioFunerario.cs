using FunerariaBackend.Domain.ValueObjects;

namespace FunerariaBackend.Domain.Entities;

public class ServicioFunerario
{
    public int Id { get; private set; }
    public Folio Folio { get; private set; }
    public int SucursalId { get; private set; }
    public string NombreFinado { get; private set; } = string.Empty;
    public string FamiliarResponsable { get; private set; } = string.Empty;
    public TipoDisposicion TipoDisposicion { get; private set; }
    public LugarVelacion LugarVelacion { get; private set; }
    public DateTime FechaServicio { get; private set; }
    public Money TotalCobrado { get; private set; }
    public Money CostoTotal { get; private set; }
    public bool Pagado { get; private set; }

    // Navigation properties
    public Sucursal? Sucursal { get; private set; }
    public readonly List<DetalleServicio> Detalles = new();
    public readonly List<DocumentoServicio> Documentos = new();
    public ICollection<ServicioCargoExtra> CargosExtras { get; set; } = new List<ServicioCargoExtra>();

    private ServicioFunerario() { }

    public ServicioFunerario(
        int id,
        Folio folio,
        int sucursalId,
        string nombreFinado,
        string familiarResponsable,
        TipoDisposicion tipoDisposicion,
        LugarVelacion lugarVelacion,
        DateTime fechaServicio,
        Money totalCobrado,
        Money costoTotal,
        bool pagado)
    {
        if (id < 0) throw new ArgumentException("Id no puede ser negativo", nameof(id));
        if (sucursalId < 0) throw new ArgumentException("SucursalId no puede ser negativo", nameof(sucursalId));
        if (string.IsNullOrWhiteSpace(nombreFinado)) throw new ArgumentException("Nombre del finado es requerido", nameof(nombreFinado));
        if (string.IsNullOrWhiteSpace(familiarResponsable)) throw new ArgumentException("Familiar responsable es requerido", nameof(familiarResponsable));

        Id = id;
        Folio = folio;
        SucursalId = sucursalId;
        NombreFinado = nombreFinado.Trim();
        FamiliarResponsable = familiarResponsable.Trim();
        TipoDisposicion = tipoDisposicion;
        LugarVelacion = lugarVelacion;
        FechaServicio = fechaServicio;
        TotalCobrado = totalCobrado;
        CostoTotal = costoTotal;
        Pagado = pagado;
    }

    public void AgregarDetalle(DetalleServicio detalle)
    {
        if (detalle is null) throw new ArgumentNullException(nameof(detalle));
        Detalles.Add(detalle);
    }

    public void AgregarDocumento(DocumentoServicio documento)
    {
        if (documento is null) throw new ArgumentNullException(nameof(documento));
        Documentos.Add(documento);
    }

    public void RemoverDocumento(int documentoId)
    {
        var doc = Documentos.FirstOrDefault(d => d.Id == documentoId);
        if (doc is not null) Documentos.Remove(doc);
    }

    public void MarcarComoPagado()
    {
        Pagado = true;
    }

    public ServicioCargoExtra AgregarCargoExtra(string concepto, decimal monto, bool revertirPagadoSiAplica = true)
    {
        if (string.IsNullOrWhiteSpace(concepto))
            throw new ArgumentException("El concepto del cargo adicional es obligatorio.", nameof(concepto));

        if (monto <= 0)
            throw new ArgumentOutOfRangeException(nameof(monto), "El monto del cargo adicional debe ser mayor a cero.");

        var cargo = new ServicioCargoExtra
        {
            Concepto = concepto.Trim(),
            Monto = monto,
            FechaRegistro = DateTime.UtcNow
        };

        CargosExtras.Add(cargo);
        TotalCobrado = new Money(TotalCobrado.Valor + monto);

        if (revertirPagadoSiAplica && Pagado)
        {
            Pagado = false;
        }

        return cargo;
    }

    public void EliminarCargoExtra(ServicioCargoExtra cargo)
    {
        if (CargosExtras.Remove(cargo))
        {
            TotalCobrado = new Money(Math.Max(0, TotalCobrado.Valor - cargo.Monto));
        }
    }

    public Money CalcularUtilidad() => TotalCobrado.Restar(CostoTotal);

    public decimal CalcularMargenPorcentaje()
    {
        if (TotalCobrado.Valor == 0) return 0;
        return Math.Round((CalcularUtilidad().Valor / TotalCobrado.Valor) * 100, 2);
    }

    public void SetSucursal(Sucursal sucursal) => Sucursal = sucursal;
}