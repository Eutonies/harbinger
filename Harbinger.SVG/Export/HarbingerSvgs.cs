using System;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.SVG.Export;

public static class HarbingerSvgs
{

    public static class TextPath
    {


    }
    public static class Path
    {
        public static PcbStat StartAt(EmoXY xy) => PcbStats.StartWith(new PcoMoveAbs(MoveTo: xy));

    }

}
