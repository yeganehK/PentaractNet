using Pentaract.Domain.Entities;

namespace Pentaract.Domain.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user);
}
