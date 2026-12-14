using System;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.SVG.Export.Model.Css;

public enum HarbingerCssPositionEco
{
    Absolute = 10,
    Relative = 20,
    Static = 30,
    Fixed = 40,
    Sticky = 50

}

public static class HarbingerCssPositionEcoExtensions
{
    public static string ToCssString(this EcoPos pos) => pos.ToString().ToLower();
}
