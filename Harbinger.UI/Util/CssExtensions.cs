using Harbinger.Domain.Util;

namespace Harbinger.UI.Util;

public static class CssExtensions
{

    public static string CssSplitPer(this string baseClss, params IEnumerable<string> splits) => splits
        .Select(cls => $"{baseClss}-{cls}")
        .Prepend(baseClss)
        .MakeString(" ");


}
