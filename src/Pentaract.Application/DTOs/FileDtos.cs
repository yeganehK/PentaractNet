namespace Pentaract.Application.DTOs;

public record FileDto(Guid Id, string Path, string Name, long Size, bool IsFolder, bool IsUploaded);
public record DownloadFileResult(Stream Stream, string FileName, long Size);
