using FluentValidation;
using Safion.BL.DTOs.Advantage;

namespace Safion.BL.Validators.Advantage
{
    public class AdvantageUpdateDtoValidator : AbstractValidator<AdvantageUpdateDto>
    {
        public AdvantageUpdateDtoValidator()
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
