using FreelanceMarketplaceApi.Models;

namespace FreelanceMarketplaceApi.Repositories;

public interface IProjectRepository : IRepository<FreelanceProject>
{
    Task<IEnumerable<FreelanceProject>> GetByFreelancerIdAsync(string freelancerId);
}
