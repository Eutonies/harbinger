using Harbinger.Domain.Util;

namespace Harbinger.UI.Util;

public static class CssExtensions
{

    public static string CssSplitPer(this string baseClss, params IEnumerable<string> splits) => splits
        .Select(cls => $"{baseClss}-{cls}")
        .Prepend(baseClss)
        .MakeString(" ");

    public static string CssConcat(this string baseCls, params IEnumerable<string> vals) => vals
        .Select(_ => _.Trim())
        .WhereNot(string.IsNullOrWhiteSpace)
        .MakeString("-")
        .Cipe(_ => _.Length > 1, sufx => $"{baseCls}-{sufx}") ?? baseCls;

}
