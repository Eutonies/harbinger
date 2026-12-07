using System.Text;

using Harbinger.Domain.Model;
using Harbinger.Domain.Util;
using Harbinger.UI.Persistence.Strip;
using Harbinger.UI.Util;

using Microsoft.AspNetCore.Components;

using SixLabors.Fonts;

namespace Harbinger.UI.Pages.Upload;

public partial class UploadTextGenComponent
{
    private const string InputClassBase = "upload-text-gen-input";
    private static readonly string InputGroupClassBase = InputClassBase.CssConcat("grp");
    private static readonly string InputLabelClassBase = InputClassBase.CssConcat("label");
    private string InputClass(string inputName) => InputClassBase.CssSplitPer(inputName);
    private string InputGrpClass(string inputName) => InputGroupClassBase.CssSplitPer(inputName);
    private string InputLabelClass(string inputName) => InputLabelClassBase.CssSplitPer(inputName);

    private string SvgText
    {
        get => field;
        set
        {
            field = value;
        }
    }

    private string FontFamily
    {
        get => field;
        set
        {
            field = value;
        }
    }


    private AvailFont[]? _availableFonts;
    private AvailFont[] AvailableFonts => _availableFonts ??= SystemFonts.Families
        .Select(_ => new AvailFont(Name: _.Name, Id: _.Name.ToLower().Trim()))
        .DistinctBy(_ => _.Id)
        .OrderBy(_ => _.Name)
        .ToArray();



    private record AvailFont(string Name, string Id);

}
