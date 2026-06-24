using FluentValidation;
using Safion.BL.DTOs.ProgramApplyment;

namespace Safion.BL.Validators.ProgramApplyment
{
    public class ProgramApplymentCreateDtoValidator : AbstractValidator<ProgramApplymentCreateDto>
    {
        public ProgramApplymentCreateDtoValidator()
        {
            RuleFor(x => x.ProgramApplymentApplyment)
                .NotEmpty()
                .WithMessage("ProgramApplymentApplyment boş ola bilməz.");
        }
    }
}
