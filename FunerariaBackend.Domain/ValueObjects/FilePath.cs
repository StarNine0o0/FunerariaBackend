namespace FunerariaBackend.Domain.ValueObjects;

public readonly record struct FilePath
{
    public string Valor { get; }

    public FilePath(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor)) throw new ArgumentException("Ruta de archivo es requerida", nameof(valor));
        Valor = valor.Trim();
    }

    public string Extension => Path.GetExtension(Valor).ToLowerInvariant();
    public string NombreArchivo => Path.GetFileName(Valor);

    public static implicit operator string(FilePath filePath) => filePath.Valor;
    public static implicit operator FilePath(string valor) => new(valor);

    public override string ToString() => Valor;
}