using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace FreelanceMarketplaceApi.Models;

public class User
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string id { get; set; } = string.Empty;
    [BsonIgnore]
    public string Id { get => id; set => id = value; }

    [BsonElement("username")]
    public string username { get; set; } = string.Empty;
    [BsonIgnore]
    public string Username { get => username; set => username = value; }

    [BsonElement("email")]
    public string email { get; set; } = string.Empty;
    [BsonIgnore]
    public string Email { get => email; set => email = value; }

    [BsonElement("passwordHash")]
    public string passwordHash { get; set; } = string.Empty;
    [BsonIgnore]
    public string PasswordHash { get => passwordHash; set => passwordHash = value; }

    [BsonElement("role")]
    public string role { get; set; } = "User"; // "User" or "Admin"
    [BsonIgnore]
    public string Role { get => role; set => role = value; }

    [BsonElement("refreshToken")]
    public string? refreshToken { get; set; }
    [BsonIgnore]
    public string? RefreshToken { get => refreshToken; set => refreshToken = value; }

    [BsonElement("refreshTokenExpiryTime")]
    public DateTime? refreshTokenExpiryTime { get; set; }
    [BsonIgnore]
    public DateTime? RefreshTokenExpiryTime { get => refreshTokenExpiryTime; set => refreshTokenExpiryTime = value; }
}
