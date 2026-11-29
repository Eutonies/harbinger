using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.Domain.Model;

public record HarbingerColoredStrip(IReadOnlyCollection<HarStripColLnk> LEDs) : IEnumerable<HarStripColLnk>
{
    public IEnumerator<HarStripColLnk> GetEnumerator() => LEDs.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }


}

public record HarbingerColoredStripLink(HarLEDCol LED, int Index);