using FluentValidation;
using FreelanceMarketplaceApi.Models;

namespace FreelanceMarketplaceApi.Validators;

public class MilestoneContractValidator : AbstractValidator<MilestoneContract>
{
    public MilestoneContractValidator()
    {
        RuleFor(m => m.Title)
            .NotEmpty().WithMessage("Назва етапу є обов'язковою");

        RuleFor(m => m.Amount)
            .GreaterThan(0).WithMessage("Сума етапу має бути більшою за 0");

        RuleFor(m => m.RepositoryUrl)
            .Matches(@"^https?:\/\/(www\.)?(github\.com|gitlab\.com)\/[a-zA-Z0-9_\-]+\/[a-zA-Z0-9_\-]+(\/.*)?$")
            .When(m => !string.IsNullOrWhiteSpace(m.RepositoryUrl))
            .WithMessage("Посилання на репозиторій має бути на публічний репозиторій GitHub або GitLab");
    }
}
