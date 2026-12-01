using Harbinger.Domain.Util;

namespace Harbinger.UI.Util;

public record MarginWriter
{
    public MarginWriter(int noOfSpaces)
    {
        Spaces = noOfSpaces.ToSpaces();
    }
    private string Spaces;
    public string Write(string str) => $"{Spaces}{str}";
    public string Unindented(string str) => str;

    public string this[string str] => Write(str);
    public string this[string str, bool indented] => indented ? Write(str) : Unindented(str);

    public void SetSpaces(int noOfSpaces)
    {
        Spaces = noOfSpaces.ToSpaces();
    }


}
