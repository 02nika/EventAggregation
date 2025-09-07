using Duman.Domain.Dtos;
using Duman.Domain.Utilities;

namespace Duman.Application.Interfaces;

public interface IClientService
{
    Task<Result> BetAsync(BetDto dto);
    Task<Result> DepositAsync(DepositDto dto);
}