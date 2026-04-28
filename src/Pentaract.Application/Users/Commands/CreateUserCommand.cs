using FluentValidation;
using MediatR;
using Pentaract.Application.DTOs;
using Pentaract.Domain.Entities;
using Pentaract.Domain.Exceptions;
using Pentaract.Domain.Interfaces;
using Pentaract.Domain.ValueObjects;

namespace Pentaract.Application.Users.Commands;

public record CreateUserCommand(string Email, string Password) : IRequest<UserDto>;

public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
    }
}

public class CreateUserCommandHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateUserCommand, UserDto>
{
    public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var email = Email.Create(request.Email);

        if (await userRepository.ExistsAsync(email.Value, cancellationToken))
            throw new ConflictException($"User with email '{email.Value}' already exists.");

        var hash = HashedPassword.FromHash(passwordHasher.Hash(request.Password));
        var user = User.Create(email, hash);

        await userRepository.AddAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new UserDto(user.Id, user.Email, user.CreatedAt);
    }
}
