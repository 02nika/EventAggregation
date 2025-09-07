using Duman.Domain.Dtos;
using Duman.Domain.Entities;
using Duman.Domain.Utilities;

namespace Duman.Application.Interfaces;

public interface IPlayerService
{
    Task<List<Player>> GetAllAsync();
    Task<Guid> CreateAsync(PlayerDto playerDto);
    Task<Result> DeleteAsync(Guid id);
}