using GameStore.Application.Features.Auth;

using Microsoft.AspNetCore.Identity;

namespace GameStore.Infrastructure.Identity;

public class AuthService(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole<Guid>> roleManager,
    IJwtTokenService jwtTokenService) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        // 1. ¿Ya existe ese correo?
        var existing = await userManager.FindByEmailAsync(request.Email);
        if (existing is not null)
            throw new EmailAlreadyRegisteredException();

        // 2. Crear el usuario (Identity hashea la contraseña)
        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            Name = request.Name,
        };

        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            throw new RegistrationFailedException(result.Errors.Select(e => e.Description));

        // 3. Darle el rol de comprador
        if (!await roleManager.RoleExistsAsync(Roles.Customer))
        {
            var roleResult = await roleManager.CreateAsync(
                new IdentityRole<Guid>(Roles.Customer));

            if (!roleResult.Succeeded)
                throw new RegistrationFailedException(
                    roleResult.Errors.Select(e => e.Description));
        }

        var assignmentResult = await userManager.AddToRoleAsync(
            user, Roles.Customer);

        if (!assignmentResult.Succeeded)
            throw new RegistrationFailedException(
                assignmentResult.Errors.Select(e => e.Description));

        // 4. Respuesta con el token
        var token = jwtTokenService.GenerateToken(user.Id, request.Email, Roles.Customer);
        return new AuthResponse(token, user.Id, request.Email, Roles.Customer);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        // 1. Buscar al usuario
        var user = await userManager.FindByEmailAsync(request.Email);

        // 2. Verificar la contraseña (el mismo error si el correo no existe o la clave está mal)
        if (user is null || !await userManager.CheckPasswordAsync(user, request.Password))
            throw new InvalidCredentialsException();

        // 3. Su rol
        var roles = await userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? Roles.Customer;

        // 4. Respuesta con el token
        var token = jwtTokenService.GenerateToken(user.Id, request.Email, role);
        return new AuthResponse(token, user.Id, request.Email, role);
    }
}