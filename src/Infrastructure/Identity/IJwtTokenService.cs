namespace CleanArch.Infrastructure.Identity;

public interface IJwtTokenService
{
    /// Issues a signed access token plus a raw refresh token string for the given user.
    /// The caller (AuthController) is responsible for persisting/validating the refresh token.
    (string AccessToken, DateTimeOffset ExpiresAt) CreateAccessToken(ApplicationUser user, IList<string> roles);

    string CreateRefreshToken();
}
