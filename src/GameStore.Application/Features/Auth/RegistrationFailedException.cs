namespace GameStore.Application.Features.Auth;

public class RegistrationFailedException(IEnumerable<string> errors) : Exception(string.Join(" ", errors))
{
    public IReadOnlyList<string> Errors { get; } = errors.ToList();
}