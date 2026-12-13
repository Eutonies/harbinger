using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;
using Harbinger.SVG.Export.Model.Exporter;

namespace Harbinger.SVG.Export.Model.Attributes;


public interface IHarbingerSvgElementAttributeEmo
{
    public string Name { get;  }
    public Option<string> ValueStringOpt { get;  }

    public bool DoRender { get;}

    string Label { get; }

    Option<Atv> Transpose();

    Att Or(Att other);
    Att Or(Option<Atv> otherOpt);
}


public interface IHarbingerSvgElementAttributeEmo<T> : IHarbingerSvgElementAttributeEmo
{
    public Option<T> ValueOption { get; }
    Option<IHarbingerSvgElementValuedAttributeEmo<T>> Tvanspose();
}

public interface IHarbingerSvgElementValuedAttributeEmo : IHarbingerSvgElementAttributeEmo
{
    public string ValueString { get; }
}
public interface IHarbingerSvgElementValuedAttributeEmo<T> : IHarbingerSvgElementValuedAttributeEmo, IHarbingerSvgElementAttributeEmo<T>
{
    public T Value { get; }
}



public abstract record HarbingerSvgElementAttributeBaseEmo(string Name, bool DeleteOnNoneValue = true) : Att
{
    public abstract Option<string> ValueStringOpt { get; }
    public virtual bool DoRender => DeleteOnNoneValue && ValueStringOpt.IsNone;
    public virtual string Label => $"{Name}=\"{ValueStringOpt.OrElse("")}\"";

    public abstract Att Or(Att other);
    public abstract Att Or(Option<Atv> otherOpt);
    public abstract Option<Atv> Transpose();
}

public abstract record HarbingerSvgElementAttributeEmo<T>(string Name, Option<T> ValueOption, bool DeleteOnNoneValue = true) : AttBase(Name, DeleteOnNoneValue: DeleteOnNoneValue), IHarbingerSvgElementAttributeEmo<T>
{
    protected abstract string Format(T value);
    public abstract Option<IHarbingerSvgElementValuedAttributeEmo<T>> Tvanspose();

    public override Option<string> ValueStringOpt => ValueOption.Map(Format);

    public override Att Or(Att other) => ValueOption
        .Map(_ => this)
        .As<Att>()
        .OrElse(() => other);
    public override Att Or(Option<Atv> otherOpt) => otherOpt.Map(Or).OrElse(() => this);

}
public record HarbingerSvgElementBoolAttributeEmo(string Name, Option<bool> BoolOption, bool DeleteOnNoneValue = true) :
    HarbingerSvgElementAttributeEmo<bool>(Name, ValueOption: BoolOption, DeleteOnNoneValue: DeleteOnNoneValue)
{
    public override Option<Atv> Transpose() => Tvanspose()
        .As<Atv>();

    public override Option<IHarbingerSvgElementValuedAttributeEmo<bool>> Tvanspose() => BoolOption
        .Map(bo => new AtvBool(Name, bo) as IHarbingerSvgElementValuedAttributeEmo<bool>);

    protected override string Format(bool value) => value.ToString().ToLower();



}
public record HarbingerSvgElementBoolValuedAttributeEmo(string Name, bool BoolValue) :
    HarbingerSvgElementBoolAttributeEmo(Name, BoolOption: Option.Some(BoolValue), DeleteOnNoneValue: false), IHarbingerSvgElementValuedAttributeEmo<bool>
{
    public bool Value => BoolValue;

    private string? _valueString;
    public string ValueString => _valueString ??= Format(BoolValue);

    protected override string Format(bool value) => value.ToString().ToLower();

}

public record HarbingerSvgElementStringAttributeEmo(string Name, Option<string> StringOption, bool DeleteOnNoneValue = true) :
    HarbingerSvgElementAttributeEmo<string>(Name, ValueOption: StringOption, DeleteOnNoneValue: DeleteOnNoneValue)
{
    public override Option<Atv> Transpose() => Tvanspose()
        .As<Atv>();

    public override Option<IHarbingerSvgElementValuedAttributeEmo<string>> Tvanspose() => StringOption
        .Map(str => new AtvString(Name, str) as IHarbingerSvgElementValuedAttributeEmo<string>);

    protected override string Format(string value) => value;

}

public record HarbingerSvgElementStringValuedAttributeEmo(string Name, string StringValue) :
    HarbingerSvgElementStringAttributeEmo(Name, StringOption: Option.Some(StringValue), DeleteOnNoneValue: false), IHarbingerSvgElementValuedAttributeEmo<string>
{
    public string Value => StringValue;
    public string ValueString => StringValue;

    protected override string Format(string value) => value;
}


public record HarbingerSvgElementIntegerAttributeEmo(string Name, Option<long> IntegerOption, bool DeleteOnNoneValue = true) :
    HarbingerSvgElementAttributeEmo<long>(Name, ValueOption: IntegerOption, DeleteOnNoneValue: DeleteOnNoneValue)
{
    protected override string Format(long value) => value.PcoFormat();

    public override Option<Atv> Transpose() => Tvanspose()
        .As<Atv>();

    public override Option<IHarbingerSvgElementValuedAttributeEmo<long>> Tvanspose() => IntegerOption
        .Map(i => new AtvInt(Name, i) as IHarbingerSvgElementValuedAttributeEmo<long>);

}
public record HarbingerSvgElementIntegerValuedAttributeEmo(string Name, long IntegerValue) :
    HarbingerSvgElementIntegerAttributeEmo(Name, IntegerOption: Option.Some(IntegerValue), DeleteOnNoneValue: false), IHarbingerSvgElementValuedAttributeEmo<long>
{
    public long Value => IntegerValue;

    private string? _valuedString;
    public string ValueString => _valuedString ??= Format(IntegerValue);

    protected override string Format(long value) => value.PcoFormat();
}


public record HarbingerSvgElementDecimalAttributeEmo(string Name, Option<decimal> DecimalOption, bool DeleteOnNoneValue = true) :
    HarbingerSvgElementAttributeEmo<decimal>(Name, ValueOption: DecimalOption, DeleteOnNoneValue: DeleteOnNoneValue)
{
    protected override string Format(decimal value) => value.PcoFormat();

    public override Option<Atv> Transpose() => Tvanspose()
        .As<Atv>();

    public override Option<IHarbingerSvgElementValuedAttributeEmo<decimal>> Tvanspose() => DecimalOption
        .Map(dec => new AtvDec(Name, dec) as IHarbingerSvgElementValuedAttributeEmo<decimal>);

}

public record HarbingerSvgElementDecimalValuedAttributeEmo(string Name, decimal DecimalValue) :
    HarbingerSvgElementDecimalAttributeEmo(Name, DecimalOption: Option.Some(DecimalValue), DeleteOnNoneValue: false), IHarbingerSvgElementValuedAttributeEmo<decimal>
{
    public decimal Value => DecimalValue;

    private string? _valueString;
    public string ValueString => _valueString ??= Format(Value);

    protected override string Format(decimal value) => value.PcoFormat();
}



public record HarbingerSvgElementStyleAttributeEmo(string Name, Option<EcoSpec> StyleOption, bool DeleteOnNoneValue = true) : Att
{
    public Option<string> ValueStringOpt => StyleOption.Map(_ => _.StyleString);

    public bool DoRender => true;

    public string Label => $"style=\"{ValueStringOpt.OrElse("")}\"";

    public Att Or(Att other)
    {
        if(other is AttStyle styl)
        {
            foreach(var oys in styl.StyleOption)
            {
                foreach (var mys in StyleOption)
                {
                    var returnStyle = EcoSpec.Of(
                        fill: mys.Fill.Or(oys.Fill).OptRef(),
                        stroke: mys.Stroke.Or(oys.Stroke).OptRef()
                     );
                    var returnStyleOption = Option.From(returnStyle)
                        .Where(_ => _.HasValues);
                    return new AttStyle(Name: Name, StyleOption: returnStyleOption, DeleteOnNoneValue: DeleteOnNoneValue);
                }
                return styl;
            }
        }
        return this;
    }

    public Att Or(Option<Atv> otherOpt)
    {
        throw new NotImplementedException();
    }

    public Option<Atv> Transpose() => Tvanspose()
        .As<Atv>();

    public Option<IHarbingerSvgElementValuedAttributeEmo<EcoSpec>> Tvanspose() => StyleOption
        .Map(sy => new HarbingerSvgElementStyleValuedAttributeEmo(Name, sy) as IHarbingerSvgElementValuedAttributeEmo<EcoSpec>);

}

public record HarbingerSvgElementStyleValuedAttributeEmo(string Name, EcoSpec StyleValue) : 
    HarbingerSvgElementStyleAttributeEmo(Name, StyleOption: Option.Some(StyleValue), DeleteOnNoneValue : false), IHarbingerSvgElementValuedAttributeEmo<EcoSpec>
{

    public EcoSpec Value => StyleValue;

    private string? _valueString;
    public string ValueString => _valueString ??= StyleValue.StyleString;

    public Option<EcoSpec> ValueOption => Option.From(StyleValue);

}
