using Arkitektur.Entity.Entities;
using FluentValidation;

namespace Arkitektur.Business.Validators;

public class ChooseValidator: AbstractValidator<Choose>
{
    public ChooseValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("Başlık boş bırakılamaz");
        RuleFor(x => x.Description).NotEmpty().WithMessage("Açıklama boş bırakılamaz");
        RuleFor(x => x.Icon).NotEmpty().WithMessage("İkon boş bırakılamaz");
    }
}
