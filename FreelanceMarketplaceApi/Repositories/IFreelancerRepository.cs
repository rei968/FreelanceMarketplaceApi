using FreelanceMarketplaceApi.Models;

namespace FreelanceMarketplaceApi.Repositories;

public interface IFreelancerRepository : IRepository<Freelancer>
{
    Task<IEnumerable<Freelancer>> GetVerifiedAsync();
}
