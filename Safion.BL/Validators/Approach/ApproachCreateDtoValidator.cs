using FluentValidation;
using Safion.BL.DTOs.Approach;

namespace Safion.BL.Validators.Approach
{
    public class ApproachCreateDtoValidator : AbstractValidator<ApproachCreateDto>
    {
        public ApproachCreateDtoValidator()
        {
            RuleFor(x => x.ApproachTitle)
                .NotEmpty()
                .WithMessage("ApproachTitle boş ola bilməz.");

            RuleFor(x => x.ApproachDescription)
                .NotEmpty()
                .WithMessage("ApproachDescription boş ola bilməz.");

            RuleFor(x => x.ApproachIcon)
                .NotEmpty()
                .WithMessage("ApproachIcon boş ola bilməz.");
        }
    }
}
