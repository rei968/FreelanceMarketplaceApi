using MongoDB.Driver;
using FreelanceMarketplaceApi.Models;

namespace FreelanceMarketplaceApi.Repositories;

public class FreelancerRepository : IFreelancerRepository
{
    private readonly IMongoCollection<Freelancer> _collection;

    public FreelancerRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<Freelancer>("Freelancers");
    }

    public async Task<IEnumerable<Freelancer>> GetAllAsync() =>
        await _collection.Find(_ => true).ToListAsync();

    public async Task<Freelancer?> GetByIdAsync(string id) =>
        await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();

    public async Task CreateAsync(Freelancer entity) =>
        await _collection.InsertOneAsync(entity);

    public async Task UpdateAsync(string id, Freelancer entity) =>
        await _collection.ReplaceOneAsync(x => x.Id == id, entity);

    public async Task DeleteAsync(string id) =>
        await _collection.DeleteOneAsync(x => x.Id == id);

    public async Task<IEnumerable<Freelancer>> GetVerifiedAsync() =>
        await _collection.Find(x => x.IsVerified).ToListAsync();
}
