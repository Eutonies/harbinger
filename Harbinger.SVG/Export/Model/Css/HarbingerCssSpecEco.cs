using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export.Model.Css;

public record HarbingerCssSpecEco(
    Option<HarColor> Fill,
    Option<HarColor> Stroke,
    Option<HarFont> FontFamily,
    Option<EcoFontSize> FontSize,
    Option<HarColor> FontColor
    )
{
    public static EcoSpec Of(
        HarColor? fill = null,
        HarColor? stroke = null,
        HarFont? fontFamily = null,
        EcoFontSize? fontSize = null,
        HarColor? fontColor = null
        ) => new EcoSpec(Fill: Option.From(fill), Stroke: Option.From(stroke), FontFamily: Option.From(fontFamily), FontSize: Option.From(fontSize), FontColor: Option.From(fontColor));

    public EcoSpec With(
        HarColor? fill = null,
        HarColor? stroke = null,
        HarFont? fontFamily = null,
        EcoFontSize? fontSize = null,
        HarColor? fontColor = null
        ) => new EcoSpec(
            Fill: Option.From(fill).Or(Fill),
            Stroke: Option.From(stroke).Or(Stroke),
            FontFamily: Option.From(fontFamily).Or(FontFamily),
            FontSize: Option.From(fontSize).Or(FontSize),
            FontColor: Option.From(fontColor).Or(FontColor)
        );

    private readonly bool _hasValues = Fill.Any() || Stroke.Any();
    public bool HasValues => _hasValues;

    private string? _styleString;
    public string StyleString => _styleString ??= new List<(string Name, Option<string> Value)>
    {
        ("fill", Fill.Map(_ => _.ToString())),
        ("stroke", Stroke.Map(_ => _.ToString())),
        ("font-family", FontFamily.Map(_ => _.CssValue)),
        ("font-size", FontSize.Map(_ => _.AsCssValue))
    }.Select(_ => _.Value.Map(val => $"{_.Name}:{val};"))
     .WhereNotNone()
     .MakeString(" ");
}
