using System;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.Domain.Model;

public interface IExtremed
{
    public int MinX { get; }
    public int MinY { get; }
    public int MaxX { get; }
    public int MaxY { get; }

}
