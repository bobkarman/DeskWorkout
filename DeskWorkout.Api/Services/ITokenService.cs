using DeskWorkout.Api.Models;

namespace DeskWorkout.Api.Services;

public interface ITokenService
{
    string GenerateToken(User user);
}
