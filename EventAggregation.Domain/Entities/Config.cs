using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace EventAggregation.Domain.Entities;

public class Config
{
    [Key]
    public Guid Id { get; set; }
    public string? ProviderService { get; set; }
    public string? SubscriberService { get; set; }
    public string? Owner { get; set; }
    public Guid? SubscriberKey { get; set; }
    public string? EventType { get; set; }
    public JsonDocument? Filters { get; set; }
    public JsonDocument? Rule { get; set; }
}