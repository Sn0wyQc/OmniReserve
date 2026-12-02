using MediatR;
using OmniReserve.Application.Common.Interfaces;
using OmniReserve.Domain.Entities;
using OmniReserve.Domain.ValueObjects;

namespace OmniReserve.Application.Users.Commands.CreateUser;

public record CreateUserCommand(string Name, string Email, string Password) : IRequest<Guid>;

public sealed class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Guid>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;

    public CreateUserCommandHandler(IUserRepository userRepository, IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var email = new EmailAddress(request.Email);
        var existingUser = await _userRepository.GetByEmailAsync(email);
        if (existingUser is not null)
            throw new InvalidOperationException("Ya existe una cuenta con ese correo electrónico.");

        var user = new User(request.Name, email, _passwordHasher.Hash(request.Password));
        await _userRepository.AddAsync(user);
        return user.Id;
    }
}
