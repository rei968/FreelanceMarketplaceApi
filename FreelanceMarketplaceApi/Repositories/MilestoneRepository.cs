using MongoDB.Driver;
using FreelanceMarketplaceApi.Models;

namespace FreelanceMarketplaceApi.Repositories;

public class MilestoneRepository : IMilestoneRepository
{
    private readonly IMongoCollection<MilestoneContract> _collection;

    public MilestoneRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<MilestoneContract>("Milestones");
    }

    public async Task<IEnumerable<MilestoneContract>> GetAllAsync() =>
        await _collection.Find(_ => true).ToListAsync();

    public async Task<MilestoneContract?> GetByIdAsync(string id) =>
        await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();

    public async Task CreateAsync(MilestoneContract entity) =>
        await _collection.InsertOneAsync(entity);

    public async Task UpdateAsync(string id, MilestoneContract entity) =>
        await _collection.ReplaceOneAsync(x => x.Id == id, entity);

    public async Task DeleteAsync(string id) =>
        await _collection.DeleteOneAsync(x => x.Id == id);

    public async Task<IEnumerable<MilestoneContract>> GetByProjectIdAsync(string projectId) =>
        await _collection.Find(x => x.ProjectId == projectId).ToListAsync();
}
