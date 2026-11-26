using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace FreelanceMarketplaceApi.Models;

public class FreelanceProject
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string id { get; set; } = string.Empty;
    [BsonIgnore]
    public string Id { get => id; set => id = value; }

    [BsonElement("title")]
    public string title { get; set; } = string.Empty;
    [BsonIgnore]
    public string Title { get => title; set => title = value; }

    [BsonElement("description")]
    public string description { get; set; } = string.Empty;
    [BsonIgnore]
    public string Description { get => description; set => description = value; }

    [BsonElement("budget")]
    public decimal budget { get; set; }
    [BsonIgnore]
    public decimal Budget { get => budget; set => budget = value; }

    [BsonElement("deadline")]
    public DateTime deadline { get; set; }
    [BsonIgnore]
    public DateTime Deadline { get => deadline; set => deadline = value; }

    [BsonElement("status")]
    public ProjectStatus status { get; set; } = ProjectStatus.Open;
    [BsonIgnore]
    public ProjectStatus Status { get => status; set => status = value; }

    [BsonElement("freelancerId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? freelancerId { get; set; }
    [BsonIgnore]
    public string? FreelancerId { get => freelancerId; set => freelancerId = value; }
}
