using FunerariaBackend.Application.DTOs;

namespace FunerariaBackend.Application.Interfaces;

public interface IKpiService
{
    Task<KpiSummaryDto> GetInventoryKpisAsync(CancellationToken cancellationToken = default);
}