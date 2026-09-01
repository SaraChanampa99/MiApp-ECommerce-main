using MediatR;

namespace MiApp.Application.Features.Auth.Commands.MakeAdmin;

public record MakeAdminCommand(string Email) : IRequest<MakeAdminResponse>;

public record MakeAdminResponse(string Email, string Role);
