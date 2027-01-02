#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The statistics of an array of spans: the histograms of their bounds and of their lengths, from which the share of the spans that satisfy an operator is estimated. MEOS registers it in no enum, so it names no temptype.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class SpanStats : Value
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>span_stats_free</c> where none is given.</summary>
        internal SpanStats(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.SpanStatsFree(p))) { }

        public Span?[] Bounds()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanBlock(Meos.SpanStatsBounds(this.Ptr));
        }

        public void Free()
        {
            this.Dispose();
        }

        public double Joinsel(string oper, SpanStats stats2)
        {
            using var _held = MEOSHold.Of(this, stats2);

            return Meos.SpanStatsJoinsel(this.Ptr, Meos.MeosoperFromString(oper), stats2.Ptr);
        }

        public double[] Lengths()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.SpanStatsLengths(this.Ptr);
        }

        public double Sel(string oper, Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.SpanStatsSel(this.Ptr, Meos.MeosoperFromString(oper), s.Ptr);
        }

        public byte[]? Serialize()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.SpanStatsSerialize(this.Ptr, _size_out);
                if (_bytes == IntPtr.Zero)
                {
                    return null;
                }

                try
                {
                    byte[] _wkb = new byte[Marshal.ReadInt64(_size_out)];
                    Marshal.Copy(_bytes, _wkb, 0, _wkb.Length);
                    return _wkb;
                }
                finally
                {
                    MEOSHandle.FreeWithC(_bytes);
                }
            }
            finally
            {
                Marshal.FreeHGlobal(_size_out);
            }
        }

        public static SpanStats? Deserialize(byte[] bytes)
        {
            GCHandle _bytes = GCHandle.Alloc(bytes, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapSpanStats(Meos.SpanStatsDeserialize(_bytes.AddrOfPinnedObject(), (ulong) bytes.Length));
            }
            finally
            {
                _bytes.Free();
            }
        }

        public static SpanStats? Make(Span[] spans, int nbins)
        {
            using var _held = MEOSHold.Of([.. spans]);

            IntPtr _spans = Marshal.AllocHGlobal(24 * Math.Max(spans.Length, 1));
            byte[] _spansValue = new byte[24];
            for (int i = 0; i < spans.Length; i++)
            {
                Marshal.Copy(spans[i].Ptr, _spansValue, 0, 24);
                Marshal.Copy(_spansValue, 0, IntPtr.Add(_spans, i * 24), 24);
            }

            try
            {
                return MEOSFactory.WrapSpanStats(Meos.SpanStatsMake(_spans, spans.Length, nbins));
            }
            finally
            {
                Marshal.FreeHGlobal(_spans);
            }
        }

    }
}
