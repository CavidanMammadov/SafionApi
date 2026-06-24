using FluentValidation;
using Safion.BL.DTOs.Solution;

namespace Safion.BL.Validators.Solution
{
    public class SolutionUpdateDtoValidator : AbstractValidator<SolutionUpdateDto>
    {
        public SolutionUpdateDtoValidator()
        {
            RuleFor(x => x.SolutionSector)
                .NotEmpty()
                .WithMessage("SolutionSector boş ola bilməz.");

            RuleFor(x => x.SolutionTitle)
                .NotEmpty()
                .WithMessage("SolutionTitle boş ola bilməz.");

            RuleFor(x => x.SolutionDescription)
                .NotEmpty()
                .WithMessage("SolutionDescription boş ola bilməz.");

            RuleFor(x => x.SolutionIcon)
                .NotEmpty()
                .WithMessage("SolutionIcon boş ola bilməz.");
        }
    }
}
