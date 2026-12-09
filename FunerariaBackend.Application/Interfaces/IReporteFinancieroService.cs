using FunerariaBackend.Application.DTOs;

namespace FunerariaBackend.Application.Interfaces;

public interface IReporteFinancieroService
{
    Task<ReporteFinancieroResponseDto> GenerarReporteAsync(
        ReporteFinancieroQuery query,
        CancellationToken ct = default);
}