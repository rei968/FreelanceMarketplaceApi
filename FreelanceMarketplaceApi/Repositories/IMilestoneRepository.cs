using FreelanceMarketplaceApi.Models;

namespace FreelanceMarketplaceApi.Repositories;

public interface IMilestoneRepository : IRepository<MilestoneContract>
{
    Task<IEnumerable<MilestoneContract>> GetByProjectIdAsync(string projectId);
}
