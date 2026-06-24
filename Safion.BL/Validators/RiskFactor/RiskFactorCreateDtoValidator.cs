using FluentValidation;
using Safion.BL.DTOs.RiskFactor;

namespace Safion.BL.Validators.RiskFactor
{
    public class RiskFactorCreateDtoValidator : AbstractValidator<RiskFactorCreateDto>
    {
        public RiskFactorCreateDtoValidator()
        {
            RuleFor(x => x.RiskFactorFactors)
                .NotEmpty()
                .WithMessage("RiskFactorFactors boş ola bilməz.");
        }
    }
}
