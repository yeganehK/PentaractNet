using MediatR;
using Pentaract.Application.DTOs;
using Pentaract.Domain.Enums;
using Pentaract.Domain.Exceptions;
using Pentaract.Domain.Interfaces;

namespace Pentaract.Application.Files.Queries;

public record SearchFilesQuery(Guid StorageId, string BasePath, string SearchPattern, Guid UserId) : IRequest<List<FileDto>>;

public class SearchFilesQueryHandler(
    IStorageAccessRepository accessRepository,
    IStorageFileRepository fileRepository) : IRequestHandler<SearchFilesQuery, List<FileDto>>
{
    public async Task<List<FileDto>> Handle(SearchFilesQuery request, CancellationToken cancellationToken)
    {
        if (!await accessRepository.HasAccessAsync(request.UserId, request.StorageId, AccessType.Read, cancellationToken))
            throw new ForbiddenException();

        var basePath = string.IsNullOrEmpty(request.BasePath) ? "" : request.BasePath.TrimStart('/');
        var files = await fileRepository.SearchAsync(request.StorageId, basePath, request.SearchPattern, cancellationToken);

        return files.Select(f =>
        {
            var name = f.Path.TrimEnd('/');
            var lastSlash = name.LastIndexOf('/');
            if (lastSlash >= 0) name = name[(lastSlash + 1)..];
            return new FileDto(f.Id, f.Path, name, f.Size, f.IsFolder, f.IsUploaded);
        }).ToList();
    }
}
