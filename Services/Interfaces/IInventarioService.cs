using FunerariaBackend.DTOs.Inventario;

namespace FunerariaBackend.Services.Interfaces;

public interface IInventarioService
{
    Task<List<InventarioStockDto>> ObtenerStockPorSucursalAsync(int sucursalId);
    Task<EntradaInventarioResponseDto> RegistrarEntradaAsync(RegistrarEntradaDto dto);
    Task<TrasladoResponseDto> TrasladoEntreSucursalesAsync(TrasladoDto dto);

    // Nuevos métodos para el frontend
    Task<List<KardexMovimientoDto>> ObtenerKardexAsync(
        int? productoId,
        int? sucursalId,
        string? tipoMovimiento,
        DateTime? fechaDesde,
        DateTime? fechaHasta);

    Task<RegistrarAjusteResponseDto> RegistrarAjusteAsync(RegistrarAjusteDto dto);
}