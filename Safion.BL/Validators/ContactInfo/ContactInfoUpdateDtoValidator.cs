using FluentValidation;
using Safion.BL.DTOs.ContactInfo;

namespace Safion.BL.Validators.ContactInfo
{
    public class ContactInfoUpdateDtoValidator : AbstractValidator<ContactInfoUpdateDto>
    {
        public ContactInfoUpdateDtoValidator()
        {
            RuleFor(x => x.ContactInfoEmail)
                .NotEmpty()
                .WithMessage("Email boş ola bilməz.")
                .EmailAddress()
                .WithMessage("Email formatı düzgün deyil.");

            RuleFor(x => x.ContactInfoPhone)
                .NotEmpty()
                .WithMessage("ContactInfoPhone boş ola bilməz.");

            RuleFor(x => x.ContactInfoAddress)
                .NotEmpty()
                .WithMessage("ContactInfoAddress boş ola bilməz.");
        }
    }
}
