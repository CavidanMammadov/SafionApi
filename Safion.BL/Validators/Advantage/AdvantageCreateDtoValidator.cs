using FluentValidation;
using Safion.BL.DTOs.Advantage;

namespace Safion.BL.Validators.Advantage
{
    public class AdvantageCreateDtoValidator : AbstractValidator<AdvantageCreateDto>
    {
        public AdvantageCreateDtoValidator()
        {
            RuleFor(x => x.AdvantageTitle)
                .NotEmpty()
                .WithMessage("AdvantageTitle boş ola bilməz.");

            RuleFor(x => x.AdvantageDescription)
                .NotEmpty()
                .WithMessage("AdvantageDescription boş ola bilməz.");
        }
    }
}
