using System.ComponentModel.DataAnnotations;
using FreelanceMarketplaceApi.Models;

namespace FreelanceMarketplaceApi.DTOs;

public class CreateProjectDto
{
    [Required(ErrorMessage = "Назва проєкту є обов'язковою")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Назва має містити від 3 до 100 символів")]
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [Range(500, 1000000, ErrorMessage = "Бюджет проєкту має бути не менше 500 грн")]
    public decimal Budget { get; set; }

    public DateTime Deadline { get; set; }
}

public class UpdateProjectDto
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [Range(500, 1000000)]
    public decimal Budget { get; set; }

    public DateTime Deadline { get; set; }
}

public class ProjectResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Budget { get; set; }
    public DateTime Deadline { get; set; }
    public ProjectStatus Status { get; set; }
    public string? FreelancerId { get; set; }
}

/// <summary>
/// DTO для бізнес-статистики заробітку та проєктів фрілансера (ЛР5, Завдання 2).
/// </summary>
public class FreelancerEarningsSummaryDto
{
    public string FreelancerId { get; set; } = string.Empty;
    public int TotalProjects { get; set; }
    public int CompletedProjects { get; set; }
    public int ActiveProjects { get; set; }
    public decimal TotalEarned { get; set; }
    public decimal AverageProjectBudget { get; set; }
    public decimal MinBudget { get; set; }
    public decimal MaxBudget { get; set; }
}
