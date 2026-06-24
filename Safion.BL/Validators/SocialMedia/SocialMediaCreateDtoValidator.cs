using FluentValidation;
using Safion.BL.DTOs.SocialMedia;

namespace Safion.BL.Validators.SocialMedia
{
    public class SocialMediaCreateDtoValidator : AbstractValidator<SocialMediaCreateDto>
    {
        public SocialMediaCreateDtoValidator()
        {
            RuleFor(x => x.SocialMediaContactInfoId)
                .NotEmpty()
                .WithMessage("SocialMediaContactInfoId boş ola bilməz.");

            RuleFor(x => x.SocialMediaPlatform)
                .NotEmpty()
                .WithMessage("SocialMediaPlatform boş ola bilməz.");

            RuleFor(x => x.SocialMediaUrl)
                .NotEmpty()
                .WithMessage("SocialMediaUrl boş ola bilməz.");
        }
    }
}
