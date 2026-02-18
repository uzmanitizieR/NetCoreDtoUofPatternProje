using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Arkitektur.Entity.Entities;
using FluentValidation;

namespace Arkitektur.Business.Validators;

public class AboutValidator: AbstractValidator<About>
{
    public AboutValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("Başlık boş bırakılamaz");
        RuleFor(x => x.Description).NotEmpty().WithMessage("Açıklama boş bırakılamaz");
        RuleFor(x => x.StartYear).NotEmpty().WithMessage("Sektöre Giriş Yılı boş bırakılamaz");
        RuleFor(x => x.ImageUrl).NotEmpty().WithMessage("Görsel boş bırakılamaz");
    }
}