using FluentValidation;
using Safion.BL.DTOs.ApplicationInterestedService;

namespace Safion.BL.Validators.ApplicationInterestedService
{
    public class ApplicationInterestedServiceUpdateDtoValidator : AbstractValidator<ApplicationInterestedServiceUpdateDto>
    {
        public ApplicationInterestedServiceUpdateDtoValidator()
        {
            RuleFor(x => x.ApplicationInterestedServiceApplicationId)
                .NotEmpty()
                .WithMessage("ApplicationInterestedServiceApplicationId boş ola bilməz.");

            RuleFor(x => x.ApplicationInterestedServiceServiceName)
                .NotEmpty()
                .WithMessage("ApplicationInterestedServiceServiceName boş ola bilməz.");
        }
    }
}
