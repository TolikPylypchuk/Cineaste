namespace Cineaste.Client.Security;

public static class AntiforgeryConstants
{
    public const string TokenPath = "/antiforgery/token";
    public const string CookieName = "Cineaste.Antiforgery";
    public const string HeaderName = "X-Cineaste-Xsrf-Token";
}
