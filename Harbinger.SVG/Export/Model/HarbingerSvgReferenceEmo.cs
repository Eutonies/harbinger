using System;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.SVG.Export.Model;

public record HarbingerSvgReferenceEmo(string ReferenceId)
{
    private readonly string _attrString = ReferenceId.StartsWith("#") ? ReferenceId : $"#{ReferenceId}";
    public string AttributeString => _attrString;

}
