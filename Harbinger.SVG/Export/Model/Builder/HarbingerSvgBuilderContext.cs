using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;
using Harbinger.SVG.Export.Model.Attributes;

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
    public static readonly Emc Empty = new Emc();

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
    public Emc Capture(ulong fieldSelections) => fieldSelections
        .ToContextFields()
        .Pipe(Capture);

    public Emc Capture(IEnumerable<EmcField> fields) => fields.ToHashSet()
        .Pipe(set => new Emc(
                fontFamily: FontFamily.Where(_ =>  fields.Contains(EmcField.FontFamily)).OptRef(),
                fontSize: FontSize.Where(_ => fields.Contains(EmcField.FontSize)).OptRef(),
                fontColor: FontColor.Where(_ => fields.Contains(EmcField.FontColor)).OptRef(),
                stroke: Stroke.Where(_ => fields.Contains(EmcField.Stroke)).OptRef(),
                fill: Fill.Where(_ => fields.Contains(EmcField.Fill)).OptRef(),
                id: Id.Where(_ => fields.Contains(EmcField.Id)).OptRef(),
                classs: Class.Where(_ => fields.Contains(EmcField.Class)).OptRef()
            )
        );

    public IReadOnlyCollection<Atv> AsValuedAttributes => new List<Att>
    {
        Atts.Style(EcoSpec.Of(fill: Fill.OptRef(), stroke: Stroke.OptRef(), fontFamily: FontFamily.OptRef(), fontSize: FontSize.OptRef(), fontColor: FontColor.OptRef())),
        Atts.Id(Id),
        Atts.Class(Class)
    }.WithValues();


    public Emc With(Emc oth) => new Emc(
            FontFamily: oth.FontFamily.Or(FontFamily),
            FontSize: oth.FontSize.Or(FontSize),
            FontColor: oth.FontColor.Or(FontColor),
            Stroke: oth.Stroke.Or(Stroke),
            Fill: oth.Fill.Or(Fill),
            Id: oth.Id.Or(Id),
            Class: oth.Class.Or(Class)
        );

    public Emc With(
        HarFont? fontFamily = null,
        EcoFontSize? fontSize = null,
        HarColor? fontColor = null,
        HarColor? stroke = null,
        HarColor? fill = null,
        string? id = null,
        string? classs = null
        ) => new Emc(
            FontFamily: Option.From(fontFamily).Or(FontFamily),
            FontSize: Option.From(fontSize).Or(FontSize),
            FontColor: Option.From(fontColor).Or(FontColor),
            Stroke: Option.From(stroke).Or(Stroke),
            Fill: Option.From(fill).Or(Fill),
            Id: Option.From(id).Or(Id),
            Class: Option.From(classs).Or(Class)
            );

    private static AsyncLocal<Emc> _contextValue = new AsyncLocal<HarbingerSvgBuilderContext>() { Value = Empty };

    public static Emc Current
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

public enum HarbingerSvgBuilderContextField : ulong
{
    FontFamily =        0b00000001,
    FontSize =          0b00000010,
    FontColor =         0b00000100,
    Stroke =            0b00001000,
    Fill =              0b00010000,
    Id =                0b00100000,
    Class =             0b01000000
}


public static class HarbingerSvgBuilderContextFields
{
    public const EmcField FontFamily = EmcField.FontFamily;
    public const EmcField FontSize = EmcField.FontSize;
    public const EmcField FontColor = EmcField.FontColor;
    public const EmcField Stroke = EmcField.Stroke;
    public const EmcField Fill = EmcField.Fill;
    public const EmcField Id = EmcField.Id;
    public const EmcField Class = EmcField.Class;

    public static readonly IReadOnlySet<EmcField> AllFields = Enum.GetValues<EmcField>().ToHashSet();
    public static readonly IReadOnlySet<EmcField> FontFields = new List<EmcField> { FontFamily, FontSize, FontColor }.ToHashSet();
    public static readonly IReadOnlySet<EmcField> DrawingFields = new List<EmcField> { Stroke, Fill }.ToHashSet();
    public static readonly IReadOnlySet<EmcField> IdentFields = new List<EmcField> { Id, Class }.ToHashSet();

    private static readonly IReadOnlyDictionary<ulong, EmcField> _longToFieldMap = Enum.GetValues<EmcField>()
        .Select(_ => (BitFlag: (ulong)_, Value: _))
        .ToDictionarySafe(_ => _.BitFlag, _ => _.Value);

    public static IReadOnlySet<EmcField> ToContextFields(this ulong bitFlags) => _longToFieldMap
        .Where(pa => (pa.Key & bitFlags) > 0)
        .Select(_ => _.Value)
        .ToHashSet();

    public static ulong ToBitFlags(this IEnumerable<EmcField> fields)
    {
        var returnee = (ulong)0L;
        foreach (var fld in fields)
            returnee |= (ulong)fld;
        return returnee;
    }


}

