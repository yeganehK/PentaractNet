using FluentValidation;
using MediatR;
using Pentaract.Application.DTOs;
using Pentaract.Domain.Entities;
using Pentaract.Domain.Exceptions;
using Pentaract.Domain.Interfaces;
using Pentaract.Domain.ValueObjects;

namespace Pentaract.Application.Storages.Commands;

public record CreateStorageCommand(string Name, long ChatId, Guid UserId) : IRequest<StorageDto>;

public class CreateStorageCommandValidator : AbstractValidator<CreateStorageCommand>
{
    public CreateStorageCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(255);
        RuleFor(x => x.ChatId).GreaterThan(0);
    }
}

public class CreateStorageCommandHandler(
    IStorageRepository storageRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateStorageCommand, StorageDto>
{
    public async Task<StorageDto> Handle(CreateStorageCommand request, CancellationToken cancellationToken)
    {
        if (await storageRepository.ExistsByChatIdAsync(request.ChatId, cancellationToken))
            throw new ConflictException($"Storage with chat_id '{request.ChatId}' already exists.");

        var chatId = ChatId.Create(request.ChatId);
        var storage = Storage.Create(request.Name, chatId, request.UserId);

        await storageRepository.AddAsync(storage, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new StorageDto(storage.Id, storage.Name, storage.ChatId, 0, 0);
    }
}
