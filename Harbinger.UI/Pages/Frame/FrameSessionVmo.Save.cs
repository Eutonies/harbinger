using Harbinger.Domain.Util;
using Harbinger.Domain.Model;
using Harbinger.Domain.Generation;
using Harbinger.UI.Persistence.Strip;

namespace Harbinger.UI.Pages.Frame;

public partial record FrameSessionVmo
{
    public Option<int> ExistingDataFileHashCode => HarbingerStripSmoExtensions.SavedStripHash;
    public Option<int> CurrentStripHashCode => _generationInfo.MapVal(
        _ => _.FrameStripHash
        );

    public Option<bool> StripHasChanged => CurrentStripHashCode.MapVal(
        curHas => ExistingDataFileHashCode.MapVal(
            exiHash => curHas != exiHash
            ).OrElse(true)
        );

}
