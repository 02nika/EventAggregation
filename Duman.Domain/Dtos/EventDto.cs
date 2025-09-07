namespace Duman.Domain.Dtos;

public class EventDto
{
    public Guid EventId { get; set; }
    public string EventType { get; set; }
    public Guid PlayerId { get; set; }
    public double Amount { get; set; }
    public Guid? SubscriberKey { get; set; }
    public DateTime OccurredAt { get; set; }
    public Dictionary<string, string>? Meta { get; set; }
}
