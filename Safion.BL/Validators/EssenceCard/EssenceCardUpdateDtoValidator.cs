using FluentValidation;
using Safion.BL.DTOs.EssenceCard;

namespace Safion.BL.Validators.EssenceCard
{
    public class EssenceCardUpdateDtoValidator : AbstractValidator<EssenceCardUpdateDto>
    {
        public EssenceCardUpdateDtoValidator()
        {
            RuleFor(x => x.EssenceCardSector)
                .NotEmpty()
                .WithMessage("EssenceCardSector boş ola bilməz.");

            RuleFor(x => x.EssenceCardTitle)
                .NotEmpty()
                .WithMessage("EssenceCardTitle boş ola bilməz.");

            RuleFor(x => x.EssenceCardDescription)
                .NotEmpty()
                .WithMessage("EssenceCardDescription boş ola bilməz.");

            RuleFor(x => x.EssenceCardIcon)
                .NotEmpty()
                .WithMessage("EssenceCardIcon boş ola bilməz.");
        }
    }
}
