using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export.Model.Elements;

public union HarbingerSvgElementContentEmo(string, EmoElem[])
{

    public static EmoElemCont Of(string str) => str;
    public static EmoElemCont Of(EmoElem[] childs) => childs;

    public Option<string> StringOpt => Value switch
    {
        string str => Option.Some(str),
        _ => Option.None<string>()
    };

    public Option<EmoElem[]> ChildrenOpt => Value switch
    {
        EmoElem[] chlds => Option.Some(chlds),
        _ => Option.None<EmoElem[]>()
    };


}
