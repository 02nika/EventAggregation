using Duman.Application.Interfaces;
using Duman.Domain.Dtos;
using Duman.Domain.Entities;
using Duman.Domain.Interfaces;
using Duman.Domain.Utilities;

namespace Duman.Application.Services;

public class PlayerService : IPlayerService
{
    private readonly IPlayerRepository _playerRepository;

    public PlayerService(IPlayerRepository playerRepository)
    {
        _playerRepository = playerRepository;
    }

    public async Task<List<Player>> GetAllAsync()
    {
        return await _playerRepository.GetAllAsync();
    }
    
    public async Task<Guid> CreateAsync(PlayerDto playerDto)
    {
        var entity = new Player
        {
            Name = playerDto.Name,
            Amount = playerDto.Amount,
            Country = playerDto.Country
        };

        await _playerRepository.AddAsync(entity);
        await _playerRepository.SaveChangesAsync();

        return entity.GlobalId;
    }

    public async Task<Result> DeleteAsync(Guid id)
    {
        var p =  await _playerRepository.GetByIdAsync(id);
        
        if (p is null) return Result.Fail("Player not found");

        _playerRepository.Remove(p);
        await _playerRepository.SaveChangesAsync();
        
        return Result.Success();
    }
}