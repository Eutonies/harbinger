using System.Runtime.InteropServices;
using System.Text;

using Harbinger.Domain.Fonts;
using Harbinger.Domain.Model;
using Harbinger.Domain.Util;
using Harbinger.UI.Persistence.Strip;
using Harbinger.UI.Util;

using Microsoft.AspNetCore.Components;

using SixLabors.Fonts;

namespace Harbinger.UI.Pages.Upload;

public partial class UploadTextGenComponent
{
    private const string DefaultFontFamily = "Bodoni";

    [Inject]
    public IHarbingerFontProvider FontProvider { get; set; }

    [CascadingParameter]
    public UploadSessionVmo Session { get; set; }

    private const string InputClassBase = "upload-text-gen-input";
    private static readonly string InputGroupClassBase = InputClassBase.CssConcat("grp");
    private static readonly string InputLabelClassBase = InputClassBase.CssConcat("label");
    private string InputClass(string inputName) => InputClassBase.CssSplitPer(inputName);
    private string InputGrpClass(string inputName) => InputGroupClassBase.CssSplitPer(inputName);
    private string InputLabelClass(string inputName) => InputLabelClassBase.CssSplitPer(inputName);


    private Task UpdateUIAsync() => InvokeAsync(StateHasChanged);
    private void UpdateUI() => _ = UpdateUIAsync();
    private Task UpdateUIPageAsync() => Session.UpdateUiAsync();
    private void UpdateUIPage() => _ = Session.UpdateUiAsync();




    protected override void OnParametersSet()
    {
    }




}
