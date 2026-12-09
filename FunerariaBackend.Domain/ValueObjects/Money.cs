namespace FunerariaBackend.Domain.ValueObjects;

public readonly record struct Money
{
    public decimal Valor { get; }

    public Money(decimal valor)
    {
        Valor = Math.Round(valor, 2);
    }

    public Money Sumar(Money otro) => new(Valor + otro.Valor);
    public Money Restar(Money otro) => new(Valor - otro.Valor);
    public Money Multiplicar(int cantidad)
    {
        if (cantidad < 0) throw new ArgumentException("Cantidad no puede ser negativa", nameof(cantidad));
        return new Money(Valor * cantidad);
    }

    public static implicit operator decimal(Money money) => money.Valor;
    public static implicit operator Money(decimal valor) => new(valor);

    public static Money Cero => new(0);

    public override string ToString() => Valor.ToString("C2");
}