using Harbinger.Domain;
using Harbinger.Domain.Util;
using Harbinger.UI.Persistence.Strip;

using Microsoft.AspNetCore.Components;

namespace Harbinger.UI.Pages.Upload;

public partial class UploadPage
{
    [Inject]
    public IServiceScopeFactory ScopeFactory { get; set; }
    private UploadSessionVmo? _session;
    private UploadSessionVmo Session => _session ??= new UploadSessionVmo(UiUpdateTask: () => InvokeAsync(StateHasChanged), ScopeFactory: ScopeFactory);
    private UploadTextGenComponent? _textGen;
    private Option<MarkupString> RenderSvg => Session.RenderSvg;

    protected override async Task OnParametersSetAsync()
    {
        if(Session != null)
        {
            await Session.Init();
            var imageData = File.ReadAllBytes("c:/temp2/scuttlebutts/scutbut1.svg");
            Session.UpdateImageData(imageData);
            await Session.ReadFrameDataAndUpdate();

        }
    }


}
