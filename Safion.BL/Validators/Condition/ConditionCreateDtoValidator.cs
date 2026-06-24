using FluentValidation;
using Safion.BL.DTOs.Condition;

namespace Safion.BL.Validators.Condition
{
    public class ConditionCreateDtoValidator : AbstractValidator<ConditionCreateDto>
    {
        public ConditionCreateDtoValidator()
        {
            RuleFor(x => x.ConditionDuration)
                .NotEmpty()
                .WithMessage("ConditionDuration boş ola bilməz.");

            RuleFor(x => x.ConditionWorkingHours)
                .NotEmpty()
                .WithMessage("ConditionWorkingHours boş ola bilməz.");

            RuleFor(x => x.ConditionWorkingDays)
                .NotEmpty()
                .WithMessage("ConditionWorkingDays boş ola bilməz.");

            RuleFor(x => x.ConditionEmail)
                .NotEmpty()
                .WithMessage("Email boş ola bilməz.")
                .EmailAddress()
                .WithMessage("Email formatı düzgün deyil.");
        }
    }
}
