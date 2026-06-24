using FluentValidation;
using Safion.BL.DTOs.MissionVision;

namespace Safion.BL.Validators.MissionVision
{
    public class MissionVisionCreateDtoValidator : AbstractValidator<MissionVisionCreateDto>
    {
        public MissionVisionCreateDtoValidator()
        {
            RuleFor(x => x.MissionVisionTitle)
                .NotEmpty()
                .WithMessage("MissionVisionTitle boş ola bilməz.");

            RuleFor(x => x.MissionVisionDescription)
                .NotEmpty()
                .WithMessage("MissionVisionDescription boş ola bilməz.");

            RuleFor(x => x.MissionVisionIcon)
                .NotEmpty()
                .WithMessage("MissionVisionIcon boş ola bilməz.");
        }
    }
}
