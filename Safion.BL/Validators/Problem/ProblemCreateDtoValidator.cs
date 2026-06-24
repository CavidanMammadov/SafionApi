using FluentValidation;
using Safion.BL.DTOs.Problem;

namespace Safion.BL.Validators.Problem
{
    public class ProblemCreateDtoValidator : AbstractValidator<ProblemCreateDto>
    {
        public ProblemCreateDtoValidator()
        {
            RuleFor(x => x.ProblemTitle)
                .NotEmpty()
                .WithMessage("ProblemTitle boş ola bilməz.");

            RuleFor(x => x.ProblemDescription)
                .NotEmpty()
                .WithMessage("ProblemDescription boş ola bilməz.");

            RuleFor(x => x.ProblemIcon)
                .NotEmpty()
                .WithMessage("ProblemIcon boş ola bilməz.");
        }
    }
}
