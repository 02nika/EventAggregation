using Duman.Domain.Constants;

namespace Duman.Domain.Dtos;

public class PlayerDto
{
    public string Name { get; set; } = string.Empty;
    public double Amount { get; set; }
    public Counties Country { get; set; }
}