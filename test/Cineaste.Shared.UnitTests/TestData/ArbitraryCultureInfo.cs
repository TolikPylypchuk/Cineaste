using System.Globalization;

namespace Cineaste.Shared.TestData;

public class ArbitraryCultureInfo : Arbitrary<CultureInfo>
{
    public override Gen<CultureInfo> Generator =>
        Gen.Elements(CultureInfo.GetCultures(CultureTypes.AllCultures));
}
