using FluentValidation;
using NZWalks.Models.DTO;

namespace NZWalks.FluentValidation
{
    public class AddRegionDtoValidator : AbstractValidator<AddRegionDto>
    {
        public AddRegionDtoValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("Code is required")
                .Length(3).WithMessage("Code must have length of 3");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required")
                .MinimumLength(3).WithMessage("Name must have length of at least 3 to match code");

            RuleFor(x => x.RegionImageUrl)
                .Must(url => string.IsNullOrEmpty(url) || Uri.IsWellFormedUriString(url, UriKind.Absolute))
                .WithMessage("RegionImageUrl must be a valid URL");
        }
    }
}
