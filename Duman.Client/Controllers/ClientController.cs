using Duman.Application.Interfaces;
using Duman.Domain.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Duman.Client.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class ClientController : ControllerBase
{
    private readonly IClientService _clientService;

    public ClientController(IClientService clientService)
    {
        _clientService = clientService;
    }

    [HttpPost]
    public async Task<IActionResult> Bet([FromBody] BetDto dto)
    {
        var result = await _clientService.BetAsync(dto);
        
        if (!result.IsSuccess) return BadRequest(result.Error);
        return Ok();
    }
    
    [HttpPost]
    public async Task<IActionResult> Deposit([FromBody] DepositDto dto)
    {
        var result = await _clientService.DepositAsync(dto);
        
        if (!result.IsSuccess) return BadRequest(result.Error);
        return Ok();
    }
}