using System.Text;

namespace Harbinger.Domain.Util;

public static class StringExtensions
{


    public static string Repeat(this int noOfTimes, string toRepeat)
    {
        var sb = new StringBuilder();
        foreach (var indx in Enumerable.Range(0, noOfTimes))
            sb.Append(toRepeat);
        return sb.ToString();
    }
    public static string ToSpaces(this int noOfTimes) => noOfTimes.Repeat(" ");


    public static string KeyIt(this string idString) => idString.ToLower().Trim();

}
