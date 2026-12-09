namespace FunerariaBackend.Domain.ValueObjects;

public readonly record struct Folio
{
    public string Valor { get; }

    public Folio(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor)) throw new ArgumentException("Folio es requerido", nameof(valor));
        Valor = valor.Trim().ToUpperInvariant();
    }

    public static implicit operator string(Folio folio) => folio.Valor;
    public static implicit operator Folio(string valor) => new(valor);

    public override string ToString() => Valor;
}