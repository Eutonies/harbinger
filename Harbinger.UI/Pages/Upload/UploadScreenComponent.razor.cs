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
    private MarginWriter Write = new MarginWriter(NoOfMarginSpaces);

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
            var circleCommand = lnk.ToCircle(lnk.LED.Color, radius: 13);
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

    private MarkupString DrawZones() => Strip
        .Map(strip =>
        {
            var sb = new StringBuilder();
            sb.Append("\n");
            sb.AppendLine(Write["<g>"]);
            foreach(var lnk in strip)
            {
                var fram = lnk.Frame;
                Write.SetSpaces(NoOfMarginSpaces + 3);
                sb.AppendLine(Write[$"<path class=\"upload-screen-drawing-zone\" fill=\"{lnk.LED.Color.ToRGBString()}\" d=\""]);
                Write.SetSpaces(NoOfMarginSpaces + 6);
                sb.AppendLine(Write[fram.TopLeft.ToMoveCommand()]);
                sb.AppendLine(Write[fram.TopRight.ToLineCommand()]);
                sb.AppendLine(Write[fram.BottomRight.ToLineCommand()]);
                sb.AppendLine(Write[fram.BottomLeft.ToLineCommand()]);
                sb.AppendLine(Write[fram.TopLeft.ToLineCommand()]);
                sb.AppendLine(Write[$" Z\" uploadscreen><title>{fram.TopLeft} {fram.TopRight} {fram.BottomRight} {fram.BottomLeft}</title>"]);
                Write.SetSpaces(NoOfMarginSpaces + 3);
                sb.AppendLine(Write["</path>"]);
                Write.SetSpaces(NoOfMarginSpaces);
            }
            sb.AppendLine(Write["</g>"]);

            return sb.ToString();
        }).OrElse("")
        .Pipe(str => new MarkupString(str));



}
