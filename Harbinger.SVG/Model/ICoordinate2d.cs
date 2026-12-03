using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Harbinger.SVG.Model;

public interface ICoordinate2d<TNum> where TNum : INumber<TNum>
{
    public TNum X { get; }
    public TNum Y { get; }


}


