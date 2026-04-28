using MediatR;
using Pentaract.Domain.Exceptions;
using Pentaract.Domain.Interfaces;

namespace Pentaract.Application.ApiTokens.Commands;

public record RevokeApiTokenCommand(Guid TokenId, Guid UserId) : IRequest;

public class RevokeApiTokenCommandHandler(
    IApiTokenRepository tokenRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<RevokeApiTokenCommand>
{
    public async Task Handle(RevokeApiTokenCommand request, CancellationToken cancellationToken)
    {
        var token = await tokenRepository.GetByIdAsync(request.TokenId, cancellationToken)
            ?? throw new NotFoundException("ApiToken", request.TokenId);

        if (token.UserId != request.UserId)
            throw new ForbiddenException();

        token.Revoke();
        await tokenRepository.UpdateAsync(token, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
