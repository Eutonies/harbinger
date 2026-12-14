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

    protected abstract string ElementName { get; }
    protected abstract IEnumerable<Att> Attributes { get; }

    public abstract IReadOnlySet<EmcField> SnapshotContextFields { get; }

    private IReadOnlyCollection<Atv> _contextAttributes = [];
    private AttCommon _contextOverwrittenCommonAttributes = CommonAttributes;
    public void AddContextAttributes(IEnumerable<Atv> attributes)
    {
        var (commons, notCommons) = attributes.Partition(_ => _.IsCommon());
        foreach (var att in commons)
            _contextOverwrittenCommonAttributes = _contextOverwrittenCommonAttributes.With(att);
        if (notCommons.Empty())
            return;
        var namKeys = notCommons
            .Select(_ => _.Name.KeyIt())
            .ToHashSet();
        _contextAttributes = _contextAttributes
            .Where(_ => !namKeys.Contains(_.Name.KeyIt()))
            .Concat(notCommons)
            .ToReadOnly();
    }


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


    protected virtual string ElementStartTag => $"<{ElementName} {AttributeString}>";
    protected virtual string ElementEndTag => $"</{ElementName}>";



    private string? _attributeString;
    private string AttributeString => _attributeString ??= ValuedAttributes
        .Select(_ => $"{_.Label}=\"{_.ValueString}\"")
        .MakeString(" ");

    private IReadOnlyCollection<Atv>? _valuedAttributes;
    public IReadOnlyCollection<Atv> ValuedAttributes => _valuedAttributes ??= _contextAttributes
        .Pipe(atts => (ContextAtts: atts, NamKeys: atts.Select(_ => _.Name.KeyIt()).ToHashSet()))
        .Pipe(pa => Attributes
            .Pipe(elemsAtts => (
                NamesDefined: elemsAtts.Select(_ => _.Name.ToLower()).ToHashSet(),
                Valued: elemsAtts.WhereNot(_ => pa.NamKeys.Contains(_.Name.KeyIt())).WithValues().Concat(pa.ContextAtts).ToReadOnly())
            )).Pipe(pa => (
                ElemsAtts: pa.Valued,
                Commons: _contextOverwrittenCommonAttributes.ValuedAttributes
                    .WhereNot(att => pa.NamesDefined.Contains(att.Name.ToLower()))
            )).Pipe(pa => pa.ElemsAtts.Concat(pa.Commons)).ToReadOnly();



}
