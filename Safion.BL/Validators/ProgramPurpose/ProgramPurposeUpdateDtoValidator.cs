using FluentValidation;
using Safion.BL.DTOs.ProgramPurpose;

namespace Safion.BL.Validators.ProgramPurpose
{
    public class ProgramPurposeUpdateDtoValidator : AbstractValidator<ProgramPurposeUpdateDto>
    {
        public ProgramPurposeUpdateDtoValidator()
        {
            RuleFor(x => x.ProgramPurposePurpose)
                .NotEmpty()
                .WithMessage("ProgramPurposePurpose boş ola bilməz.");
        }
    }
}
