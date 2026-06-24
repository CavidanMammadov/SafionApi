using FluentValidation;
using Safion.BL.DTOs.AboutCard;

namespace Safion.BL.Validators.AboutCard
{
    public class AboutCardCreateDtoValidator : AbstractValidator<AboutCardCreateDto>
    {
        public AboutCardCreateDtoValidator()
        {
            RuleFor(x => x.AboutCardDescription)
                .NotEmpty()
                .WithMessage("AboutCardDescription boş ola bilməz.");
        }
    }
}
