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
    public UploadScreenComponent Session { get; set; }

    private readonly HarStrip Strip = HarbingerStripSmoExtensions.PlayStrip.ScaleToWidth(Width);


    private HarFram? _frame;
    private HarFram Frame => _frame ??= Strip.Frame;

    private int? _viewportMinX;
    private int ViewportMinX => _viewportMinX ??= Frame.MinX;
    private int? _viewportMinY;
    private int ViewportMinY => _viewportMinY ??= Frame.MinY;

    private int? _viewportMaxX;
    private int ViewportMaxX => _viewportMaxX ??= Frame.MaxX;
    private int? _viewportMaxY;
    private int ViewportMaxY => _viewportMaxY ??= (Frame.MaxY + 100);


    private string DrawStrip()
    {
        var sb = new StringBuilder();
        foreach (var (lnk, indx) in Strip.ZipWithIndex())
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
