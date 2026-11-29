using Harbinger.Domain.Util;
using Harbinger.Domain.Model;
using Harbinger.Domain.Generation;

namespace Harbinger.UI.Pages.Frame;

public partial record FrameSessionVmo
{
    private bool _showLEDCorrdinates = false;
    public bool ShowLEDCoordinates
    {
        get => _showLEDCorrdinates;
        set => UpdateShowBool(value, ref _showLEDCorrdinates, () => _showCoordinateTexts = false);
    }

    public bool ShowCoordinateTextsIsDisabled => !_showLEDCorrdinates;
    public string? ShowCoordinateTextsDisabledAttr => DisabledAttrWith(() => !ShowCoordinateTextsIsDisabled);
    private bool _showCoordinateTexts = false;
    public bool ShowCoordinateTexts
    {
        get => _showLEDCorrdinates && _showCoordinateTexts;
        set => UpdateShowBool(value, ref _showCoordinateTexts);
    }
    private bool _showTurns = false;
    public bool ShowTurns
    {
        get => _showTurns;
        set => UpdateShowBool(value, ref _showTurns);
    }


    private void UpdateShowBool(bool newValue, ref bool oldValue, params IEnumerable<Action> extraActionsOnFalse)
    {
        if (newValue == oldValue)
            return;
        oldValue = newValue;
        if (newValue == false)
            foreach (var act in extraActionsOnFalse)
                act();
        UpdateUI();

    }


}
