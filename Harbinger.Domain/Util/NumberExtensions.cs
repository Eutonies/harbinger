using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Harbinger.Domain.Util;

public static class NumberExtensions
{

    extension(decimal dec)
    {
        public int ToInt() => Convert.ToInt32(Math.Round(dec));
        public uint ToUInt() => Convert.ToUInt32(Math.Round(dec));
        public double ToDouble() => Convert.ToDouble(dec);
        public ushort ToUShort() => Convert.ToUInt16(dec);

        public decimal Sqrt() => dec.ToDouble().Sqrt().ToDecimal();

        public decimal Pow2() => dec * dec;

        public decimal Pow(int power) => power.CipeVal(i => i != 2)?
            .Pipe(i => Math.Pow(dec.ToDouble(), i).ToDecimal()) ??
            dec.Pow2();

        public long ToLong() => Convert.ToInt64(dec);
    }

    extension(double d)
    {
        public decimal ToDecimal()
        {
            try
            {
                return Convert.ToDecimal(d);
            }
            catch(Exception)
            {
                Console.WriteLine($"Motherfudging crazy double: {d.ToString("N10")}");
                throw;
            }
        }
        public double Sqrt() => Math.Sqrt(d);
        public double Pow2() => d * d;
    }

    extension(int i)
    {
        public decimal ToDecimal() => i;

        public int DivideByWithDecimals(int other) => (i.ToDecimal() / (other.ToDecimal())).ToInt();

        public int MultiplyAndConvert(decimal other) => (i.ToDecimal() * other).ToInt();
        public int Pow2() => i * i;

    }

    extension(long i)
    {
        public decimal ToDecimal() => i;

        public long DivideByWithDecimals(int other) => (i.ToDecimal() / (other.ToDecimal())).ToInt();

        public long MultiplyAndConvert(decimal other) => (i.ToDecimal() * other).ToInt();
        public long Pow2() => i * i;

    }


    extension(uint i)
    {
        public decimal ToDecimal() => i;

        public uint DivideByWithDecimals(uint other) => (i.ToDecimal() / (other.ToDecimal())).ToUInt();

        public uint MultiplyAndConvert(decimal other) => (i.ToDecimal() * other).ToUInt();
        public uint Pow2() => i * i;

    }

    private const ulong ByteMask = 0b00000000_11111111;
    extension(ushort i)
    {
        public decimal ToDecimal() => i;

        public ushort DivideByWithDecimals(ushort other) => (i.ToDecimal() / (other.ToDecimal())).ToUShort();

        public ushort MultiplyAndConvert(decimal other) => (i.ToDecimal() * other).ToUShort();
        public ushort Pow2() => Convert.ToUInt16(i * i);

        public string HexString => i.ToString("X");

    }



    extension<T>(IEnumerable<T> inp)
    {
        public int AvgWithDecimals(Func<T, int> extractor) => inp
            .Select(extractor)
            .Pipe(coll => coll.Sum().DivideByWithDecimals(coll.Count()));
    }
    extension(IEnumerable<int> inp)
    {
        public int AvgWithDecimals() => inp
            .Pipe(coll => coll.Sum().DivideByWithDecimals(coll.Count()));
    }

}
