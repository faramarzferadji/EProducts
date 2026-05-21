using MyScalar1.Auth.Models;

namespace MyScalar1.Auth.Services
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(ApplicationUser user, IEnumerable<string> roles);
    }
}
