using FunerariaBackend.DTOs;

namespace FunerariaBackend.Services.Inventario;

public interface IKpiService
{
    Task<KpiSummaryDto> GetInventoryKpisAsync(CancellationToken cancellationToken = default);
}