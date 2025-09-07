using Duman.Application.Interfaces;
using Duman.Domain.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Duman.Client.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class PlayerController : ControllerBase
{
    private readonly IPlayerService _playerService;

    public PlayerController(IPlayerService playerService)
    {
        _playerService = playerService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _playerService.GetAllAsync());
    }
    
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] PlayerDto playerDto)
    {
        var id = await _playerService.CreateAsync(playerDto);
        
        return Ok(id);
    }
    
    [HttpDelete]
    public async Task<IActionResult> Delete([FromQuery] Guid id)
    {
        var result = await _playerService.DeleteAsync(id);
        if (!result.IsSuccess) return BadRequest(result.Error);
        return Ok();
    }
}