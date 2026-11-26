using MongoDB.Driver;
using FreelanceMarketplaceApi.Models;

namespace FreelanceMarketplaceApi.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly IMongoCollection<FreelanceProject> _collection;

    public ProjectRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<FreelanceProject>("Projects");
    }

    public async Task<IEnumerable<FreelanceProject>> GetAllAsync() =>
        await _collection.Find(_ => true).ToListAsync();

    public async Task<FreelanceProject?> GetByIdAsync(string id) =>
        await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();

    public async Task CreateAsync(FreelanceProject entity) =>
        await _collection.InsertOneAsync(entity);

    public async Task UpdateAsync(string id, FreelanceProject entity) =>
        await _collection.ReplaceOneAsync(x => x.Id == id, entity);

    public async Task DeleteAsync(string id) =>
        await _collection.DeleteOneAsync(x => x.Id == id);

    public async Task<IEnumerable<FreelanceProject>> GetByFreelancerIdAsync(string freelancerId) =>
        await _collection.Find(x => x.FreelancerId == freelancerId).ToListAsync();
}
