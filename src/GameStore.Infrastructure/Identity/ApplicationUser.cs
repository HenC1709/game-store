using Microsoft.AspNetCore.Identity;

namespace GameStore.Infrastructure.Identity;

public class ApplicationUser : IdentityUser<Guid>
{
    public string Name { get; set; } = string.Empty;
}