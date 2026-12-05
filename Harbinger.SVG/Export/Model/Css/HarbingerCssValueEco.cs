using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Harbinger.SVG.Export.Model.Css;

public abstract record HarbingerCssValueEco()
{
    public abstract string CssString { get; }
}

public record HarbingerCssUnitValueEmo(HarbingerCssUnitTypeEco UnitType, decimal Quantity, bool IsInteger) : HarbingerCssValueEco()
{
    private static readonly CultureInfo EnUS = CultureInfo.GetCultureInfo("en-US");
    public string ValueString => IsInteger ? Quantity.ToString("F0") : Quantity.ToString("F4", EnUS);
    
    public override string CssString => $"{ValueString}{UnitType.CssString}";
}



