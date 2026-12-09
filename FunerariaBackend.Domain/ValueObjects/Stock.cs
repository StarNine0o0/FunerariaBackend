namespace FunerariaBackend.Domain.ValueObjects;

public readonly record struct Stock
{
    public int Valor { get; }

    public Stock(int valor)
    {
        if (valor < 0) throw new ArgumentException("El stock no puede ser negativo", nameof(valor));
        Valor = valor;
    }

    public Stock Sumar(int cantidad)
    {
        if (cantidad < 0) throw new ArgumentException("Cantidad a sumar no puede ser negativa", nameof(cantidad));
        return new Stock(Valor + cantidad);
    }

    public Stock Restar(int cantidad)
    {
        if (cantidad < 0) throw new ArgumentException("Cantidad a restar no puede ser negativa", nameof(cantidad));
        if (Valor < cantidad) throw new InvalidOperationException($"Stock insuficiente. Disponible: {Valor}, solicitado: {cantidad}");
        return new Stock(Valor - cantidad);
    }

    public static implicit operator int(Stock stock) => stock.Valor;
    public static implicit operator Stock(int valor) => new(valor);

    public override string ToString() => Valor.ToString();

    public static Stock Cero => new(0);
}