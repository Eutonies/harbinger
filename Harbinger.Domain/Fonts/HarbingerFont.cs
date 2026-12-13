using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.Domain.Fonts;

public record HarbingerFont(
    string Name
    )
{
    public readonly string Key = Name.ToLower().Trim();
    public readonly StringId Id = Name.ToLower().Trim()
        .ToStringId();

    public virtual bool Equals(HarbingerFont? othOpt) => Option.From(othOpt)
        .MapVal(oth => oth.Id == Id)
        .OrElse(false);

    public override int GetHashCode() => Id.GetHashCode();

    public string CssValue => $"{Name}";

}
