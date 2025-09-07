using Duman.Application.Interfaces;
using Duman.Domain.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Duman.Client.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class ConfigController : ControllerBase
{
    private readonly IConfigService _configService;

    public ConfigController(IConfigService configService)
    {
        _configService = configService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _configService.GetAllAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ConfigDto configDto)
    {
        var id = await _configService.CreateAsync(configDto);
        
        return Ok(id);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] ConfigUpdateDto config)
    {
        await _configService.UpdateAsync(id, config);

        return Ok(id);
    }
}