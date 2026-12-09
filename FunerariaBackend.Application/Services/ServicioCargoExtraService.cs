using FunerariaBackend.Application.DTOs;
using FunerariaBackend.Application.Interfaces;
using FunerariaBackend.Domain.Interfaces;

namespace FunerariaBackend.Application.Services;

public class ServicioCargoExtraService : IServicioCargoExtraService
{
    private readonly IServicioCargoExtraRepository _repository;

    public ServicioCargoExtraService(IServicioCargoExtraRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<CargoExtraResponseDto>> ListarPorServicioAsync(
        int servicioFunerarioId,
        CancellationToken ct = default)
    {
        var extras = await _repository.ObtenerPorServicioIdAsync(servicioFunerarioId, ct);

        return extras
            .Select(e => new CargoExtraResponseDto(
                e.Id,
                e.ServicioFunerarioId,
                e.Concepto,
                e.Monto,
                e.FechaRegistro))
            .ToList();
    }

    public async Task<CargoExtraResponseDto> AgregarAsync(
        int servicioFunerarioId,
        CrearCargoExtraDto dto,
        CancellationToken ct = default)
    {
        var servicio = await _repository.ObtenerServicioConExtrasAsync(servicioFunerarioId, ct)
            ?? throw new KeyNotFoundException($"No se encontró el servicio funerario con ID {servicioFunerarioId}.");

        var cargo = servicio.AgregarCargoExtra(dto.Concepto, dto.Monto);

        await _repository.GuardarCambiosAsync(ct);

        return new CargoExtraResponseDto(
            cargo.Id,
            cargo.ServicioFunerarioId,
            cargo.Concepto,
            cargo.Monto,
            cargo.FechaRegistro
        );
    }

    public async Task EliminarAsync(
        int servicioFunerarioId,
        int extraId,
        CancellationToken ct = default)
    {
        var servicio = await _repository.ObtenerServicioConExtrasAsync(servicioFunerarioId, ct)
            ?? throw new KeyNotFoundException($"No se encontró el servicio funerario con ID {servicioFunerarioId}.");

        var cargo = servicio.CargosExtras.FirstOrDefault(c => c.Id == extraId)
            ?? throw new KeyNotFoundException($"No se encontró el cargo adicional con ID {extraId}.");

        servicio.EliminarCargoExtra(cargo);

        await _repository.GuardarCambiosAsync(ct);
    }
}