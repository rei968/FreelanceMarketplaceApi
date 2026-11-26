using FreelanceMarketplaceApi.Models;

namespace FreelanceMarketplaceApi.Services;

public interface ITokenService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
}
