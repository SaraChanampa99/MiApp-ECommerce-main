using MediatR;
using MiApp.Application.Interfaces;
using MiApp.Domain.Interfaces;

namespace MiApp.Application.Features.Auth.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponse?>
{
    private readonly IUserRepository  _userRepo;
    private readonly ITokenService    _tokenService;
    private readonly IPasswordService _passwordService;

    public LoginCommandHandler(
        IUserRepository  userRepo,
        ITokenService    tokenService,
        IPasswordService passwordService)
    {
        _userRepo        = userRepo;
        _tokenService    = tokenService;
        _passwordService = passwordService;
    }

    public async Task<LoginResponse?> Handle(LoginCommand cmd, CancellationToken ct)
    {
        var user = await _userRepo.GetByEmailAsync(cmd.Email, ct);

        // Credenciales incorrectas -> null -> el controller devuelve 401.
        // (No usamos NotFoundException: no es un recurso inexistente, es auth fallida.)
        if (user is null)
            return null;

        if (!_passwordService.Verify(cmd.Password, user.PasswordHash))
            return null;

        return new LoginResponse(_tokenService.GenerateToken(user));
    }
}
