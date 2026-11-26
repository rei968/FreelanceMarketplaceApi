using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace FreelanceMarketplaceApi.Models;

public class MilestoneContract
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string id { get; set; } = string.Empty;
    [BsonIgnore]
    public string Id { get => id; set => id = value; }

    [BsonElement("projectId")]
    public string projectId { get; set; } = string.Empty;
    [BsonIgnore]
    public string ProjectId { get => projectId; set => projectId = value; }

    [BsonElement("title")]
    public string title { get; set; } = string.Empty;
    [BsonIgnore]
    public string Title { get => title; set => title = value; }

    [BsonElement("amount")]
    public decimal amount { get; set; }
    [BsonIgnore]
    public decimal Amount { get => amount; set => amount = value; }

    [BsonElement("status")]
    public MilestoneStatus status { get; set; } = MilestoneStatus.Pending;
    [BsonIgnore]
    public MilestoneStatus Status { get => status; set => status = value; }

    [BsonElement("repositoryUrl")]
    public string repositoryUrl { get; set; } = string.Empty;
    [BsonIgnore]
    public string RepositoryUrl { get => repositoryUrl; set => repositoryUrl = value; }

    [BsonElement("fundedAt")]
    public DateTime? fundedAt { get; set; }
    [BsonIgnore]
    public DateTime? FundedAt { get => fundedAt; set => fundedAt = value; }
}
