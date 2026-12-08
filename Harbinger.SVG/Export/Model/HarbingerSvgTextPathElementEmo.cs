using System;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.SVG.Export.Model;

public record HarbingerSvgTextPathElementEmo(
    string Text,
    EmoTextPathPath Path
    )
{


}

public union HarbingerSvgTextPathPathEmo(EmoPath, EmoRefPath)
{

}

public record HarbingerSvgTextPathElementEmoBuilder(
    PcbStat PathBuilder
    );