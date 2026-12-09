namespace FunerariaBackend.Domain.Entities;

public class Sucursal
{
    public int Id { get; private set; }
    public string Nombre { get; private set; } = string.Empty;
    public string Direccion { get; private set; } = string.Empty;

    private Sucursal() { }

    public Sucursal(int id, string nombre, string direccion)
    {
        if (id <= 0) throw new ArgumentException("Id debe ser mayor a 0", nameof(id));
        if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("Nombre es requerido", nameof(nombre));

        Id = id;
        Nombre = nombre.Trim();
        Direccion = direccion?.Trim() ?? string.Empty;
    }

    public void ActualizarNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("Nombre es requerido", nameof(nombre));
        Nombre = nombre.Trim();
    }

    public void ActualizarDireccion(string direccion)
    {
        Direccion = direccion?.Trim() ?? string.Empty;
    }
}