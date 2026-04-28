namespace Pentaract.Application.DTOs;

public record StorageDto(Guid Id, string Name, long ChatId, long FilesCount, long TotalSize);
public record StorageDetailDto(Guid Id, string Name, long ChatId, long FilesCount, long TotalSize);
