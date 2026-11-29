using Harbinger.Domain.Util;
using Harbinger.UI.Util;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;

namespace Harbinger.UI.Components;

public partial class HarbingerFileDropComponent : IAsyncDisposable
{

    [Inject]
    public IJSRuntime JsRuntime { get; set; }

    [Parameter]
    public Action<(string FileName, byte[] Data)>? OnChange { get; set; }

    private ElementReference _dropZoneElement;
    private InputFile _inputFile;

    private Option<UploadedFile> _uploadedFile = Option.None<UploadedFile>();
    private Option<IJSObjectReference> _jsModule = Option.None<IJSObjectReference>();
    private Option<IJSObjectReference> _jsReference = Option.None<IJSObjectReference>();
    private const string JsFilePath = $"./{HarbingerUIConstants.JsFolder}/HarbingerFileDrop.js";

    public Option<(string FileName, byte[] Data)> UploadedData => _uploadedFile.MapVal(_ => (_.Name, _.Data));

    private async Task OnFileChange(InputFileChangeEventArgs ev)
    {
        var fil = ev.File;
        var fileName = fil.Name;
        var data = await fil.ReadBytesAsync();
        _uploadedFile = Option.Some(new UploadedFile(fileName, data));
        foreach (var pa in UploadedData)
            if (OnChange != null)
                OnChange(pa);
        await InvokeAsync(StateHasChanged);
    }


    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (_jsReference.IsNone && _inputFile != null)
        {
            var module = await JsRuntime.InvokeAsync<IJSObjectReference>("import", JsFilePath);
            _jsModule = Option.Some(module);
            var reference = await module.InvokeAsync<IJSObjectReference>("initializeFileDropZone", _dropZoneElement, _inputFile.Element);
            _jsReference = Option.Some(reference);
            await InvokeAsync(StateHasChanged);
        }
    }

    public async ValueTask DisposeAsync()
    {
        foreach (var re in _jsReference)
        {
            try
            {
                await re.InvokeVoidAsync("dispose");
                await re.DisposeAsync();
            }
            catch (Exception) { }
        }
        foreach (var mo in _jsModule)
        {
            try
            {
                await mo.DisposeAsync();
            }
            catch (Exception) { }
        }

    }


    private record UploadedFile(string Name, byte[] Data);

}
