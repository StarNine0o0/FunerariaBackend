using FunerariaBackend.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FunerariaBackend.Infrastructure.Persistence;

public sealed class FolioConverter : ValueConverter<Folio, string>
{
    public FolioConverter()
        : base(
            folio => folio.Valor,
            value => new Folio(value))
    {
    }
}