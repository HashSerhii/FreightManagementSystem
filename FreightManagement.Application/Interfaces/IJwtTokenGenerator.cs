using FreightManagement.Domain.Entities;

namespace FreightManagement.Application.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user, IList<string> roles);
}