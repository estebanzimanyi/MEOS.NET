#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The BigIntSpanSet class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class BigIntSpanSet : SpanSet
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal BigIntSpanSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public bool Adjacent(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AdjacentSpansetBigint(this.Ptr, i);
        }

        public bool Adjacent(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.AdjacentSpansetSpan(this.Ptr, s.Ptr);
        }

        public bool Adjacent(BigIntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.AdjacentSpansetSpanset(this.Ptr, ss2.Ptr);
        }

        public Span?[] Bins(long vsize, long vorigin, bool border_inc)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanBlock(Meos.BigintspansetBins(this.Ptr, vsize, vorigin, border_inc));
        }

        public bool Contained(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedSpansetSpan(this.Ptr, s.Ptr);
        }

        public bool Contained(BigIntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.ContainedSpansetSpanset(this.Ptr, ss2.Ptr);
        }

        public bool Contains(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.ContainsSpansetBigint(this.Ptr, i);
        }

        public bool Contains(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainsSpansetSpan(this.Ptr, s.Ptr);
        }

        public bool Contains(BigIntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.ContainsSpansetSpanset(this.Ptr, ss2.Ptr);
        }

        public long Distance(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.DistanceBigintspansetBigintspan(this.Ptr, s.Ptr);
        }

        public long Distance(BigIntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.DistanceBigintspansetBigintspanset(this.Ptr, ss2.Ptr);
        }

        public long Distance(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.DistanceSpansetBigint(this.Ptr, i);
        }

        public SpanSet? Intersection(long i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpansetBigint(this.Ptr, i));
        }

        public SpanSet? Intersection(BigIntSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpansetSet(this.Ptr, set.Ptr));
        }

        public SpanSet? Intersection(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpansetSpan(this.Ptr, s.Ptr));
        }

        public SpanSet? Intersection(BigIntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpansetSpanset(this.Ptr, ss2.Ptr));
        }

        public bool Left(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.LeftSpansetBigint(this.Ptr, i);
        }

        public bool Left(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.LeftSpansetSpan(this.Ptr, s.Ptr);
        }

        public bool Left(BigIntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.LeftSpansetSpanset(this.Ptr, ss2.Ptr);
        }

        public long Lower()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.BigintspansetLower(this.Ptr);
        }

        public SpanSet? Minus(long i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpansetBigint(this.Ptr, i));
        }

        public SpanSet? Minus(BigIntSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpansetSet(this.Ptr, set.Ptr));
        }

        public SpanSet? Minus(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpansetSpan(this.Ptr, s.Ptr));
        }

        public SpanSet? Minus(BigIntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpansetSpanset(this.Ptr, ss2.Ptr));
        }

        public bool Overlaps(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverlapsSpansetSpan(this.Ptr, s.Ptr);
        }

        public bool Overlaps(BigIntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.OverlapsSpansetSpanset(this.Ptr, ss2.Ptr);
        }

        public bool Overleft(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverleftSpansetBigint(this.Ptr, i);
        }

        public bool Overleft(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverleftSpansetSpan(this.Ptr, s.Ptr);
        }

        public bool Overleft(BigIntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.OverleftSpansetSpanset(this.Ptr, ss2.Ptr);
        }

        public bool Overright(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverrightSpansetBigint(this.Ptr, i);
        }

        public bool Overright(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverrightSpansetSpan(this.Ptr, s.Ptr);
        }

        public bool Overright(BigIntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.OverrightSpansetSpanset(this.Ptr, ss2.Ptr);
        }

        public bool Right(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.RightSpansetBigint(this.Ptr, i);
        }

        public bool Right(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.RightSpansetSpan(this.Ptr, s.Ptr);
        }

        public bool Right(BigIntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.RightSpansetSpanset(this.Ptr, ss2.Ptr);
        }

        public SpanSet? Scale(long width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.BigintspansetScale(this.Ptr, width));
        }

        public SpanSet? Shift(long shift)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.BigintspansetShift(this.Ptr, shift));
        }

        public SpanSet? ShiftScale(long shift, long width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.BigintspansetShiftScale(this.Ptr, shift, width));
        }

        public SpanSet? Union(long i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpansetBigint(this.Ptr, i));
        }

        public SpanSet? Union(BigIntSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpansetSet(this.Ptr, set.Ptr));
        }

        public SpanSet? Union(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpansetSpan(this.Ptr, s.Ptr));
        }

        public SpanSet? Union(BigIntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpansetSpanset(this.Ptr, ss2.Ptr));
        }

        public long Upper()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.BigintspansetUpper(this.Ptr);
        }

        public long Width(bool boundspan)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.BigintspansetWidth(this.Ptr, boundspan);
        }

        public static SpanSet? FromBigint(long i)
            => MEOSFactory.WrapSpanSet(Meos.BigintToSpanset(i));

        public static SpanSet? FromText(string str)
            => MEOSFactory.WrapSpanSet(Meos.BigintspansetIn(str));

        public static SpanSet? Minus(long i, SpanSet ss)
        {
            using var _held = MEOSHold.Of(ss);

            return MEOSFactory.WrapSpanSet(Meos.MinusBigintSpanset(i, ss.Ptr));
        }

        public static bool Overleft(long i, SpanSet ss)
        {
            using var _held = MEOSHold.Of(ss);

            return Meos.OverleftBigintSpanset(i, ss.Ptr);
        }

        public static bool Overright(long i, SpanSet ss)
        {
            using var _held = MEOSHold.Of(ss);

            return Meos.OverrightBigintSpanset(i, ss.Ptr);
        }

    }
}
