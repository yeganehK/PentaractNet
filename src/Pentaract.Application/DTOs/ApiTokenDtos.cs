namespace Pentaract.Application.DTOs;

public record ApiTokenDto(Guid Id, string Name, string TokenPrefix, DateTime CreatedAt, DateTime? ExpiresAt, DateTime? RevokedAt);
public record ApiTokenCreatedDto(Guid Id, string Name, string RawToken, DateTime? ExpiresAt);
