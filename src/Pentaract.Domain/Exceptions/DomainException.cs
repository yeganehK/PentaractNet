namespace Pentaract.Domain.Exceptions;

public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}

public class NotFoundException : DomainException
{
    public NotFoundException(string entity, object key)
        : base($"{entity} with key '{key}' was not found.") { }
}

public class ConflictException : DomainException
{
    public ConflictException(string message) : base(message) { }
}

public class ForbiddenException : DomainException
{
    public ForbiddenException(string message = "Access denied.") : base(message) { }
}

public class UnauthorizedException : DomainException
{
    public UnauthorizedException(string message = "Invalid credentials.") : base(message) { }
}

public class BadRequestException : DomainException
{
    public BadRequestException(string message) : base(message) { }
}
