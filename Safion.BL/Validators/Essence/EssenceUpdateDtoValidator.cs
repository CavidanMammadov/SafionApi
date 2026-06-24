using FluentValidation;
using Safion.BL.DTOs.Essence;

namespace Safion.BL.Validators.Essence
{
    public class EssenceUpdateDtoValidator : AbstractValidator<EssenceUpdateDto>
    {
        public EssenceUpdateDtoValidator()
        {
            RuleFor(x => x.EssenceSector)
                .NotEmpty()
                .WithMessage("EssenceSector boş ola bilməz.");

            RuleFor(x => x.EssenceTitle)
                .NotEmpty()
                .WithMessage("EssenceTitle boş ola bilməz.");

            RuleFor(x => x.EssenceDescription)
                .NotEmpty()
                .WithMessage("EssenceDescription boş ola bilməz.");

            RuleFor(x => x.EssenceIcon)
                .NotEmpty()
                .WithMessage("EssenceIcon boş ola bilməz.");
        }
    }
}
