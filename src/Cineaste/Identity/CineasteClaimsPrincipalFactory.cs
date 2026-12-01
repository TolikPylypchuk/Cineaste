using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Cineaste.Identity;

public class CineasteClaimsPrincipalFactory(UserManager<CineasteUser> userManager, IOptions<IdentityOptions> options)
    : UserClaimsPrincipalFactory<CineasteUser>(userManager, options)
{
    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(CineasteUser user)
    {
        var identity = await base.GenerateClaimsAsync(user);
        identity.AddClaim(new Claim(CineasteClaims.ListId, user.ListId.ToString()));
        return identity;
    }
}
