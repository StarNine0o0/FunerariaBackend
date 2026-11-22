namespace FunerariaBackend.DTOs.Inventario;

public record InventarioStockDto(
    int ProductoId,
    string ProductoNombre,
    string ProductoCodigo,
    int Stock
);

public record EntradaInventarioResponseDto(
    string Mensaje,
    int StockActual
);

public record TrasladoResponseDto(
    string Mensaje
);