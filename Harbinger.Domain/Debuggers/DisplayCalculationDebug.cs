using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Model;
using Harbinger.Domain.Util;

namespace Harbinger.Domain.Debuggers;

public static class DisplayCalculationDebug
{

    public static void DebugPrintImageAndStripFacts(this HarStrip strip, HarIm image)
    {
        var stripImplicitExt = strip.ExtremesFromContained();
        var stripFrameExt = strip.Frame.Extremes();
        var imageExt = image.ExtremesFromContained();
        var (strImpLeftTop, strImpRightTop, strImpLeftBottom, strImpRightBottom) = stripImplicitExt
            .Pipe(ext => (ext.TopLeft, ext.TopRight, ext.BottomLeft, ext.BottomRight));
        var (strFramLeftTop, strFramRightTop, strFramLeftBottom, strFramRightBottom) = stripFrameExt
            .Pipe(ext => (ext.TopLeft, ext.TopRight, ext.BottomLeft, ext.BottomRight));
        var (imLeftTop, imRightTop, imLeftBottom, imRightBottom) = imageExt
            .Pipe(ext => (ext.TopLeft, ext.TopRight, ext.BottomLeft, ext.BottomRight));



        Console.WriteLine($"Strip extremes by contained: {strImpLeftTop} ------- {strImpRightTop}");
        Console.WriteLine($"                                  |                                   |       ");
        Console.WriteLine($"                             {strImpLeftBottom} ------- {strImpRightBottom}");

        Console.WriteLine($"Strip extremes by frame:      {strFramLeftTop} ------- {strFramRightTop}");
        Console.WriteLine($"                                  |                                   |       ");
        Console.WriteLine($"                             {strFramLeftBottom} ------- {strFramRightBottom}");

        Console.WriteLine($"Image extremes:              {imLeftTop} ------- {imRightTop}");
        Console.WriteLine($"                                  |                                   |       ");
        Console.WriteLine($"                             {imLeftBottom} ------- {imRightBottom}");


        var (impWidth, impHeight) = stripImplicitExt.Pipe(ext => (ext.WidthByExtremes, ext.HeightByExtremes));
        var (framWidth, framHeight) = stripFrameExt.Pipe(ext => (ext.WidthByExtremes, ext.HeightByExtremes));
        var (imWidth, imHeight) = imageExt.Pipe(ext => (ext.WidthByExtremes, ext.HeightByExtremes));
        Console.WriteLine($"Extremes measurements:");
        Console.WriteLine($"  Strip by implicit: width: {impWidth}, height: {impHeight}, area: {impWidth * impHeight}");
        Console.WriteLine($"  Strip by frame:    width: {framWidth}, height: {framHeight}, area: {framWidth * framHeight}");
        Console.WriteLine($"  Image:             width: {imWidth}, height: {imHeight}, area: {imWidth * imHeight}");


        var tessum = "";


    }

    public static bool DebugValidateSideUniformity(this ReachBox box, bool printTheWrongness = false)
    {
        var errors = new List<string>();
        var (leftSide, rightSide) = (box.BottomLeft - box.TopLeft, box.BottomRight - box.TopRight);
        var (top, bottom) = (box.TopRight - box.TopLeft, box.BottomRight - box.BottomLeft);
        if (leftSide.X != 0)
            errors.Add($"Left side is screwy! {leftSide.X}");
        if (rightSide.X != 0)
            errors.Add($"Right side is screwy! {rightSide.X}");
        if (top.Y != 0)
            errors.Add($"Top is screwy! {top.Y}");
        if (bottom.Y != 0)
            errors.Add($"Bottom is screwy! {bottom.Y}");
        if (leftSide.Y != rightSide.Y | leftSide.Y == 0)
            errors.Add($"Something wrong between left side and right side: left={leftSide.Y}, right={rightSide.Y}");
        if (top.X != bottom.X || top.X == 0)
            errors.Add($"Something wrong between top and bottom: top={top.X}, right={bottom.X}");

        if (errors.Count > int.MaxValue && printTheWrongness)
        {
            Console.WriteLine($"Issues found for reachbox:\n  {errors.MakeString("\n  ")}");
            Console.WriteLine($"Reach Box: tl({box.TopLeft}), tr({box.TopRight}), bl({box.BottomLeft}), br({box.BottomRight})\n");
            Console.WriteLine(box.ToString());
            var tessum = "";
        }

        return errors.Empty();
    }


}
