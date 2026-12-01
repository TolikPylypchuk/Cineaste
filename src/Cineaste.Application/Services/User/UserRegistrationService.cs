using Cineaste.Application.Services.List;

using Microsoft.AspNetCore.Identity;

namespace Cineaste.Application.Services.User;

internal sealed partial class UserRegistrationService(
    UserManager<CineasteUser> userManager,
    IUserStore<CineasteUser> userStore,
    CineasteDbContext dbContext,
    IDefaultListCreator defaultListCreator,
    TimeProvider timeProvider,
    ILogger<UserRegistrationService> logger)
    : IUserRegistrationService
{
    private readonly UserManager<CineasteUser> userManager = userManager;
    private readonly CineasteDbContext dbContext = dbContext;
    private readonly IDefaultListCreator defaultListCreator = defaultListCreator;
    private readonly TimeProvider timeProvider = timeProvider;

    private readonly IUserEmailStore<CineasteUser> userStore = userStore is IUserEmailStore<CineasteUser> userEmailStore
        ? userEmailStore
        : throw new ArgumentException("User store must implement IUserEmailStore", nameof(userStore));

    public async Task<(CineasteUser User, IdentityResult Result)> RegisterUser(
        string email, string password, Guid invitationCode)
    {
        this.LogUserRegistration(email);

        var codeId = Id.For<CineasteUserInvitationCode>(invitationCode);

        var userInvitationCode = await this.dbContext
            .UserInvitationCodes
            .Where(code => code.Id == codeId && code.User == null)
            .SingleOrDefaultAsync()
            ?? throw new InvalidInvitationCodeException(invitationCode);

        var user = new CineasteUser(email);
        await userStore.SetEmailAsync(user, email, CancellationToken.None);

        var list = this.defaultListCreator.CreateDefaultList();
        this.dbContext.Lists.Add(list);

        user.ListId = list.Id;

        var result = await this.userManager.CreateAsync(user, password);

        if (result.Succeeded)
        {
            userInvitationCode.AssignToUser(user, this.timeProvider.GetUtcNow());
            await this.dbContext.SaveChangesAsync();
        }

        return (user, result);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Registering a new user with email {Email}")]
    private partial void LogUserRegistration(string email);
}
