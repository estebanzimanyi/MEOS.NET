#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>Contiguous range over an ordered base type.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class Span : Collection
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal Span(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public bool Adjacent(Span s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.AdjacentSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Adjacent(SpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.AdjacentSpanSpanset(this.Ptr, ss.Ptr);
        }

        public byte[]? AsBinary(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.SpanAsWkb(this.Ptr, variant, _size_out);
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

        public string AsHexWKB(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.SpanAsHexwkb(this.Ptr, variant);
        }

        public string AsText(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.SpanOut(this.Ptr, maxdd);
        }

        public int Cmp(Span s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.SpanCmp(this.Ptr, s2.Ptr);
        }

        public bool Contained(Span s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainedSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Contained(SpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.ContainedSpanSpanset(this.Ptr, ss.Ptr);
        }

        public bool Contains(Span s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainsSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Contains(SpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.ContainsSpanSpanset(this.Ptr, ss.Ptr);
        }

        public Span? Copy()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.SpanCopy(this.Ptr));
        }

        public bool Eq(Span s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.SpanEq(this.Ptr, s2.Ptr);
        }

        public bool Ge(Span s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.SpanGe(this.Ptr, s2.Ptr);
        }

        public bool Gt(Span s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.SpanGt(this.Ptr, s2.Ptr);
        }

        public uint Hash()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.SpanHash(this.Ptr);
        }

        public ulong HashExtended(ulong seed)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.SpanHashExtended(this.Ptr, seed);
        }

        public SpanSet? Intersection(Set set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpanSet(this.Ptr, set.Ptr));
        }

        public Span? Intersection(Span s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSpan(Meos.IntersectionSpanSpan(this.Ptr, s2.Ptr));
        }

        public SpanSet? Intersection(SpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpanSpanset(this.Ptr, ss.Ptr));
        }

        public bool Le(Span s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.SpanLe(this.Ptr, s2.Ptr);
        }

        public bool Left(Span s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.LeftSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Left(SpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.LeftSpanSpanset(this.Ptr, ss.Ptr);
        }

        public bool LowerInc()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.SpanLowerInc(this.Ptr);
        }

        public bool Lt(Span s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.SpanLt(this.Ptr, s2.Ptr);
        }

        public SpanSet? Minus(Set set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpanSet(this.Ptr, set.Ptr));
        }

        public SpanSet? Minus(Span s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpanSpan(this.Ptr, s2.Ptr));
        }

        public SpanSet? Minus(SpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpanSpanset(this.Ptr, ss.Ptr));
        }

        public bool Ne(Span s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.SpanNe(this.Ptr, s2.Ptr);
        }

        public bool Overlaps(Span s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverlapsSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Overlaps(SpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.OverlapsSpanSpanset(this.Ptr, ss.Ptr);
        }

        public bool Overleft(Span s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverleftSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Overleft(SpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.OverleftSpanSpanset(this.Ptr, ss.Ptr);
        }

        public bool Overright(Span s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverrightSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Overright(SpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.OverrightSpanSpanset(this.Ptr, ss.Ptr);
        }

        public bool Right(Span s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.RightSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Right(SpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.RightSpanSpanset(this.Ptr, ss.Ptr);
        }

        public bool Same(Span s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.SameSpanSpan(this.Ptr, s2.Ptr);
        }

        public byte[]? Sortkey()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.SpanSortkey(this.Ptr, _size);
                if (_bytes == IntPtr.Zero)
                {
                    return null;
                }

                try
                {
                    byte[] _wkb = new byte[Marshal.ReadInt64(_size)];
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
                Marshal.FreeHGlobal(_size);
            }
        }

        public SpanSet? ToSpanset()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.SpanToSpanset(this.Ptr));
        }

        public TBox? ToTbox()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTBox(Meos.SpanToTbox(this.Ptr));
        }

        public SpanSet? Union(Set set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpanSet(this.Ptr, set.Ptr));
        }

        public SpanSet? Union(Span s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpanSpan(this.Ptr, s2.Ptr));
        }

        public SpanSet? Union(SpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpanSpanset(this.Ptr, ss.Ptr));
        }

        public bool UpperInc()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.SpanUpperInc(this.Ptr);
        }

        public static Span? FromBinary(byte[] wkb)
        {
            GCHandle _wkb = GCHandle.Alloc(wkb, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapSpan(Meos.SpanFromWkb(_wkb.AddrOfPinnedObject(), (ulong) wkb.Length));
            }
            finally
            {
                _wkb.Free();
            }
        }

        public static Span? FromHexWKB(string hexwkb)
            => MEOSFactory.WrapSpan(Meos.SpanFromHexwkb(hexwkb));

        public static SpanStats? SpanStats(Span[] values, int nbins)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.SpanStatsTransfn(_state, _v.Ptr, nbins);
            }

            return MEOSFactory.WrapSpanStats(Meos.SpanStatsFinalfn(_state));
        }

        public static SpanSet? SpanUnionAgg(Span[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.SpanUnionTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapSpanSet(Meos.SpansetUnionFinalfn(_state));
        }

        public static Temporal? TCount(Span[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TstzspanTcountTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

    }
}
