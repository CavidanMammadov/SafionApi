using FluentValidation;
using Safion.BL.DTOs.Resource;

namespace Safion.BL.Validators.Resource
{
    public class ResourceCreateDtoValidator : AbstractValidator<ResourceCreateDto>
    {
        public ResourceCreateDtoValidator()
        {
            RuleFor(x => x.ResourceCategory)
                .NotEmpty()
                .WithMessage("ResourceCategory boş ola bilməz.");

            RuleFor(x => x.ResourceLegalActName)
                .NotEmpty()
                .WithMessage("ResourceLegalActName boş ola bilməz.");

            RuleFor(x => x.ResourceUrl)
                .NotEmpty()
                .WithMessage("ResourceUrl boş ola bilməz.");
        }
    }
}
