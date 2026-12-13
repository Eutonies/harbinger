using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

using static System.Net.WebRequestMethods;

namespace Harbinger.SVG.Export.Model.Builder;

public record HarbingerSvgBuilderContext(
    Option<HarFont> FontFamily,
    Option<EcoFontSize> FontSize,
    Option<HarColor> FontColor,
    Option<HarColor> Stroke,
    Option<HarColor> Fill,
    Option<string> Id,
    Option<string> Class
    )
{
    public static readonly EmbContext Empty = new EmbContext();

    public HarbingerSvgBuilderContext (
        HarFont? fontFamily = null,
        EcoFontSize? fontSize = null,
        HarColor? fontColor = null,
        HarColor? stroke = null,
        HarColor? fill = null,
        string? id = null,
        string? classs = null
        ) : this(
            FontFamily: Option.From(fontFamily),
            FontSize: Option.From(fontSize),
            FontColor: Option.From(fontColor),
            Stroke: Option.From(stroke),
            Fill: Option.From(fill),
            Id: Option.From(id),
            Class: Option.From(classs)
            )
    { }

    public EmbContext With(EmbContext oth) => new EmbContext(
            FontFamily: oth.FontFamily.Or(FontFamily),
            FontSize: oth.FontSize.Or(FontSize),
            FontColor: oth.FontColor.Or(FontColor),
            Stroke: oth.Stroke.Or(Stroke),
            Fill: oth.Fill.Or(Fill),
            Id: oth.Id.Or(Id),
            Class: oth.Class.Or(Class)
        );

    public EmbContext With(
        HarFont? fontFamily = null,
        EcoFontSize? fontSize = null,
        HarColor? fontColor = null,
        HarColor? stroke = null,
        HarColor? fill = null,
        string? id = null,
        string? classs = null
        ) => new EmbContext(
            FontFamily: Option.From(fontFamily).Or(FontFamily),
            FontSize: Option.From(fontSize).Or(FontSize),
            FontColor: Option.From(fontColor).Or(FontColor),
            Stroke: Option.From(stroke).Or(Stroke),
            Fill: Option.From(fill).Or(Fill),
            Id: Option.From(id).Or(Id),
            Class: Option.From(classs).Or(Class)
            );

    private static AsyncLocal<EmbContext> _contextValue = new AsyncLocal<HarbingerSvgBuilderContext>() { Value = Empty };

    public static EmbContext Current
    {
        get => _contextValue.Value ?? Empty;
        set => _contextValue.Value = value;
    }

    public static void Set(
        HarFont? fontFamily = null,
        EcoFontSize? fontSize = null,
        HarColor? fontColor = null,
        HarColor? stroke = null,
        HarColor? fill = null,
        string? id = null,
        string? classs = null
        )
    {
        Current = Current.With(
            fontFamily: fontFamily,
            fontSize: fontSize,
            fontColor: fontColor,
            stroke: stroke,
            fill: fill,
            id: id,
            classs: classs
            );

    }


}
