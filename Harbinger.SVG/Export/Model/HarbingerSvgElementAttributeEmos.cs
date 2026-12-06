using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;
using Harbinger.SVG.Export.Model.Exporter;

namespace Harbinger.SVG.Export.Model;


public static class HarbingerSvgElementAttributeEmos
{
    




}


public record HarbingerSvgElementCoreAttributesEmo(
    EmoAttBool Autofocus,
    EmoAttString Class,
    EmoAttString Id,
    EmoAttString Language,
    EmoAttStyle Style,
    EmoAttInt Tabindex
    ) : IEnumerable<EmoAtt>
{
    private readonly IReadOnlyCollection<EmoAtt> _allAttributes = [
        Autofocus,
        Class,
        Id,
        Language,
        Style,
        Tabindex
        ];

    public IEnumerator<EmoAtt> GetEnumerator() => _allAttributes.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

}