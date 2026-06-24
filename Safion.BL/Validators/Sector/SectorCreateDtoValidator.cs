using FluentValidation;
using Safion.BL.DTOs.Sector;

namespace Safion.BL.Validators.Sector
{
    public class SectorCreateDtoValidator : AbstractValidator<SectorCreateDto>
    {
        public SectorCreateDtoValidator()
        {
            RuleFor(x => x.SectorType)
                .NotEmpty()
                .WithMessage("SectorType boş ola bilməz.");

            RuleFor(x => x.SectorDescription)
                .NotEmpty()
                .WithMessage("SectorDescription boş ola bilməz.");
        }
    }
}
