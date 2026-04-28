using FluentValidation;
using MediatR;
using Pentaract.Application.DTOs;
using Pentaract.Domain.Entities;
using Pentaract.Domain.Interfaces;
using Pentaract.Domain.ValueObjects;

namespace Pentaract.Application.ApiTokens.Commands;

public record CreateApiTokenCommand(string Name, DateTime? ExpiresAt, Guid UserId) : IRequest<ApiTokenCreatedDto>;

public class CreateApiTokenCommandValidator : AbstractValidator<CreateApiTokenCommand>
{
    public CreateApiTokenCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(255);
        RuleFor(x => x.ExpiresAt).Must(d => d is null || d > DateTime.UtcNow)
            .WithMessage("Expiration date must be in the future.");
    }
}

public class CreateApiTokenCommandHandler(
    IApiTokenRepository tokenRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateApiTokenCommand, ApiTokenCreatedDto>
{
    public async Task<ApiTokenCreatedDto> Handle(CreateApiTokenCommand request, CancellationToken cancellationToken)
    {
        var (tokenValue, rawToken) = ApiTokenValue.Generate();
        var token = ApiToken.Create(request.Name, tokenValue, request.UserId, request.ExpiresAt);

        await tokenRepository.AddAsync(token, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new ApiTokenCreatedDto(token.Id, token.Name, rawToken, token.ExpiresAt);
    }
}
