namespace Duman.Domain.Dtos;

public class DepositDto
{
    public Guid PlayerId { get; set; }
    public Guid SubscriberKey { get; set; }
    public double Amount { get; set; }
}