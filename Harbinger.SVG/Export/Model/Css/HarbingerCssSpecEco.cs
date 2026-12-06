using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export.Model.Css;

public record HarbingerCssSpecEco(
    Option<HarColor> Fill,
    Option<HarColor> Stroke
    )
{
    private string? _styleString;
    public string StyleString => _styleString ??= new List<(string Name, Option<string> Value)>
    {
        ("fill", Fill.Map(_ => _.ToString())),
        ("stroke", Stroke.Map(_ => _.ToString()))
    }.Select(_ => _.Value.Map(val => $"{_.Name}:{val};"))
     .WhereNotNone()
     .MakeString(" ");
}
