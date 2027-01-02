#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The BigIntSpan class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class BigIntSpan : Span
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal BigIntSpan(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public bool Adjacent(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AdjacentSpanBigint(this.Ptr, i);
        }

        public bool Adjacent(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AdjacentNumspanTbox(this.Ptr, bbox.Ptr);
        }

        public bool Adjacent(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentNumspanTnumber(this.Ptr, temp.Ptr);
        }

        public bool Adjacent(BigIntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.AdjacentSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Adjacent(BigIntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.AdjacentSpanSpanset(this.Ptr, ss.Ptr);
        }

        public Span?[] Bins(long vsize, long vorigin, bool border_inc)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanBlock(Meos.BigintspanBins(this.Ptr, vsize, vorigin, border_inc));
        }

        public bool Contained(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.ContainedNumspanTbox(this.Ptr, bbox.Ptr);
        }

        public bool Contained(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedNumspanTnumber(this.Ptr, temp.Ptr);
        }

        public bool Contained(BigIntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainedSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Contained(BigIntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.ContainedSpanSpanset(this.Ptr, ss.Ptr);
        }

        public bool Contains(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.ContainsSpanBigint(this.Ptr, i);
        }

        public bool Contains(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.ContainsNumspanTbox(this.Ptr, bbox.Ptr);
        }

        public bool Contains(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsNumspanTnumber(this.Ptr, temp.Ptr);
        }

        public bool Contains(BigIntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainsSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Contains(BigIntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.ContainsSpanSpanset(this.Ptr, ss.Ptr);
        }

        public long Distance(BigIntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.DistanceBigintspanBigintspan(this.Ptr, s2.Ptr);
        }

        public long Distance(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.DistanceSpanBigint(this.Ptr, i);
        }

        public Span? Expand(long value)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.BigintspanExpand(this.Ptr, value));
        }

        public Span? Intersection(long i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.IntersectionSpanBigint(this.Ptr, i));
        }

        public SpanSet? Intersection(BigIntSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpanSet(this.Ptr, set.Ptr));
        }

        public Span? Intersection(BigIntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSpan(Meos.IntersectionSpanSpan(this.Ptr, s2.Ptr));
        }

        public SpanSet? Intersection(BigIntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpanSpanset(this.Ptr, ss.Ptr));
        }

        public bool Left(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.LeftSpanBigint(this.Ptr, i);
        }

        public bool Left(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.LeftNumspanTbox(this.Ptr, bbox.Ptr);
        }

        public bool Left(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.LeftNumspanTnumber(this.Ptr, temp.Ptr);
        }

        public bool Left(BigIntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.LeftSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Left(BigIntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.LeftSpanSpanset(this.Ptr, ss.Ptr);
        }

        public long Lower()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.BigintspanLower(this.Ptr);
        }

        public SpanSet? Minus(long i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpanBigint(this.Ptr, i));
        }

        public SpanSet? Minus(BigIntSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpanSet(this.Ptr, set.Ptr));
        }

        public SpanSet? Minus(BigIntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpanSpan(this.Ptr, s2.Ptr));
        }

        public SpanSet? Minus(BigIntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpanSpanset(this.Ptr, ss.Ptr));
        }

        public long Nad(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.NadBigintspanTbox(this.Ptr, bbox.Ptr);
        }

        public bool Overlaps(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverlapsNumspanTbox(this.Ptr, bbox.Ptr);
        }

        public bool Overlaps(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsNumspanTnumber(this.Ptr, temp.Ptr);
        }

        public bool Overlaps(BigIntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverlapsSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Overlaps(BigIntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.OverlapsSpanSpanset(this.Ptr, ss.Ptr);
        }

        public bool Overleft(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverleftSpanBigint(this.Ptr, i);
        }

        public bool Overleft(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverleftNumspanTbox(this.Ptr, bbox.Ptr);
        }

        public bool Overleft(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverleftNumspanTnumber(this.Ptr, temp.Ptr);
        }

        public bool Overleft(BigIntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverleftSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Overleft(BigIntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.OverleftSpanSpanset(this.Ptr, ss.Ptr);
        }

        public bool Overright(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverrightSpanBigint(this.Ptr, i);
        }

        public bool Overright(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverrightNumspanTbox(this.Ptr, bbox.Ptr);
        }

        public bool Overright(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverrightNumspanTnumber(this.Ptr, temp.Ptr);
        }

        public bool Overright(BigIntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverrightSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Overright(BigIntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.OverrightSpanSpanset(this.Ptr, ss.Ptr);
        }

        public bool Right(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.RightSpanBigint(this.Ptr, i);
        }

        public bool Right(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.RightNumspanTbox(this.Ptr, bbox.Ptr);
        }

        public bool Right(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.RightNumspanTnumber(this.Ptr, temp.Ptr);
        }

        public bool Right(BigIntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.RightSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Right(BigIntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.RightSpanSpanset(this.Ptr, ss.Ptr);
        }

        public bool Same(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.SameNumspanTbox(this.Ptr, bbox.Ptr);
        }

        public bool Same(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameNumspanTnumber(this.Ptr, temp.Ptr);
        }

        public Span? Scale(long width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.BigintspanScale(this.Ptr, width));
        }

        public Span? Shift(long shift)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.BigintspanShift(this.Ptr, shift));
        }

        public Span? ShiftScale(long shift, long width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.BigintspanShiftScale(this.Ptr, shift, width));
        }

        public Span? ToFloatspan()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.BigintspanToFloatspan(this.Ptr));
        }

        public Span? ToIntspan()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.BigintspanToIntspan(this.Ptr));
        }

        public SpanSet? Union(long i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpanBigint(this.Ptr, i));
        }

        public SpanSet? Union(BigIntSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpanSet(this.Ptr, set.Ptr));
        }

        public SpanSet? Union(BigIntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpanSpan(this.Ptr, s2.Ptr));
        }

        public SpanSet? Union(BigIntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpanSpanset(this.Ptr, ss.Ptr));
        }

        public long Upper()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.BigintspanUpper(this.Ptr);
        }

        public long Width()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.BigintspanWidth(this.Ptr);
        }

        public static Span? FromBigint(long i)
            => MEOSFactory.WrapSpan(Meos.BigintToSpan(i));

        public static Span? FromText(string str)
            => MEOSFactory.WrapSpan(Meos.BigintspanIn(str));

        public static Span? GetBin(long value, long vsize, long vorigin)
            => MEOSFactory.WrapSpan(Meos.BigintspanGetBin(value, vsize, vorigin));

        public static Span? Make(long lower, long upper, bool lower_inc, bool upper_inc)
            => MEOSFactory.WrapSpan(Meos.BigintspanMake(lower, upper, lower_inc, upper_inc));

        public static SpanSet? Minus(long i, Span s)
        {
            using var _held = MEOSHold.Of(s);

            return MEOSFactory.WrapSpanSet(Meos.MinusBigintSpan(i, s.Ptr));
        }

        public static bool Overleft(long i, Span s)
        {
            using var _held = MEOSHold.Of(s);

            return Meos.OverleftBigintSpan(i, s.Ptr);
        }

        public static bool Overright(long i, Span s)
        {
            using var _held = MEOSHold.Of(s);

            return Meos.OverrightBigintSpan(i, s.Ptr);
        }

    }
}
