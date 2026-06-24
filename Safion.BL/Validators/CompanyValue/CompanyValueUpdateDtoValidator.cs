using FluentValidation;
using Safion.BL.DTOs.CompanyValue;

namespace Safion.BL.Validators.CompanyValue
{
    public class CompanyValueUpdateDtoValidator : AbstractValidator<CompanyValueUpdateDto>
    {
        public CompanyValueUpdateDtoValidator()
        {
            RuleFor(x => x.CompanyValueTitle)
                .NotEmpty()
                .WithMessage("CompanyValueTitle boş ola bilməz.");

            RuleFor(x => x.CompanyValueDescription)
                .NotEmpty()
                .WithMessage("CompanyValueDescription boş ola bilməz.");

            RuleFor(x => x.CompanyValueIcon)
                .NotEmpty()
                .WithMessage("CompanyValueIcon boş ola bilməz.");
        }
    }
}
