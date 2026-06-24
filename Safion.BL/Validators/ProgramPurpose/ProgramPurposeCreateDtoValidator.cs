using FluentValidation;
using Safion.BL.DTOs.ProgramPurpose;

namespace Safion.BL.Validators.ProgramPurpose
{
    public class ProgramPurposeCreateDtoValidator : AbstractValidator<ProgramPurposeCreateDto>
    {
        public ProgramPurposeCreateDtoValidator()
        {
            RuleFor(x => x.ProgramPurposePurpose)
                .NotEmpty()
                .WithMessage("ProgramPurposePurpose boş ola bilməz.");
        }
    }
}
