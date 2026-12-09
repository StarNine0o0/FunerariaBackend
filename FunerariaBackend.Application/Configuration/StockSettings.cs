namespace FunerariaBackend.Application.Configuration;

public class StockSettings
{
    public const string SectionName = "Stock";

    public int UmbralStockBajo { get; set; } = 2;
    public int StockMinimoDefault { get; set; } = 2;
}