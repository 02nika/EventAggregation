namespace Duman.Domain.Utilities;

public class Result
{
    public bool IsSuccess { get; init; }
    public string? Error { get; init; }

    public static Result Success() => new Result { IsSuccess = true };
    public static Result Fail(string error) => new Result { IsSuccess = false, Error = error };
}
