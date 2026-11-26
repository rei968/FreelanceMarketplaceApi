using System.ComponentModel.DataAnnotations;

namespace FreelanceMarketplaceApi.DTOs;

// 1. Для створення фрілансера
public class CreateFreelancerDto
{
    [Required(ErrorMessage = "Ім'я є обов'язковим")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Ім'я має бути від 2 до 50 символів")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email обов'язковий")]
    [EmailAddress(ErrorMessage = "Некоректний формат email")]
    public string Email { get; set; } = string.Empty;

    [Range(50, 5000, ErrorMessage = "Погодинна ставка має бути від 50 до 5000 грн")]
    public decimal HourlyRate { get; set; }

    [Range(1.0, 5.0, ErrorMessage = "Рейтинг має бути від 1.0 до 5.0")]
    public double Rating { get; set; } = 5.0;

    public bool IsVerified { get; set; } = false;
}

// 2. Для оновлення фрілансера
public class UpdateFreelancerDto
{
    [Required(ErrorMessage = "Ім'я є обов'язковим")]
    [StringLength(50, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Range(50, 5000)]
    public decimal HourlyRate { get; set; }

    [Range(1.0, 5.0)]
    public double Rating { get; set; }

    public bool IsVerified { get; set; }
}

// 3. Відповідь клієнту
public class FreelancerResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public decimal HourlyRate { get; set; }
    public double Rating { get; set; }
    public bool IsVerified { get; set; }
}
