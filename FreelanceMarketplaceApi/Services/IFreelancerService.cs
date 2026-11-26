using FreelanceMarketplaceApi.DTOs;

namespace FreelanceMarketplaceApi.Services;

public interface IFreelancerService
{
    Task<IEnumerable<FreelancerResponseDto>> GetAllAsync();
    Task<FreelancerResponseDto> GetByIdAsync(string id);
    Task<FreelancerResponseDto> CreateAsync(CreateFreelancerDto dto);
    Task<FreelancerResponseDto> UpdateAsync(string id, UpdateFreelancerDto dto);
    Task DeleteAsync(string id);
    Task<IEnumerable<FreelancerResponseDto>> GetVerifiedAsync();
}
