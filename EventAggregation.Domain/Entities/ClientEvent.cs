using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace EventAggregation.Domain.Entities;

public class ClientEvent
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    [BsonRepresentation(BsonType.String)]
    public Guid EventId { get; set; }
   
    public string EventType { get; set; }
    
    [BsonRepresentation(BsonType.String)]
    public Guid PlayerId { get; set; }
    
    [BsonRepresentation(BsonType.String)]
    public Guid? SubscriberKey { get; set; }
    
    public double Amount { get; set; }
    
    public DateTime OccurredAt { get; set; }
    
    public Dictionary<string, string>? Meta { get; set; }
}