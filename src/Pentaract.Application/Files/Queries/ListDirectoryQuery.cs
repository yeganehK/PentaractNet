using MediatR;
using Pentaract.Application.DTOs;
using Pentaract.Domain.Enums;
using Pentaract.Domain.Exceptions;
using Pentaract.Domain.Interfaces;

namespace Pentaract.Application.Files.Queries;

public record ListDirectoryQuery(Guid StorageId, string Path, Guid UserId) : IRequest<List<FileDto>>;

public class ListDirectoryQueryHandler(
    IStorageAccessRepository accessRepository,
    IStorageFileRepository fileRepository) : IRequestHandler<ListDirectoryQuery, List<FileDto>>
{
    public async Task<List<FileDto>> Handle(ListDirectoryQuery request, CancellationToken cancellationToken)
    {
        if (!await accessRepository.HasAccessAsync(request.UserId, request.StorageId, AccessType.Read, cancellationToken))
            throw new ForbiddenException();

        var path = string.IsNullOrEmpty(request.Path) ? "" : request.Path.TrimStart('/');
        var files = await fileRepository.ListDirectoryAsync(request.StorageId, path, cancellationToken);

        return files.Select(f =>
        {
            var name = f.Path.TrimEnd('/');
            var lastSlash = name.LastIndexOf('/');
            if (lastSlash >= 0) name = name[(lastSlash + 1)..];
            return new FileDto(f.Id, f.Path, name, f.Size, f.IsFolder, f.IsUploaded);
        }).ToList();
    }
}
