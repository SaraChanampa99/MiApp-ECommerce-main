using MediatR;

namespace MiApp.Application.Features.Auth.Commands.Register;

public record RegisterCommand(string Email, string Name, string Password)
    : IRequest<RegisterResponse>;

public record RegisterResponse(string Token);
