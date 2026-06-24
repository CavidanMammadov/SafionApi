using FluentValidation;
using Safion.BL.DTOs.ApplicationInterestedService;

namespace Safion.BL.Validators.ApplicationInterestedService
{
    public class ApplicationInterestedServiceCreateDtoValidator : AbstractValidator<ApplicationInterestedServiceCreateDto>
    {
        public ApplicationInterestedServiceCreateDtoValidator()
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
