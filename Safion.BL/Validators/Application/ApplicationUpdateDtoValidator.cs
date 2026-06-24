using FluentValidation;
using Safion.BL.DTOs.Application;

namespace Safion.BL.Validators.Application
{
    public class ApplicationUpdateDtoValidator : AbstractValidator<ApplicationUpdateDto>
    {
        public ApplicationUpdateDtoValidator()
        {
            RuleFor(x => x.ApplicationFullName)
                .NotEmpty()
                .WithMessage("ApplicationFullName boş ola bilməz.");

            RuleFor(x => x.ApplicationPosition)
                .NotEmpty()
                .WithMessage("ApplicationPosition boş ola bilməz.");

            RuleFor(x => x.ApplicationCompanyName)
                .NotEmpty()
                .WithMessage("ApplicationCompanyName boş ola bilməz.");

            RuleFor(x => x.ApplicationEmail)
                .NotEmpty()
                .WithMessage("Email boş ola bilməz.")
                .EmailAddress()
                .WithMessage("Email formatı düzgün deyil.");

            RuleFor(x => x.ApplicationPhone)
                .NotEmpty()
                .WithMessage("ApplicationPhone boş ola bilməz.");

            RuleFor(x => x.ApplicationSector)
                .NotEmpty()
                .WithMessage("ApplicationSector boş ola bilməz.");

            RuleFor(x => x.ApplicationEmployeeCount)
                .NotEmpty()
                .WithMessage("ApplicationEmployeeCount boş ola bilməz.");

            RuleFor(x => x.ApplicationDescription)
                .NotEmpty()
                .WithMessage("ApplicationDescription boş ola bilməz.");

            RuleFor(x => x.ApplicationFilePath)
                .NotEmpty()
                .WithMessage("ApplicationFilePath boş ola bilməz.");

            RuleFor(x => x.ApplicationStartDate)
                .NotEmpty()
                .WithMessage("ApplicationStartDate boş ola bilməz.");
        }
    }
}
