using FluentValidation;
using Safion.BL.DTOs.WhySafion;

namespace Safion.BL.Validators.WhySafion
{
    public class WhySafionCreateDtoValidator : AbstractValidator<WhySafionCreateDto>
    {
        public WhySafionCreateDtoValidator()
        {
            RuleFor(x => x.WhySafionTitle)
                .NotEmpty()
                .WithMessage("WhySafionTitle boş ola bilməz.");

            RuleFor(x => x.WhySafionDesc)
                .NotEmpty()
                .WithMessage("WhySafionDesc boş ola bilməz.");

            RuleFor(x => x.WhySafionIcon)
                .NotEmpty()
                .WithMessage("WhySafionIcon boş ola bilməz.");
        }
    }
}
