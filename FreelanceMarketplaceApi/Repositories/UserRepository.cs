using MongoDB.Driver;
using FreelanceMarketplaceApi.Models;

namespace FreelanceMarketplaceApi.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IMongoCollection<User> _collection;

    public UserRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<User>("Users");
    }

    public async Task<IEnumerable<User>> GetAllAsync() =>
        await _collection.Find(_ => true).ToListAsync();

    public async Task<User?> GetByIdAsync(string id) =>
        await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();

    public async Task CreateAsync(User entity) =>
        await _collection.InsertOneAsync(entity);

    public async Task UpdateAsync(string id, User entity) =>
        await _collection.ReplaceOneAsync(x => x.Id == id, entity);

    public async Task DeleteAsync(string id) =>
        await _collection.DeleteOneAsync(x => x.Id == id);

    public async Task<User?> GetByEmailAsync(string email) =>
        await _collection.Find(x => x.Email.ToLower() == email.ToLower()).FirstOrDefaultAsync();

    public async Task<User?> GetByRefreshTokenAsync(string refreshToken) =>
        await _collection.Find(x => x.RefreshToken == refreshToken).FirstOrDefaultAsync();
}
