using Arkitektur.Entity.Entities;
using FluentValidation;

namespace Arkitektur.Business.Validators;

public class TeamValidator: AbstractValidator<Team>
{
    public TeamValidator()
    {
        RuleFor(t => t.NameSurname).NotEmpty().WithMessage("Ad Soyad boş olamaz.");
        RuleFor(t => t.Title).NotEmpty().WithMessage("Unvan boş olamaz.");
        RuleFor(t => t.ImageUrl).NotEmpty().WithMessage("Resim boş olamaz.");
    }
}