using HRManagementSystem.Domain.Entities;

namespace HRManagementSystem.Application.Interfaces;

public interface ITokenService
{
    string GenerateToken(User user);
}
