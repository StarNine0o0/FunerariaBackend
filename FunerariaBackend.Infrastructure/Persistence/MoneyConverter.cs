using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using FunerariaBackend.Domain.ValueObjects; // Ajusta al namespace real donde esté Money.cs

namespace FunerariaBackend.Infrastructure.Persistence;

public class MoneyConverter : ValueConverter<Money, decimal>
{
    public MoneyConverter()
        : base(
            money => money.Valor,
            value => new Money(value))
    {
    }
}