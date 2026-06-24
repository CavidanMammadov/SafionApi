using FluentValidation;
using Safion.BL.DTOs.Result;

namespace Safion.BL.Validators.Result
{
    public class ResultUpdateDtoValidator : AbstractValidator<ResultUpdateDto>
    {
        public ResultUpdateDtoValidator()
        {
            RuleFor(x => x.ResultDescription)
                .NotEmpty()
                .WithMessage("ResultDescription boş ola bilməz.");
        }
    }
}
