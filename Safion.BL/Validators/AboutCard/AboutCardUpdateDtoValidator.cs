using FluentValidation;
using Safion.BL.DTOs.AboutCard;

namespace Safion.BL.Validators.AboutCard
{
    public class AboutCardUpdateDtoValidator : AbstractValidator<AboutCardUpdateDto>
    {
        public AboutCardUpdateDtoValidator()
        {
            RuleFor(x => x.AboutCardDescription)
                .NotEmpty()
                .WithMessage("AboutCardDescription boş ola bilməz.");
        }
    }
}
