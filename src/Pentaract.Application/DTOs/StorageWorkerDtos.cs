namespace Pentaract.Application.DTOs;

public record StorageWorkerDto(Guid Id, string Name, Guid UserId, string Token, Guid? StorageId);
