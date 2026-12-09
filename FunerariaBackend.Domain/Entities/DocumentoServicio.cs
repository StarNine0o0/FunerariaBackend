using FunerariaBackend.Domain.ValueObjects;

namespace FunerariaBackend.Domain.Entities;

public class DocumentoServicio
{
    public int Id { get; private set; }
    public int ServicioFunerarioId { get; private set; }
    public TipoDocumentoServicio TipoDoc { get; private set; }
    public string NombreArchivoOriginal { get; private set; } = string.Empty;
    public FilePath RutaAlmacenamiento { get; private set; }
    public DateTime FechaSubida { get; private set; }

    // Navigation property
    public ServicioFunerario? ServicioFunerario { get; private set; }

    private DocumentoServicio() { }

    public DocumentoServicio(
        int id,
        int servicioFunerarioId,
        TipoDocumentoServicio tipoDoc,
        string nombreArchivoOriginal,
        FilePath rutaAlmacenamiento)
    {
        if (id < 0) throw new ArgumentException("Id no puede ser negativo", nameof(id));
        if (servicioFunerarioId < 0) throw new ArgumentException("ServicioFunerarioId no puede ser negativo", nameof(servicioFunerarioId));
        if (string.IsNullOrWhiteSpace(nombreArchivoOriginal)) throw new ArgumentException("Nombre de archivo original es requerido", nameof(nombreArchivoOriginal));

        Id = id;
        ServicioFunerarioId = servicioFunerarioId;
        TipoDoc = tipoDoc;
        NombreArchivoOriginal = nombreArchivoOriginal.Trim();
        RutaAlmacenamiento = rutaAlmacenamiento;
        FechaSubida = DateTime.UtcNow;
    }

    public void SetServicioFunerario(ServicioFunerario servicio) => ServicioFunerario = servicio;
}