using ILACERP.Application.Features.Auth.Login;
using ILACERP.Domain.Entities;

namespace ILACERP.Application.Services
{
    public interface IJwtProvider
    {
        Task<LoginCommandResponse> CreateToken(AppUser user);
    }
}
