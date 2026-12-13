using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;
using Harbinger.SVG.Export.Model.Attributes;

namespace Harbinger.SVG.Export.Model.Elements;

public abstract record HarbingerSvgElementBaseEmo(AttCommon CommonAttributes, EmoElemCont Content)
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

    private string? _elementId = CommonAttributes.Id.ValueStringOpt.OptRef();
    public string ElementId => _elementId ??= ProduceElementId(_uniqueId);

    private EmoRef? _reference;
    public EmoRef Reference => _reference ??= new EmoRef(ElementId);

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

    protected abstract IEnumerable<Att> Attributes { get; }


    private string? _attributeString;
    private string AttributeString => _attributeString ??= ValuedAttributes
        .Select(_ => $"{_.Label}=\"{_.ValueString}\"")
        .MakeString(" ");

    private IReadOnlyCollection<Atv>? _valuedAttributes;
    public IReadOnlyCollection<Atv> ValuedAttributes => _valuedAttributes ??= Attributes
        .Pipe(elemsAtts => (
            NamesDefined: elemsAtts.Select(_ => _.Name.ToLower()).ToHashSet(),
            Valued: elemsAtts.WithValues()
        )).Pipe(pa => (
            ElemsAtts: pa.Valued,
            Commons: CommonAttributes.ValuedAttributes
                .WhereNot(att => pa.NamesDefined.Contains(att.Name.ToLower()))
        )).Pipe(pa => pa.ElemsAtts.Concat(pa.Commons)).ToReadOnly();



}
