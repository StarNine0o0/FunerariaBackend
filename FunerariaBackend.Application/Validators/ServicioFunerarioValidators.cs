using FluentValidation;
using FunerariaBackend.Application.DTOs;
using FunerariaBackend.Application.Interfaces;

namespace FunerariaBackend.Application.Validators;

public class CrearServicioFunerarioCommandValidator : AbstractValidator<CrearServicioFunerarioCommand>
{
    public CrearServicioFunerarioCommandValidator()
    {
        RuleFor(x => x.Folio)
            .NotEmpty().WithMessage("El folio es requerido")
            .MaximumLength(50).WithMessage("El folio no puede exceder 50 caracteres");

        RuleFor(x => x.SucursalId)
            .GreaterThan(0).WithMessage("La sucursal es requerida");

        RuleFor(x => x.NombreFinado)
            .NotEmpty().WithMessage("El nombre del finado es requerido")
            .MaximumLength(100).WithMessage("El nombre del finado no puede exceder 100 caracteres");

        RuleFor(x => x.FamiliarResponsable)
            .NotEmpty().WithMessage("El familiar responsable es requerido")
            .MaximumLength(100).WithMessage("El familiar responsable no puede exceder 100 caracteres");

        RuleFor(x => x.Productos)
            .NotEmpty().WithMessage("Debe agregar al menos un producto al servicio");

        RuleForEach(x => x.Productos).ChildRules(item =>
        {
            item.RuleFor(x => x.ProductoId)
                .GreaterThan(0).WithMessage("El producto es requerido");

            item.RuleFor(x => x.Cantidad)
                .GreaterThan(0).WithMessage("La cantidad debe ser mayor a 0");

            item.RuleFor(x => x.PrecioCobradoOverride)
                .GreaterThanOrEqualTo(0).When(x => x.PrecioCobradoOverride.HasValue)
                .WithMessage("El precio cobrado no puede ser negativo");
        });
    }
}

public class RegistrarEntradaCommandValidator : AbstractValidator<RegistrarEntradaCommand>
{
    public RegistrarEntradaCommandValidator()
    {
        RuleFor(x => x.SucursalId).GreaterThan(0);
        RuleFor(x => x.ProductoId).GreaterThan(0);
        RuleFor(x => x.Cantidad).GreaterThan(0);
    }
}

public class RegistrarAjusteCommandValidator : AbstractValidator<RegistrarAjusteCommand>
{
    public RegistrarAjusteCommandValidator()
    {
        RuleFor(x => x.SucursalId).GreaterThan(0);
        RuleFor(x => x.ProductoId).GreaterThan(0);
        RuleFor(x => x.TipoMovimiento).NotEmpty().Must(x => new[] { "ENTRADA", "SALIDA", "AJUSTE_DIRECTO" }.Contains(x.ToUpperInvariant()))
            .WithMessage("Tipo de movimiento debe ser ENTRADA, SALIDA o AJUSTE_DIRECTO");
        RuleFor(x => x.Cantidad).GreaterThan(0);
        RuleFor(x => x.Motivo).NotEmpty();
    }
}

public class TrasladoCommandValidator : AbstractValidator<TrasladoCommand>
{
    public TrasladoCommandValidator()
    {
        RuleFor(x => x.SucursalOrigenId).GreaterThan(0);
        RuleFor(x => x.SucursalDestinoId).GreaterThan(0).NotEqual(x => x.SucursalOrigenId).WithMessage("La sucursal de origen y destino deben ser diferentes");
        RuleFor(x => x.ProductoId).GreaterThan(0);
        RuleFor(x => x.Cantidad).GreaterThan(0);
    }
}

public class CrearProductoCommandValidator : AbstractValidator<CrearProductoCommand>
{
    public CrearProductoCommandValidator()
    {
        RuleFor(x => x.Codigo).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Nombre).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Medidas).MaximumLength(100);
        RuleFor(x => x.CostoCompra).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PrecioVenta).GreaterThanOrEqualTo(0);
    }
}

public class RegistrarUsuarioCommandValidator : AbstractValidator<RegistrarUsuarioCommand>
{
    public RegistrarUsuarioCommandValidator()
    {
        RuleFor(x => x.Nombre).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(150);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
        RuleFor(x => x.Rol).MaximumLength(50);
    }
}

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}

public class CrearCargoExtraValidator : AbstractValidator<CrearCargoExtraDto>
{
    public CrearCargoExtraValidator()
    {
        RuleFor(x => x.Concepto)
            .NotEmpty().WithMessage("El concepto del cargo adicional es obligatorio.")
            .MaximumLength(150).WithMessage("El concepto no puede exceder los 150 caracteres.");

        RuleFor(x => x.Monto)
            .GreaterThan(0).WithMessage("El monto del cargo adicional debe ser mayor a cero.");
    }
}