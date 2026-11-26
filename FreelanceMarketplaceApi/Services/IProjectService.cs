using FreelanceMarketplaceApi.DTOs;

namespace FreelanceMarketplaceApi.Services;

public interface IProjectService
{
    Task<IEnumerable<ProjectResponseDto>> GetAllAsync();
    Task<ProjectResponseDto> GetByIdAsync(string id);
    Task<ProjectResponseDto> CreateAsync(CreateProjectDto dto);
    Task<ProjectResponseDto> UpdateAsync(string id, UpdateProjectDto dto);
    Task DeleteAsync(string id);
    Task<IEnumerable<ProjectResponseDto>> GetByFreelancerIdAsync(string freelancerId);

    // Бізнес-задача 1 Варіанта 26: Призначення верифікованого фрілансера з рейтингом >= 3.5
    Task<ProjectResponseDto> AssignFreelancerAsync(string projectId, string freelancerId);

    // Бізнес-задача 2 (ЛР5): LINQ-агрегація та аналітика доходів і проєктів фрілансера
    Task<FreelancerEarningsSummaryDto> GetFreelancerEarningsSummaryAsync(string freelancerId);
}
