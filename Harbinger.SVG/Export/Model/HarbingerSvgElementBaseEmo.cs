using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export.Model;

public abstract record HarbingerSvgElementBaseEmo(Option<EcoSpec> Style)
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

    protected virtual string ProduceElementId(long uniqueId) => $"harbinger-svg-element-{uniqueId}";

    protected abstract void FillInSvgText(MargSB stringBuilder);


    protected static void FillerUp(MargSB sb, EmoElem elem) =>
        elem.FillInSvgText(sb.NextLevel());

    protected abstract string ElementName { get; }

    protected string ElementStartTag => $"<{ElementName}>";
    protected string ElementEndTag => $"</{ElementName}>";

    //protected string

}
