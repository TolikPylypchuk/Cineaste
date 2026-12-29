using System.Globalization;

namespace Cineaste.Application.Localization;

public sealed class CultureProvider
{
    public ImmutableList<SimpleCultureModel> GetAllCultures() =>
        CultureInfo.GetCultures(CultureTypes.AllCultures)
            .Select(culture => new SimpleCultureModel(culture.ToString(), culture.EnglishName))
            .ToImmutableList();
}
