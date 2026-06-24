using FluentValidation;
using Safion.BL.DTOs.ProgramApplyment;

namespace Safion.BL.Validators.ProgramApplyment
{
    public class ProgramApplymentUpdateDtoValidator : AbstractValidator<ProgramApplymentUpdateDto>
    {
        public ProgramApplymentUpdateDtoValidator()
        {
            RuleFor(x => x.ProgramApplymentApplyment)
                .NotEmpty()
                .WithMessage("ProgramApplymentApplyment boş ola bilməz.");
        }
    }
}
