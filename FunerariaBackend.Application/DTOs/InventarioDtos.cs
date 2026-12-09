using FunerariaBackend.Domain.Entities;

namespace FunerariaBackend.Application.DTOs;

public record RegistrarEntradaCommand(
    int SucursalId,
    int ProductoId,
    int Cantidad,
    string? NotaRemision
);

public record RegistrarAjusteCommand(
    int SucursalId,
    int ProductoId,
    string TipoMovimiento, // "ENTRADA", "SALIDA", "AJUSTE_DIRECTO"
    int Cantidad,
    string Motivo
);

public record TrasladoCommand(
    int SucursalOrigenId,
    int SucursalDestinoId,
    int ProductoId,
    int Cantidad
);

public record InventarioStockDto(
    int ProductoId,
    string ProductoNombre,
    string ProductoCodigo,
    int Stock
);

public record EntradaInventarioResponseDto(string Mensaje, int StockActual);
public record AjusteInventarioResponseDto(string Mensaje, int StockActual);
public record TrasladoResponseDto(string Mensaje);

public record KardexMovimientoDto(
    int Id,
    DateTime Fecha,
    int ProductoId,
    string ProductoNombre,
    string SucursalNombre,
    string TipoMovimiento,
    string Referencia,
    int Cantidad,
    int StockAnterior,
    int StockNuevo,
    string Usuario
);

public record ProductoExistenciaDto(
    int Id,
    string Codigo,
    string Nombre,
    string Categoria,
    int StockGuerrero,
    int StockCuauhtemoc,
    int StockTotal,
    int StockMinimo,
    decimal CostoCompra,
    decimal PrecioVenta,
    bool Activo
);