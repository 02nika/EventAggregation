using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace EventAggregation.Domain.Entities;

public class ConfigEvent
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid RowId { get; set; } = Guid.NewGuid();

    public string? ProviderService { get; set; }
    public string? SubscriberService { get; set; }
    public string? Owner { get; set; }
    public Guid? SubscriberKey { get; set; }
    public string? EventType { get; set; }

    public List<FilterDto>? Filters  { get; set; }
    public RuleDto? Rule { get; set; }
}

public class FilterDto
{
    public string Field { get; set; }
    public string Op { get; set; }
    public string Value { get; set; }
}

public class RuleDto
{
    public double Threshold { get; set; }
    public double PointsPerThreshold { get; set; }
}