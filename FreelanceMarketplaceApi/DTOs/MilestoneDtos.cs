using System.ComponentModel.DataAnnotations;
using FreelanceMarketplaceApi.Models;

namespace FreelanceMarketplaceApi.DTOs;

// 1. Створення етапу контракту
public class CreateMilestoneDto
{
    [Required(ErrorMessage = "Ідентифікатор проєкту є обов'язковим")]
    public string ProjectId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Назва етапу є обов'язковою")]
    [StringLength(100, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [Range(50, 1000000, ErrorMessage = "Сума етапу має бути більшою за 50 грн")]
    public decimal Amount { get; set; }
}

// 2. Оновлення етапу
public class UpdateMilestoneDto
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [Range(50, 1000000)]
    public decimal Amount { get; set; }
}

// 3. Відповідь клієнту
public class MilestoneResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string ProjectId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public MilestoneStatus Status { get; set; }
    public string RepositoryUrl { get; set; } = string.Empty;
    public DateTime? FundedAt { get; set; }
}

// 4. DTO для здачі роботи на перевірку
public class SubmitWorkDto
{
    [Required(ErrorMessage = "Посилання на репозиторій або робочі файли є обов'язковим")]
    [Url(ErrorMessage = "Некоректний формат URL-посилання")]
    public string RepositoryUrl { get; set; } = string.Empty;
}

// 5. Квитанція про прийом та виплату (Бізнес-задача 3)
public class ApproveMilestoneResultDto
{
    public string MilestoneId { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public decimal PlatformFee { get; set; }       // 10%
    public decimal FreelancerPayout { get; set; }  // 90%
    public MilestoneStatus Status { get; set; }
    public string Message { get; set; } = string.Empty;
}
