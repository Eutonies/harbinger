using System;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.Domain.Util;

public record struct HarbingerMarginWriter(int NoOfSpaces)
{
    public readonly string Margin = NoOfSpaces.ToSpaces();
    public string this[string str] => $"{Margin}{str}";

    public void WriteLine(StringBuilder sb, string str) => sb.AppendLine($"{this[str]}");

    public MargWriter NextLevel(int? increaseBy = null) => new MargWriter(NoOfSpaces: NoOfSpaces + (increaseBy ?? 2));

}
