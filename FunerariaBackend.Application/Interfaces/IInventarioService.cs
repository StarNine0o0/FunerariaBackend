using FunerariaBackend.Application.DTOs;
using FunerariaBackend.Domain.Entities;

namespace FunerariaBackend.Application.Interfaces;

public interface IInventarioService
{
    Task<IReadOnlyList<InventarioStockDto>> ObtenerStockPorSucursalAsync(int sucursalId, CancellationToken ct = default);
    Task<EntradaInventarioResponseDto> RegistrarEntradaAsync(RegistrarEntradaCommand command, CancellationToken ct = default);
    Task<TrasladoResponseDto> TrasladoEntreSucursalesAsync(TrasladoCommand command, CancellationToken ct = default);
    Task<IReadOnlyList<KardexMovimientoDto>> ObtenerKardexAsync(
        int? productoId = null,
        int? sucursalId = null,
        string? tipoMovimiento = null,
        DateTime? fechaDesde = null,
        DateTime? fechaHasta = null,
        CancellationToken ct = default);
    Task<AjusteInventarioResponseDto> RegistrarAjusteAsync(RegistrarAjusteCommand command, CancellationToken ct = default);
    Task<IReadOnlyList<ProductoExistenciaDto>> ObtenerExistenciasAsync(CancellationToken ct = default);

    // Nuevo método para procesar productos de un servicio funerario
    Task ProcesarProductosServicioAsync(
        int sucursalId,
        TipoDisposicion tipoDisposicion,
        string folioReferencia,
        List<(int ProductoId, int Cantidad, bool EsUrna)> productos,
        CancellationToken ct = default);
}