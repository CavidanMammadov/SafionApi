using FluentValidation;
using Safion.BL.DTOs.Difficulty;

namespace Safion.BL.Validators.Difficulty
{
    public class DifficultyUpdateDtoValidator : AbstractValidator<DifficultyUpdateDto>
    {
        public DifficultyUpdateDtoValidator()
        {
            RuleFor(x => x.DifficultySector)
                .NotEmpty()
                .WithMessage("DifficultySector boş ola bilməz.");

            RuleFor(x => x.DifficultyTitle)
                .NotEmpty()
                .WithMessage("DifficultyTitle boş ola bilməz.");

            RuleFor(x => x.DifficultyDescription)
                .NotEmpty()
                .WithMessage("DifficultyDescription boş ola bilməz.");

            RuleFor(x => x.DifficultyIcon)
                .NotEmpty()
                .WithMessage("DifficultyIcon boş ola bilməz.");
        }
    }
}
