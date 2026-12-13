using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;
using Harbinger.SVG.Export.Model.Exporter;

namespace Harbinger.SVG.Export.Model.Attributes;


public static class HarbingerSvgElementAttributeEmos
{
    public static class Names
    {
        // Identification & identity
        public const string Id = "id";
        public const string Name = "name";
        public const string Class = "class";
        public const string Style = "style";
        public const string Reference = "href";


        // Coordinate-like
        public const string Width = "width";
        public const string Height = "height";
        public const string X = "x";
        public const string Y = "y";
        public const string ViewBox = "viewBox";

        // Type specifics
        public const string PathCommand = "d";

    }


    public static AtvBool Bool(string label, bool value) => new AtvBool(label, value);
    public static AtvInt Int(string label, long value) => new AtvInt(label, value);
    public static AtvDec Dec(string label, decimal value) => new AtvDec(label, value);
    public static AtvString String(string label, string value) => new AtvString(label, value);

    public static AttBool Bool(string label, Option<bool> value) => new AttBool(label, value);
    public static AttInt Int(string label, Option<long> value) => new AttInt(label, value);
    public static AttDec Dec(string label, Option<decimal> value) => new AttDec(label, value);
    public static AttString String(string label, Option<string> value) => new AttString(label, value);




    // Identification & identity
    public static AtvString Id(string value) => String(Names.Id, value);
    public static AttString Id(Option<string> value) => String(Names.Id, value);
    public static AtvString Class(string cls) => String(Names.Class, cls);
    public static AttString Class(Option<string> value) => String(Names.Id, value);
    public static AtvString Style(EcoSpec css) => String(Names.Style, css.StyleString);
    public static AttString Style(Option<EcoSpec> cssOpt) => cssOpt
        .Where(_ => _.HasValues)
        .Map(_ => _.StyleString)
        .Pipe(val => String(Names.Style, val));
    public static AtvString Reference(EmoRef reff) => String(Names.Reference, reff.AttributeString);
    public static AttString Reference(string referenceId) => Reference(new EmoRef(referenceId).AttributeString);
    public static AttString Reference(EmoElem elem) => Reference(elem.Reference);



    // Coordinate-like
    public static AtvInt Width(decimal width) => Int(Names.Width, width.ToLong());
    public static AttInt Width(Option<decimal> width) => Int(Names.Width, width.MapVal(_ => _.ToLong()));
    public static AttInt Width(Option<int> width) => Int(Names.Width, width.MapVal(_ => (long) _));
    public static AtvInt Height(decimal height) => Int(Names.Height, height.ToLong());
    public static AttInt Height(Option<decimal> height) => Int(Names.Height, height.MapVal(_ => _.ToLong()));
    public static AttInt Height(Option<int> height) => Int(Names.Height, height.MapVal(_ => (long)_));
    public static AtvDec X(EmoXY xy) => Dec(Names.X, xy.X);
    public static AtvDec Y(EmoXY xy) => Dec(Names.Y, xy.X);
    public static AtvString ViewBox(EmoVP vp) => String(Names.ViewBox, $"{vp.MinX} {vp.MinY} {vp.MaxX} {vp.MaxX}");

    // Type specifics
    public static AtvString PathCommand(string command) => String(Names.PathCommand, command);
    public static AtvString PathCommand(IPcbStatEnd state, string margin = "  ") => String(Names.PathCommand, state.CompleteCommandString(margin));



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