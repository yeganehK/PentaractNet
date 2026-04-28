using Pentaract.Domain.Enums;

namespace Pentaract.Application.DTOs;

public record AccessDto(Guid Id, Guid UserId, string UserEmail, Guid StorageId, AccessType AccessType);
