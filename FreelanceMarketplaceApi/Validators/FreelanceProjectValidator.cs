using FluentValidation;
using FreelanceMarketplaceApi.Models;

namespace FreelanceMarketplaceApi.Validators;

public class FreelanceProjectValidator : AbstractValidator<FreelanceProject>
{
    public FreelanceProjectValidator()
    {
        RuleFor(p => p.Title)
            .NotEmpty().WithMessage("Назва проєкту є обов'язковою")
            .MinimumLength(5).WithMessage("Назва має містити щонайменше 5 символів");

        RuleFor(p => p.Budget)
            .GreaterThanOrEqualTo(500)
            .WithMessage("Бюджет проєкту повинен бути не менше 500 грн!");

        RuleFor(p => p.Deadline)
            .GreaterThan(DateTime.UtcNow)
            .WithMessage("Дедлайн повинен бути у майбутньому");
    }
}
