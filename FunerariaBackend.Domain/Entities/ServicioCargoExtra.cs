namespace FunerariaBackend.Domain.Entities;

public class ServicioCargoExtra
{
    public int Id { get; set; }
    public int ServicioFunerarioId { get; set; }
    public ServicioFunerario? ServicioFunerario { get; set; }
    public string Concepto { get; set; } = string.Empty;
    public decimal Monto { get; set; }
    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
}