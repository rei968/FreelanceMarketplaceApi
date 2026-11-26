using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace FreelanceMarketplaceApi.Models;

public class Freelancer
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string id { get; set; } = string.Empty;
    [BsonIgnore]
    public string Id { get => id; set => id = value; }

    [Required(ErrorMessage = "Ім'я є обов'язковим")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Ім'я має бути від 2 до 50 символів")]
    [BsonElement("name")]
    public string name { get; set; } = string.Empty;
    [BsonIgnore]
    public string Name { get => name; set => name = value; }

    [Required(ErrorMessage = "Email обов'язковий")]
    [EmailAddress(ErrorMessage = "Некоректний формат email")]
    [BsonElement("email")]
    public string email { get; set; } = string.Empty;
    [BsonIgnore]
    public string Email { get => email; set => email = value; }

    [Range(50, 5000, ErrorMessage = "Погодинна ставка має бути від 50 до 5000 грн")]
    [BsonElement("hourlyRate")]
    public decimal hourlyRate { get; set; }
    [BsonIgnore]
    public decimal HourlyRate { get => hourlyRate; set => hourlyRate = value; }

    [Range(1.0, 5.0, ErrorMessage = "Рейтинг має бути від 1.0 до 5.0")]
    [BsonElement("rating")]
    public double rating { get; set; } = 5.0;
    [BsonIgnore]
    public double Rating { get => rating; set => rating = value; }

    [BsonElement("isVerified")]
    public bool isVerified { get; set; } = false;
    [BsonIgnore]
    public bool IsVerified { get => isVerified; set => isVerified = value; }
}
