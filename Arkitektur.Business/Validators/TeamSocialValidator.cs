using Arkitektur.Entity.Entities;
using FluentValidation;

namespace Arkitektur.Business.Validators;

public class TeamSocialValidator: AbstractValidator<TeamSocial>
{
    public TeamSocialValidator()
    {
        RuleFor(ts => ts.Title)
            .NotEmpty().WithMessage("Başlık boş olamaz.")
            .MaximumLength(100).WithMessage("Başlık 100 karakteri geçemez.");
        RuleFor(ts => ts.Icon).
            NotEmpty().WithMessage("İkon boş olamaz.")
            .MaximumLength(100).WithMessage("İkon 100 karakteri geçemez.");

        RuleFor(ts => ts.Url)
            .NotEmpty().WithMessage("URL boş olamaz.");

    }
}