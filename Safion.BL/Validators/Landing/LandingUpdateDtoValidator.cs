using FluentValidation;
using Safion.BL.DTOs.Landing;

namespace Safion.BL.Validators.Landing
{
    public class LandingUpdateDtoValidator : AbstractValidator<LandingUpdateDto>
    {
        public LandingUpdateDtoValidator()
        {
            RuleFor(x => x.LandingTitle)
                .NotEmpty()
                .WithMessage("LandingTitle boş ola bilməz.");

            RuleFor(x => x.LandingHighlight)
                .NotEmpty()
                .WithMessage("LandingHighlight boş ola bilməz.");

            RuleFor(x => x.LandingDescription)
                .NotEmpty()
                .WithMessage("LandingDescription boş ola bilməz.");

            RuleFor(x => x.LandingImage)
                .NotEmpty()
                .WithMessage("LandingImage boş ola bilməz.");
        }
    }
}
