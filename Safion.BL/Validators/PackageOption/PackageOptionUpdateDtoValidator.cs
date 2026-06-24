using FluentValidation;
using Safion.BL.DTOs.PackageOption;

namespace Safion.BL.Validators.PackageOption
{
    public class PackageOptionUpdateDtoValidator : AbstractValidator<PackageOptionUpdateDto>
    {
        public PackageOptionUpdateDtoValidator()
        {
            RuleFor(x => x.PackageOptionPackageId)
                .NotEmpty()
                .WithMessage("PackageOptionPackageId boş ola bilməz.");

            RuleFor(x => x.PackageOptionSectionId)
                .NotEmpty()
                .WithMessage("PackageOptionSectionId boş ola bilməz.");

            RuleFor(x => x.PackageOptionDataString)
                .NotEmpty()
                .WithMessage("PackageOptionDataString boş ola bilməz.");
        }
    }
}
