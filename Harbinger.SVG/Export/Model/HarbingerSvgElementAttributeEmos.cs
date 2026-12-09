using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;
using Harbinger.SVG.Export.Model.Exporter;

namespace Harbinger.SVG.Export.Model;


public static class HarbingerSvgElementAttributeEmos
{
    public static AtvBool Bool(string label, bool value) => new AtvBool(label, value);
    public static AtvInt Int(string label, long value) => new AtvInt(label, value);
    public static AtvDec Dec(string label, decimal value) => new AtvDec(label, value);
    public static AtvString String(string label, string value) => new AtvString(label, value);

    public static AttBool Bool(string label, Option<bool> value) => new AttBool(label, value);
    public static AttInt Int(string label, Option<long> value) => new AttInt(label, value);
    public static AttDec Dec(string label, Option<decimal> value) => new AttDec(label, value);
    public static AttString String(string label, Option<string> value) => new AttString(label, value);


    public static AtvString Id(string value) => String("id", value);
    public static AtvDec X(EmoXY xy) => Dec("x", xy.X);
    public static AtvDec Y(EmoXY xy) => Dec("y", xy.X);
    public static AtvInt Width(decimal width) => Int("width", width.ToLong());
    public static AtvInt Height(decimal height) => Int("height", height.ToLong());
    public static AttInt Width(Option<decimal> width) => Int("width", width.MapVal(_ => _.ToLong()));
    public static AttInt Height(Option<decimal> height) => Int("height", height.MapVal(_ => _.ToLong()));


    public static AtvString ViewPort(EmoVP vp) => String("viewBox", $"{vp.MinX} {vp.MinY} {vp.MaxX} {vp.MaxX}");


}


public record HarbingerSvgElementCoreAttributesEmo(
    AttBool Autofocus,
    AttString Class,
    AttString Id,
    AttString Language,
    AttStyle Style,
    AttInt Tabindex
    ) : IEnumerable<Att>
{
    private readonly IReadOnlyCollection<Att> _allAttributes = new List<Att> {
        Autofocus,
        Class,
        Id,
        Language,
        Style,
        Tabindex
    }.Where(_ => _.ValueStringOpt.Any())
     .ToReadOnly();

    public IEnumerator<Att> GetEnumerator() => _allAttributes.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

}


public static class HarbingerSvgElementAttributeEmoExtensions
{
    public static IReadOnlyCollection<Atv> WithValues(this IEnumerable<Att> atts) => atts
        .Select(att => att.Transpose())
        .WhereNotNone();

}