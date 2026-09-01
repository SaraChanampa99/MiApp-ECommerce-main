using MediatR;
using MiApp.Application.Interfaces;
using MiApp.Domain.Entities;
using MiApp.Domain.Exceptions;
using MiApp.Domain.Interfaces;

namespace MiApp.Application.Features.Auth.Commands.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, RegisterResponse>
{
    private readonly IUserRepository  _userRepo;
    private readonly ITokenService    _tokenService;
    private readonly IPasswordService _passwordService;
    private readonly IUnitOfWork      _unitOfWork;

    public RegisterCommandHandler(
        IUserRepository  userRepo,
        ITokenService    tokenService,
        IPasswordService passwordService,
        IUnitOfWork      unitOfWork)
    {
        _userRepo        = userRepo;
        _tokenService    = tokenService;
        _passwordService = passwordService;
        _unitOfWork      = unitOfWork;
    }

    public async Task<RegisterResponse> Handle(RegisterCommand cmd, CancellationToken ct)
    {
        var exists = await _userRepo.ExistsByEmailAsync(cmd.Email, ct);
        if (exists)
            throw new DomainException("Ya existe un usuario con ese email.");

        var hash = _passwordService.Hash(cmd.Password);
        var user = new User(cmd.Email, cmd.Name, hash);  // siempre Role = "User"

        await _userRepo.AddAsync(user, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return new RegisterResponse(_tokenService.GenerateToken(user));
    }
}
