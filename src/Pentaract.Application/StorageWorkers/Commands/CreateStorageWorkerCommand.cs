using FluentValidation;
using MediatR;
using Pentaract.Application.DTOs;
using Pentaract.Domain.Entities;
using Pentaract.Domain.Interfaces;

namespace Pentaract.Application.StorageWorkers.Commands;

public record CreateStorageWorkerCommand(string Name, string Token, Guid? StorageId, Guid UserId) : IRequest<StorageWorkerDto>;

public class CreateStorageWorkerCommandValidator : AbstractValidator<CreateStorageWorkerCommand>
{
    public CreateStorageWorkerCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(255);
        RuleFor(x => x.Token).NotEmpty().MaximumLength(255);
    }
}

public class CreateStorageWorkerCommandHandler(
    IStorageWorkerRepository workerRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateStorageWorkerCommand, StorageWorkerDto>
{
    public async Task<StorageWorkerDto> Handle(CreateStorageWorkerCommand request, CancellationToken cancellationToken)
    {
        var worker = StorageWorker.Create(request.Name, request.Token, request.UserId, request.StorageId);

        await workerRepository.AddAsync(worker, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new StorageWorkerDto(worker.Id, worker.Name, worker.UserId, worker.Token, worker.StorageId);
    }
}
