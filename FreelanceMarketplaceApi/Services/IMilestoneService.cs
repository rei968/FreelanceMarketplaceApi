using FreelanceMarketplaceApi.DTOs;

namespace FreelanceMarketplaceApi.Services;

public interface IMilestoneService
{
    Task<IEnumerable<MilestoneResponseDto>> GetAllAsync();
    Task<MilestoneResponseDto> GetByIdAsync(string id);
    Task<IEnumerable<MilestoneResponseDto>> GetByProjectIdAsync(string projectId);
    Task<MilestoneResponseDto> CreateAsync(CreateMilestoneDto dto);
    Task<MilestoneResponseDto> UpdateAsync(string id, UpdateMilestoneDto dto);
    Task DeleteAsync(string id);

    // Бізнес-задача 2: Фінансування етапу та резервування коштів (Escrow)
    Task<MilestoneResponseDto> FundMilestoneAsync(string milestoneId);

    // Здача роботи на перевірку
    Task<MilestoneResponseDto> SubmitWorkAsync(string milestoneId, string repositoryUrl);

    // Бізнес-задача 3: Прийом результатів роботи та виплата винагороди (з утриманням 10% комісії)
    Task<ApproveMilestoneResultDto> ApproveAndReleaseAsync(string milestoneId);
}
