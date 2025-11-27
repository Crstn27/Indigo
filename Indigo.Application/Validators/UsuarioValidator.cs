using FluentValidation;
using Indigo.Application.DTOs;

namespace Indigo.Application.Validators;

public class UsuarioValidator : AbstractValidator<UsuarioDto>
{
    public UsuarioValidator()
    {
        RuleFor(x => x.Identificacion).NotEmpty().MaximumLength(10);
        RuleFor(x => x.Nombre).NotEmpty();
        RuleFor(x => x.TipoUsuarioId).InclusiveBetween((byte)1, (byte)3);
    }
}
