namespace Harbinger.UI.Pages.Upload;

public record UploadSessionVmo(
    Func<Task> UiUpdateTask
    )
{
    public Task UpdateUiAsync() => UiUpdateTask();
    public void UpdateUi() => _ = UiUpdateTask();


}

