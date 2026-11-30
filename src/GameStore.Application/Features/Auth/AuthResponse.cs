namespace GameStore.Application.Features.Auth;

public record AuthResponse(string Token, Guid Id, string Email, string Role);