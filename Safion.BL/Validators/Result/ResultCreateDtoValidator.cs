using FluentValidation;
using Safion.BL.DTOs.Result;

namespace Safion.BL.Validators.Result
{
    public class ResultCreateDtoValidator : AbstractValidator<ResultCreateDto>
    {
        public ResultCreateDtoValidator()
        {
            RuleFor(x => x.ResultDescription)
                .NotEmpty()
                .WithMessage("ResultDescription boş ola bilməz.");
        }
    }
}
