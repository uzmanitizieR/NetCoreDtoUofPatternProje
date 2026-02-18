using Arkitektur.Entity.Entities;
using FluentValidation;

namespace Arkitektur.Business.Validators;

public class TestimonialValidator: AbstractValidator<Testimonial>
{
    public TestimonialValidator()
    {
        RuleFor(t => t.NameSurname)
            .NotEmpty().WithMessage("Ad Soyad boş olamaz.")
            .MaximumLength(100).WithMessage("Ad Soyad 100 karakteri geçemez.");

        RuleFor(t => t.Comment)
            .NotEmpty().WithMessage("Yorum boş olamaz.");

        RuleFor(t=> t.Title).NotEmpty().WithMessage("Unvan boş olamaz.")
            .MaximumLength(150).WithMessage("Unvan 150 karakteri geçemez.");

        RuleFor(t => t.ImageUrl)
            .NotEmpty().WithMessage("Resim URL'si boş olamaz.");


    }
}