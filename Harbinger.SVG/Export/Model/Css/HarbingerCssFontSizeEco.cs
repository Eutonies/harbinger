using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.SVG.Export.Model.Exporter;

namespace Harbinger.SVG.Export.Model.Css;

public closed record HarbingerCssFontSizeEco(decimal Amount, EcoUnit Unit)
{
    private readonly string _cssVal = $"{Amount.PcoFormat()}{Unit.CssString}";
    public string AsCssValue =>_cssVal;

    private record Impl(decimal Amount, EcoUnit Unit) : EcoFontSize(Amount, Unit);

    public static EcoFontSize Px(decimal amount) => new Impl(amount, EcoUnit.Pixel);
    public static EcoFontSize Pt(decimal amount) => new Impl(amount, EcoUnit.Pixel);
    public static EcoFontSize Em(decimal amount) => new Impl(amount, EcoUnit.ParentFontSize);
    public static EcoFontSize Rem(decimal amount) => new Impl(amount, EcoUnit.RootParentFontSize);


}
