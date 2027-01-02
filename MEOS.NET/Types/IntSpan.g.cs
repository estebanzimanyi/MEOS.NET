#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The IntSpan class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class IntSpan : Span
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal IntSpan(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public bool Adjacent(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AdjacentSpanInt(this.Ptr, i);
        }

        public bool Adjacent(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AdjacentNumspanTbox(this.Ptr, bbox.Ptr);
        }

        public bool Adjacent(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentNumspanTnumber(this.Ptr, temp.Ptr);
        }

        public bool Adjacent(IntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.AdjacentSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Adjacent(IntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.AdjacentSpanSpanset(this.Ptr, ss.Ptr);
        }

        public Span?[] Bins(int vsize, int vorigin, bool border_inc)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanBlock(Meos.IntspanBins(this.Ptr, vsize, vorigin, border_inc));
        }

        public bool Contained(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.ContainedNumspanTbox(this.Ptr, bbox.Ptr);
        }

        public bool Contained(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedNumspanTnumber(this.Ptr, temp.Ptr);
        }

        public bool Contained(IntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainedSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Contained(IntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.ContainedSpanSpanset(this.Ptr, ss.Ptr);
        }

        public bool Contains(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.ContainsSpanInt(this.Ptr, i);
        }

        public bool Contains(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.ContainsNumspanTbox(this.Ptr, bbox.Ptr);
        }

        public bool Contains(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsNumspanTnumber(this.Ptr, temp.Ptr);
        }

        public bool Contains(IntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainsSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Contains(IntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.ContainsSpanSpanset(this.Ptr, ss.Ptr);
        }

        public int Distance(IntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.DistanceIntspanIntspan(this.Ptr, s2.Ptr);
        }

        public int Distance(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.DistanceSpanInt(this.Ptr, i);
        }

        public Span? Expand(int value)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.IntspanExpand(this.Ptr, value));
        }

        public Span? Intersection(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.IntersectionSpanInt(this.Ptr, i));
        }

        public SpanSet? Intersection(IntSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpanSet(this.Ptr, set.Ptr));
        }

        public Span? Intersection(IntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSpan(Meos.IntersectionSpanSpan(this.Ptr, s2.Ptr));
        }

        public SpanSet? Intersection(IntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpanSpanset(this.Ptr, ss.Ptr));
        }

        public bool Left(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.LeftSpanInt(this.Ptr, i);
        }

        public bool Left(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.LeftNumspanTbox(this.Ptr, bbox.Ptr);
        }

        public bool Left(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.LeftNumspanTnumber(this.Ptr, temp.Ptr);
        }

        public bool Left(IntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.LeftSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Left(IntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.LeftSpanSpanset(this.Ptr, ss.Ptr);
        }

        public int Lower()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.IntspanLower(this.Ptr);
        }

        public SpanSet? Minus(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpanInt(this.Ptr, i));
        }

        public SpanSet? Minus(IntSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpanSet(this.Ptr, set.Ptr));
        }

        public SpanSet? Minus(IntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpanSpan(this.Ptr, s2.Ptr));
        }

        public SpanSet? Minus(IntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpanSpanset(this.Ptr, ss.Ptr));
        }

        public int Nad(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.NadIntspanTbox(this.Ptr, bbox.Ptr);
        }

        public bool Overlaps(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverlapsNumspanTbox(this.Ptr, bbox.Ptr);
        }

        public bool Overlaps(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsNumspanTnumber(this.Ptr, temp.Ptr);
        }

        public bool Overlaps(IntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverlapsSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Overlaps(IntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.OverlapsSpanSpanset(this.Ptr, ss.Ptr);
        }

        public bool Overleft(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverleftSpanInt(this.Ptr, i);
        }

        public bool Overleft(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverleftNumspanTbox(this.Ptr, bbox.Ptr);
        }

        public bool Overleft(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverleftNumspanTnumber(this.Ptr, temp.Ptr);
        }

        public bool Overleft(IntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverleftSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Overleft(IntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.OverleftSpanSpanset(this.Ptr, ss.Ptr);
        }

        public bool Overright(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverrightSpanInt(this.Ptr, i);
        }

        public bool Overright(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverrightNumspanTbox(this.Ptr, bbox.Ptr);
        }

        public bool Overright(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverrightNumspanTnumber(this.Ptr, temp.Ptr);
        }

        public bool Overright(IntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverrightSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Overright(IntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.OverrightSpanSpanset(this.Ptr, ss.Ptr);
        }

        public bool Right(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.RightSpanInt(this.Ptr, i);
        }

        public bool Right(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.RightNumspanTbox(this.Ptr, bbox.Ptr);
        }

        public bool Right(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.RightNumspanTnumber(this.Ptr, temp.Ptr);
        }

        public bool Right(IntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.RightSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Right(IntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.RightSpanSpanset(this.Ptr, ss.Ptr);
        }

        public bool Same(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.SameNumspanTbox(this.Ptr, bbox.Ptr);
        }

        public bool Same(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameNumspanTnumber(this.Ptr, temp.Ptr);
        }

        public Span? Scale(int width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.IntspanScale(this.Ptr, width));
        }

        public Span? Shift(int shift)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.IntspanShift(this.Ptr, shift));
        }

        public Span? ShiftScale(int shift, int width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.IntspanShiftScale(this.Ptr, shift, width));
        }

        public Span? ToBigintspan()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.IntspanToBigintspan(this.Ptr));
        }

        public Span? ToFloatspan()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.IntspanToFloatspan(this.Ptr));
        }

        public SpanSet? Union(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpanInt(this.Ptr, i));
        }

        public SpanSet? Union(IntSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpanSet(this.Ptr, set.Ptr));
        }

        public SpanSet? Union(IntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpanSpan(this.Ptr, s2.Ptr));
        }

        public SpanSet? Union(IntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpanSpanset(this.Ptr, ss.Ptr));
        }

        public int Upper()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.IntspanUpper(this.Ptr);
        }

        public int Width()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.IntspanWidth(this.Ptr);
        }

        public static Span? FromInt(int i)
            => MEOSFactory.WrapSpan(Meos.IntToSpan(i));

        public static Span? FromText(string str)
            => MEOSFactory.WrapSpan(Meos.IntspanIn(str));

        public static Span? GetBin(int value, int vsize, int vorigin)
            => MEOSFactory.WrapSpan(Meos.IntspanGetBin(value, vsize, vorigin));

        public static Span? Make(int lower, int upper, bool lower_inc, bool upper_inc)
            => MEOSFactory.WrapSpan(Meos.IntspanMake(lower, upper, lower_inc, upper_inc));

        public static SpanSet? Minus(int i, Span s)
        {
            using var _held = MEOSHold.Of(s);

            return MEOSFactory.WrapSpanSet(Meos.MinusIntSpan(i, s.Ptr));
        }

        public static bool Overleft(int i, Span s)
        {
            using var _held = MEOSHold.Of(s);

            return Meos.OverleftIntSpan(i, s.Ptr);
        }

        public static bool Overright(int i, Span s)
        {
            using var _held = MEOSHold.Of(s);

            return Meos.OverrightIntSpan(i, s.Ptr);
        }

    }
}
