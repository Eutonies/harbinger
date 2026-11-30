using System.Text;

using Harbinger.Domain.Model;
using Harbinger.Domain.Util;
using Harbinger.UI.Persistence.Strip;
using Harbinger.UI.Util;

using Microsoft.AspNetCore.Components;

namespace Harbinger.UI.Pages.Upload;

public partial class UploadScreenComponent
{
    private const int Width = 700;
    private const int NoOfMarginSpaces = 17;
    private static readonly string MarginSpaces = NoOfMarginSpaces.ToSpaces();

    [CascadingParameter]
    public UploadSessionVmo Session { get; set; }

    private Option<HarStripCol> Strip => Session.ColoredStrip;

    private Option<HarFram> Frame => Strip
        .Map(_ => _.Frame().Deform(addToMaxY: 100));


    private MarkupString DrawDots()
    {
        var stripOpt = Strip;
        if (stripOpt.IsNone)
            return new MarkupString("");
        var strip = stripOpt.Get;
        var sb = new StringBuilder();
        
        foreach(var lnk in strip)
        {
            var circleCommand = lnk.ToCircle(lnk.LED.Color, radius: 3);
            sb.AppendLine($"{MarginSpaces}{circleCommand}");
        }
        return new MarkupString(sb.ToString());
    }



    private string DrawStrip()
    {
        var sb = new StringBuilder();
        var stripOpt = Strip;
        if (stripOpt.IsNone)
            return "";
        var strip = stripOpt.Get;
        foreach (var (lnk, indx) in strip.OrderBy(_ => _.Index).ZipWithIndex())
        {
            if (indx == 0)
                sb.Append(lnk.ToMoveCommand());
            else
                sb.Append($"\n{MarginSpaces}{lnk.ToLineCommand()}");
        }
        //sb.Append(" Z");
        return sb.ToString();

    }



}
