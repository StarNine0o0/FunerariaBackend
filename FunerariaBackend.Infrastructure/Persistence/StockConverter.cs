using FunerariaBackend.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FunerariaBackend.Infrastructure.Persistence;

public sealed class StockConverter : ValueConverter<Stock, int>
{
    public StockConverter()
        : base(
            stock => stock.Valor,
            value => new Stock(value))
    {
    }
}