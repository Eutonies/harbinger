using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.SVG.Export.Model.Exporter;

namespace Harbinger.SVG.Export.Model.Css;

public closed record HarbingerCssLengthEco(decimal Amount, EcoUnit Unit)
{
    public static EcoLength Px(decimal amount) => new Impl(amount, EcoUnit.Pixel);
    public static EcoLength Percent(decimal amount) => new Impl(amount, EcoUnit.Percentage);
    public static EcoLength ViewWidth(decimal amount) => new Impl(amount, EcoUnit.ViewWidth);
    public static EcoLength ViewHeight(decimal amount) => new Impl(amount, EcoUnit.ViewHeight);
    private record Impl(decimal Amount, EcoUnit Unit) : EcoLength(Amount, Unit);

    public override string ToString() => $"{Amount.PcoFormat()}{Unit.CssString}";


}
