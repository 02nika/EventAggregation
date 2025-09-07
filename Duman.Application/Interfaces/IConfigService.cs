using Duman.Domain.Dtos;
using Duman.Domain.Utilities;

namespace Duman.Application.Interfaces;

public interface IConfigService
{
    Task<List<Domain.Entities.Config>> GetAllAsync();
    Task<Guid> CreateAsync(ConfigDto configDto);
    Task<Result> UpdateAsync(Guid id, ConfigUpdateDto config);
}