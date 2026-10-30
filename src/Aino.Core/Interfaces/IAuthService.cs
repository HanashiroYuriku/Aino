using Aino.Core.Common;

namespace Aino.Core.Interfaces;

public interface IAuthService
{
    Task<Result> RegisterAsync();
}