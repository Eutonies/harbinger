using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;
using Harbinger.SVG.Export.Model.Exporter;

namespace Harbinger.SVG.Export.Model;


public interface IHarbingerSvgElementAttributeEmo
{
    public string Name { get;  }
    public Option<string> ValueString { get;  }

    public bool DoRender { get;}

    string ElementText { get; }
}

public abstract record HarbingerSvgElementAttributeBaseEmo(string Name, bool DeleteOnNoneValue = true) : EmoAtt
{
    public abstract Option<string> ValueString { get; }
    public virtual bool DoRender => DeleteOnNoneValue && ValueString.IsNone;
    public virtual string ElementText => $"{Name}=\"{ValueString.OrElse("")}\"";
}

public abstract record HarbingerSvgElementAttributeEmo<T>(string Name, Option<T> ValueOption, bool DeleteOnNoneValue = true) : EmoAttBase(Name, DeleteOnNoneValue: DeleteOnNoneValue)
{
    protected abstract string Format(T value);
    public override Option<string> ValueString => ValueOption.Map(Format);
}
public record HarbingerSvgElementBoolAttributeEmo(string Name, Option<bool> BoolValue, bool DeleteOnNoneValue = true) :
    HarbingerSvgElementAttributeEmo<bool>(Name, ValueOption: BoolValue, DeleteOnNoneValue: DeleteOnNoneValue)
{
    protected override string Format(bool value) => value.ToString().ToLower();

}
public record HarbingerSvgElementStringAttributeEmo(string Name, Option<string> StringValue, bool DeleteOnNoneValue = true) :
    HarbingerSvgElementAttributeEmo<string>(Name, ValueOption: StringValue, DeleteOnNoneValue: DeleteOnNoneValue)
{
    protected override string Format(string value) => value;
}
public record HarbingerSvgElementIntegerAttributeEmo(string Name, Option<long> IntegerValue, bool DeleteOnNoneValue = true) :
    HarbingerSvgElementAttributeEmo<long>(Name, ValueOption: IntegerValue, DeleteOnNoneValue: DeleteOnNoneValue)
{
    protected override string Format(long value) => value.PcoFormat();
}
public record HarbingerSvgElementDecimalAttributeEmo(string Name, Option<decimal> DecimalValue, bool DeleteOnNoneValue = true) :
    HarbingerSvgElementAttributeEmo<decimal>(Name, ValueOption: DecimalValue, DeleteOnNoneValue: DeleteOnNoneValue)
{
    protected override string Format(decimal value) => value.PcoFormat();
}

public record HarbingerSvgElementStyleAttributeEmo(string Name, Option<EcoSpec> Style, bool DeleteOnNoneValue = true) : EmoAtt
{
    public Option<string> ValueString => Style.Map(_ => _.StyleString);

    public bool DoRender => true;

    public string ElementText => $"style=\"{ValueString.OrElse("")}\"";
}

