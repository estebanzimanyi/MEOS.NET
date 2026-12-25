#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>Set of disjoint spans.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class SpanSet : Collection
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal SpanSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public bool Adjacent(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.AdjacentSpansetSpan(this.Ptr, s.Ptr);
        }

        public bool Adjacent(SpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.AdjacentSpansetSpanset(this.Ptr, ss2.Ptr);
        }

        public byte[]? AsBinary(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.SpansetAsWkb(this.Ptr, variant, _size_out);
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

            return Meos.SpansetAsHexwkb(this.Ptr, variant);
        }

        public string AsText(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.SpansetOut(this.Ptr, maxdd);
        }

        public int Cmp(SpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.SpansetCmp(this.Ptr, ss2.Ptr);
        }

        public bool Contained(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedSpansetSpan(this.Ptr, s.Ptr);
        }

        public bool Contained(SpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.ContainedSpansetSpanset(this.Ptr, ss2.Ptr);
        }

        public bool Contains(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainsSpansetSpan(this.Ptr, s.Ptr);
        }

        public bool Contains(SpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.ContainsSpansetSpanset(this.Ptr, ss2.Ptr);
        }

        public SpanSet? Copy()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.SpansetCopy(this.Ptr));
        }

        public Span? EndSpan()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.SpansetEndSpan(this.Ptr));
        }

        public bool Eq(SpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.SpansetEq(this.Ptr, ss2.Ptr);
        }

        public bool Ge(SpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.SpansetGe(this.Ptr, ss2.Ptr);
        }

        public bool Gt(SpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.SpansetGt(this.Ptr, ss2.Ptr);
        }

        public uint Hash()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.SpansetHash(this.Ptr);
        }

        public ulong HashExtended(ulong seed)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.SpansetHashExtended(this.Ptr, seed);
        }

        public SpanSet? Intersection(Set set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpansetSet(this.Ptr, set.Ptr));
        }

        public SpanSet? Intersection(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpansetSpan(this.Ptr, s.Ptr));
        }

        public SpanSet? Intersection(SpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpansetSpanset(this.Ptr, ss2.Ptr));
        }

        public bool Le(SpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.SpansetLe(this.Ptr, ss2.Ptr);
        }

        public bool Left(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.LeftSpansetSpan(this.Ptr, s.Ptr);
        }

        public bool Left(SpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.LeftSpansetSpanset(this.Ptr, ss2.Ptr);
        }

        public bool LowerInc()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.SpansetLowerInc(this.Ptr);
        }

        public bool Lt(SpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.SpansetLt(this.Ptr, ss2.Ptr);
        }

        public int MemSize()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.SpansetMemSize(this.Ptr);
        }

        public Span?[] MergeEachNSpans(int elems_per_span)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanBlock(Meos.SpansetMergeEachNSpans(this.Ptr, elems_per_span));
        }

        public Span?[] MergeNSpans(int span_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanBlock(Meos.SpansetMergeNSpans(this.Ptr, span_count));
        }

        public Span?[] MergeQuerySpans(Span query)
        {
            using var _held = MEOSHold.Of(this, query);

            return MEOSFactory.WrapSpanBlock(Meos.SpansetMergeQuerySpans(this.Ptr, query.Ptr));
        }

        public SpanSet? Minus(Set set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpansetSet(this.Ptr, set.Ptr));
        }

        public SpanSet? Minus(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpansetSpan(this.Ptr, s.Ptr));
        }

        public SpanSet? Minus(SpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpansetSpanset(this.Ptr, ss2.Ptr));
        }

        public bool Ne(SpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.SpansetNe(this.Ptr, ss2.Ptr);
        }

        public int NumSpans()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.SpansetNumSpans(this.Ptr);
        }

        public bool Overlaps(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverlapsSpansetSpan(this.Ptr, s.Ptr);
        }

        public bool Overlaps(SpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.OverlapsSpansetSpanset(this.Ptr, ss2.Ptr);
        }

        public bool Overleft(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverleftSpansetSpan(this.Ptr, s.Ptr);
        }

        public bool Overleft(SpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.OverleftSpansetSpanset(this.Ptr, ss2.Ptr);
        }

        public bool Overright(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverrightSpansetSpan(this.Ptr, s.Ptr);
        }

        public bool Overright(SpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.OverrightSpansetSpanset(this.Ptr, ss2.Ptr);
        }

        public bool Right(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.RightSpansetSpan(this.Ptr, s.Ptr);
        }

        public bool Right(SpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.RightSpansetSpanset(this.Ptr, ss2.Ptr);
        }

        public byte[]? Sortkey()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.SpansetSortkey(this.Ptr, _size);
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

        public Span? Span()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.SpansetSpan(this.Ptr));
        }

        public Span? SpanN(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.SpansetSpanN(this.Ptr, i));
        }

        public Span?[] Spanarr()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanArray(Meos.SpansetSpanarr(this.Ptr));
        }

        public Span?[] Spans()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanBlock(Meos.SpansetSpans(this.Ptr));
        }

        public Span?[] SplitEachNSpans(int elems_per_span)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanBlock(Meos.SpansetSplitEachNSpans(this.Ptr, elems_per_span));
        }

        public Span?[] SplitNSpans(int span_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanBlock(Meos.SpansetSplitNSpans(this.Ptr, span_count));
        }

        public Span? StartSpan()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.SpansetStartSpan(this.Ptr));
        }

        public TBox? ToTbox()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTBox(Meos.SpansetToTbox(this.Ptr));
        }

        public SpanSet? Union(Set set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpansetSet(this.Ptr, set.Ptr));
        }

        public SpanSet? Union(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpansetSpan(this.Ptr, s.Ptr));
        }

        public SpanSet? Union(SpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpansetSpanset(this.Ptr, ss2.Ptr));
        }

        public bool UpperInc()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.SpansetUpperInc(this.Ptr);
        }

        public static SpanSet? FromBinary(byte[] wkb)
        {
            GCHandle _wkb = GCHandle.Alloc(wkb, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapSpanSet(Meos.SpansetFromWkb(_wkb.AddrOfPinnedObject(), (ulong) wkb.Length));
            }
            finally
            {
                _wkb.Free();
            }
        }

        public static SpanSet? FromHexWKB(string hexwkb)
            => MEOSFactory.WrapSpanSet(Meos.SpansetFromHexwkb(hexwkb));

        public static SpanSet? Make(Span[] spans)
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
                return MEOSFactory.WrapSpanSet(Meos.SpansetMake(_spans, spans.Length));
            }
            finally
            {
                Marshal.FreeHGlobal(_spans);
            }
        }

        public static SpanSet? SpansetUnionAgg(SpanSet[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.SpansetUnionTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapSpanSet(Meos.SpansetUnionFinalfn(_state));
        }

        public static Temporal? TCount(SpanSet[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TstzspansetTcountTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

    }
}
