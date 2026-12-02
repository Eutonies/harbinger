using Harbinger.Domain;
using Harbinger.Domain.Util;
using Harbinger.UI.Persistence.Strip;

namespace Harbinger.UI.Pages.Upload;

public partial class UploadPage
{

    private UploadSessionVmo? _session;
    private UploadSessionVmo Session => _session ??= new UploadSessionVmo(UiUpdateTask: () => InvokeAsync(StateHasChanged));


    protected override async Task OnParametersSetAsync()
    {
        var imageData = File.ReadAllBytes("c:/temp2/scuttlebutts/scutbut1.svg");
        Session.UpdateImageData(imageData);
        await Session.ReadFrameDataAndUpdate();
    }


}
