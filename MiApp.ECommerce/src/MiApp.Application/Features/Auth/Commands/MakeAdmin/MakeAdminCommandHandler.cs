using MediatR;
using MiApp.Application.Common.Exceptions;
using MiApp.Domain.Entities;
using MiApp.Domain.Interfaces;

namespace MiApp.Application.Features.Auth.Commands.MakeAdmin;

public class MakeAdminCommandHandler : IRequestHandler<MakeAdminCommand, MakeAdminResponse>
{
    private readonly IUserRepository _userRepo;
    private readonly IUnitOfWork     _unitOfWork;

    public MakeAdminCommandHandler(IUserRepository userRepo, IUnitOfWork unitOfWork)
    {
        _userRepo   = userRepo;
        _unitOfWork = unitOfWork;
    }

    public async Task<MakeAdminResponse> Handle(MakeAdminCommand cmd, CancellationToken ct)
    {
        var user = await _userRepo.GetByEmailAsync(cmd.Email, ct)
            ?? throw new NotFoundException(nameof(User), cmd.Email);

        user.MakeAdmin();
        await _userRepo.UpdateAsync(user, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return new MakeAdminResponse(user.Email.Value, user.Role);
    }
}
