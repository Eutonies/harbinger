using Harbinger.Domain.Util;
using Harbinger.UI.Persistence.Strip;

namespace Harbinger.UI.Pages.Frame;

public partial class FramePage
{

    private FrameSessionVmo? _session;
    private FrameSessionVmo Session => _session ??= new FrameSessionVmo(UIUpdateTask: () => InvokeAsync(StateHasChanged));




    private HarLoc _selectedStartCorner = HarLoc.BottomLeftCorner;
    private long SelectedCornerId
    {
        get => (int)_selectedStartCorner;
        set
        {
            var converted = (HarLoc)(int)value;
            if (converted == _selectedStartCorner)
                return;
            _selectedStartCorner = converted;
        }
    }


    private static readonly StartCornerOption[] CornerOptions = [
        new StartCornerOption(HarLoc.BottomLeftCorner, "Bottom left"),
        new StartCornerOption(HarLoc.TopLeftCorner, "Top left")
     ];
    private record StartCornerOption(HarLoc Location, string Name)
    {
        public readonly long Id = (int)Location;
    }

    private string UpdateButtonClassAttr => (Session.UpdateButtonIsPushed, Session.IsDisabled) switch
    {
        (true, _) => "pushed",
        (_, true) => "disabled",
        _ => "pushable"
    };
    private string SaveButtonClassAttr => (Session.IsDisabled, Session.StripHasChanged) switch
    {
        (true, _) => "disabled",
        (_, Some<bool> opt) when opt.Value == true => "available",
        _ => "unavailable"
    };


    private string? ButtonDisabledAttr => Session.DisabledAttr;

    private void OnUpdateButtonClicked() => _ = Session.UpdateFrame();

    private void OnSaveButtonClicked() 
    {
        foreach(var pred in Session.StripHasChanged.Where(_ => _ == true))
            foreach(var strip in Session.Strip)
            {
                strip.SaveStrip();
            }

    }

}
