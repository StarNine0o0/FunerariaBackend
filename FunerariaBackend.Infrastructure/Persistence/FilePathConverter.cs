using FunerariaBackend.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FunerariaBackend.Infrastructure.Persistence;

public sealed class FilePathConverter : ValueConverter<FilePath, string>
{
    public FilePathConverter()
        : base(
            filePath => filePath.Valor,       
            value => new FilePath(value))     // Si usa método fábrica (ej. FilePath.Create(value)), ajústalo aquí
    {
    }
}