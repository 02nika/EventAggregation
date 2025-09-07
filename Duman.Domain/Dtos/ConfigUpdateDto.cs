namespace Duman.Domain.Dtos;

public class ConfigUpdateDto
{
    public string? ProviderService { get; set; }
    public string? SubscriberService { get; set; }
    public string? Owner { get; set; }
    public string? EventType { get; set; }
    public List<FilterDto>? Filters { get; set; }
    public RuleDto? Rule { get; set; }
}