using Recam.Models.Entities;

namespace Recam.Service.Interfaces;

public interface ITokenService
{
    string CreateToken(User user, string role);
}
