using System;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.SVG.Export.Model.Css;

public enum HarbingerCssUnitTypeEmo
{
    Pixel = 10,
    Percentage = 40,
    ViewHeight = 70,
    ViewWidth = 90,
    ParentFontSize = 160,
    RootParentFontSize = 180


}


public static class HarbingerCssUnitTypeEmoExtensions
{
    extension(HarbingerCssUnitTypeEmo typ)
    {
        public string CssString => typ switch
        {
            HarbingerCssUnitTypeEmo.Pixel => "px",
            HarbingerCssUnitTypeEmo.Percentage => "%",
            HarbingerCssUnitTypeEmo.ViewWidth => "vw",
            HarbingerCssUnitTypeEmo.ViewHeight => "vh",
            HarbingerCssUnitTypeEmo.ParentFontSize => "em",
            HarbingerCssUnitTypeEmo.RootParentFontSize => "rem",
            _ => throw new ArgumentOutOfRangeException($"{typ}[{(int)typ}]")
        };
    }
}