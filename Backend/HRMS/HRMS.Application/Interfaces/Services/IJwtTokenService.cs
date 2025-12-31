using HRMS.Domain.Entities;

namespace HRMS.Application.Interfaces.Services;

public interface IJwtTokenService
{
    string GenerateToken(User user);
}

