namespace GameStore.Application.Features.Auth;

public interface IJwtTokenService
{
    string GenerateToken(Guid userId, string email, string role);
}