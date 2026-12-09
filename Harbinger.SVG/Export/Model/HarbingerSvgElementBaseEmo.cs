using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export.Model;

public abstract record HarbingerSvgElementBaseEmo(Option<EcoSpec> Style, EmoElemCont Content)
{
    private static readonly object _idLock = new { };
    private static long _currentId = 0L;



    protected static long NextId()
    {
        lock (_idLock)
            return _currentId += 1;
    }

    private readonly long _uniqueId = NextId();
    public long UniqueId => _uniqueId;

    private string? _elementId;
    public string ElementId => _elementId ??= ProduceElementId(_uniqueId);

    protected virtual string ProduceElementId(long uniqueId) => $"harbinger-svg-{ElementName.ToLower()}-{uniqueId}";

    protected virtual void FillInSvgText(MargSB stringBuilder)
    {
        foreach(var childrens in Content.ChildrenOpt)
        {
            stringBuilder.AppendLine(ElementStartTag);
            foreach(var child in childrens)
                FillerUp(stringBuilder, child);
            stringBuilder.AppendLine(ElementEndTag);
            return;
        }
        foreach(var str in Content.StringOpt)
            stringBuilder.AppendLine($"{ElementStartTag}{str}{ElementEndTag}");
    }


    protected static void FillerUp(MargSB sb, EmoElem elem) => elem.FillInSvgText(sb.NextLevel()); 

    protected abstract string ElementName { get; }

    protected virtual string ElementStartTag => $"<{ElementName} {AttributeString}>";
    protected virtual string ElementEndTag => $"</{ElementName}>";

    protected abstract Atv[] Attributes { get; }

    private IEnumerable<Atv> AttributesToUse => Attributes.Concat(AttributesFromOptionals)
        .Pipe(atts => atts.Any(_ => _.Label.ToLower() == "id") ? atts : atts.Prepend(Atts.Id(ElementId)));

    private string AttributeString => AttributesToUse
        .Select(_ => $"{_.Label}=\"{_.ValueString}\"")
        .MakeString(" ");


    private Atv[]? _attributesFromOptionals;
    private Atv[] AttributesFromOptionals => _attributesFromOptionals ??= OptionalAttributes
        .Select(_ => _.Transpose())
        .WhereNotNone()
        .ToArray();

    protected virtual Att[] OptionalAttributes => [];

}
