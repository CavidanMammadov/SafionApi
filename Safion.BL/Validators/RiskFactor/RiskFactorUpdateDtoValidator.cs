using FluentValidation;
using Safion.BL.DTOs.RiskFactor;

namespace Safion.BL.Validators.RiskFactor
{
    public class RiskFactorUpdateDtoValidator : AbstractValidator<RiskFactorUpdateDto>
    {
        public RiskFactorUpdateDtoValidator()
        {
            RuleFor(x => x.RiskFactorFactors)
                .NotEmpty()
                .WithMessage("RiskFactorFactors boş ola bilməz.");
        }
    }
}
