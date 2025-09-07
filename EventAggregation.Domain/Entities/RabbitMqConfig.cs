namespace EventAggregation.Domain.Entities;

public class RabbitMqConfig
{
    public string? HostName { get; set; }
    public ExchangeConfig? Client { get; set; }
    public ExchangeConfig? Config { get; set; }
    public Rewards Rewards { get; set; }
}

public class ExchangeConfig
{
    public string? Exchange { get; set; }
    public string? RoutingKey { get; set; }
    public string? Queue { get; set; }
    public string? LogRoutingKey { get; set; }
    public string? LogQueue { get; set; }
}

public class Rewards
{
    public string? QueuePrefix { get; set; }
}