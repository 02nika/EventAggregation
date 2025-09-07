using System.ComponentModel.DataAnnotations;
using Duman.Domain.Constants;

namespace Duman.Domain.Entities;

public class Player
{
    [Key]
    public int Id { get; set; }

    public Guid GlobalId { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public double Amount { get; set; }
    public Counties Country { get; set; }
}