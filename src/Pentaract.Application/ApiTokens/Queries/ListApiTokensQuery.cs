using MediatR;
using Pentaract.Application.DTOs;
using Pentaract.Domain.Interfaces;

namespace Pentaract.Application.ApiTokens.Queries;

public record ListApiTokensQuery(Guid UserId) : IRequest<List<ApiTokenDto>>;

public class ListApiTokensQueryHandler(IApiTokenRepository tokenRepository)
    : IRequestHandler<ListApiTokensQuery, List<ApiTokenDto>>
{
    public async Task<List<ApiTokenDto>> Handle(ListApiTokensQuery request, CancellationToken cancellationToken)
    {
        var tokens = await tokenRepository.GetByUserIdAsync(request.UserId, cancellationToken);
        return tokens.Select(t => new ApiTokenDto(
            t.Id, t.Name, t.TokenPrefix, t.CreatedAt, t.ExpiresAt, t.RevokedAt
        )).ToList();
    }
}
