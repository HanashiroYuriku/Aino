using Aino.Application.Common;

namespace Aino.Application.Abstractions;

public interface IAuthService
{
    Task<Result> RegisterAsync();
}