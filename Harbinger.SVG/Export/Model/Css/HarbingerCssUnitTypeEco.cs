using System;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.SVG.Export.Model.Css;

public enum HarbingerCssUnitTypeEco
{
    Pixel = 10,
    Point = 20,
    Percentage = 40,
    ViewHeight = 70,
    ViewWidth = 90,
    ParentFontSize = 160,
    RootParentFontSize = 180


}


public static class HarbingerCssUnitTypeEmoExtensions
{
    extension(HarbingerCssUnitTypeEco typ)
    {
        public string CssString => typ switch
        {
            HarbingerCssUnitTypeEco.Pixel => "px",
            HarbingerCssUnitTypeEco.Point => "pt",
            HarbingerCssUnitTypeEco.Percentage => "%",
            HarbingerCssUnitTypeEco.ViewWidth => "vw",
            HarbingerCssUnitTypeEco.ViewHeight => "vh",
            HarbingerCssUnitTypeEco.ParentFontSize => "em",
            HarbingerCssUnitTypeEco.RootParentFontSize => "rem",
            _ => throw new ArgumentOutOfRangeException($"{typ}[{(int)typ}]")
        };
    }
}