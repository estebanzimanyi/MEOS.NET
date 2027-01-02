#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The FloatSpan class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class FloatSpan : Span
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal FloatSpan(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public bool Adjacent(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AdjacentSpanFloat(this.Ptr, d);
        }

        public bool Adjacent(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AdjacentNumspanTbox(this.Ptr, bbox.Ptr);
        }

        public bool Adjacent(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentNumspanTnumber(this.Ptr, temp.Ptr);
        }

        public bool Adjacent(FloatSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.AdjacentSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Adjacent(FloatSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.AdjacentSpanSpanset(this.Ptr, ss.Ptr);
        }

        public Span?[] Bins(double vsize, double vorigin, bool border_inc)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanBlock(Meos.FloatspanBins(this.Ptr, vsize, vorigin, border_inc));
        }

        public Span? Ceil()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.FloatspanCeil(this.Ptr));
        }

        public bool Contained(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.ContainedNumspanTbox(this.Ptr, bbox.Ptr);
        }

        public bool Contained(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedNumspanTnumber(this.Ptr, temp.Ptr);
        }

        public bool Contained(FloatSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainedSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Contained(FloatSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.ContainedSpanSpanset(this.Ptr, ss.Ptr);
        }

        public bool Contains(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.ContainsSpanFloat(this.Ptr, d);
        }

        public bool Contains(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.ContainsNumspanTbox(this.Ptr, bbox.Ptr);
        }

        public bool Contains(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsNumspanTnumber(this.Ptr, temp.Ptr);
        }

        public bool Contains(FloatSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainsSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Contains(FloatSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.ContainsSpanSpanset(this.Ptr, ss.Ptr);
        }

        public Span? Degrees(bool normalize)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.FloatspanDegrees(this.Ptr, normalize));
        }

        public double Distance(FloatSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.DistanceFloatspanFloatspan(this.Ptr, s2.Ptr);
        }

        public double Distance(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.DistanceSpanFloat(this.Ptr, d);
        }

        public Span? Expand(double value)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.FloatspanExpand(this.Ptr, value));
        }

        public Span? Floor()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.FloatspanFloor(this.Ptr));
        }

        public Span? Intersection(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.IntersectionSpanFloat(this.Ptr, d));
        }

        public SpanSet? Intersection(FloatSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpanSet(this.Ptr, set.Ptr));
        }

        public Span? Intersection(FloatSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSpan(Meos.IntersectionSpanSpan(this.Ptr, s2.Ptr));
        }

        public SpanSet? Intersection(FloatSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpanSpanset(this.Ptr, ss.Ptr));
        }

        public bool Left(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.LeftSpanFloat(this.Ptr, d);
        }

        public bool Left(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.LeftNumspanTbox(this.Ptr, bbox.Ptr);
        }

        public bool Left(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.LeftNumspanTnumber(this.Ptr, temp.Ptr);
        }

        public bool Left(FloatSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.LeftSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Left(FloatSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.LeftSpanSpanset(this.Ptr, ss.Ptr);
        }

        public double Lower()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.FloatspanLower(this.Ptr);
        }

        public SpanSet? Minus(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpanFloat(this.Ptr, d));
        }

        public SpanSet? Minus(FloatSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpanSet(this.Ptr, set.Ptr));
        }

        public SpanSet? Minus(FloatSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpanSpan(this.Ptr, s2.Ptr));
        }

        public SpanSet? Minus(FloatSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpanSpanset(this.Ptr, ss.Ptr));
        }

        public double Nad(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.NadFloatspanTbox(this.Ptr, bbox.Ptr);
        }

        public bool Overlaps(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverlapsNumspanTbox(this.Ptr, bbox.Ptr);
        }

        public bool Overlaps(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsNumspanTnumber(this.Ptr, temp.Ptr);
        }

        public bool Overlaps(FloatSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverlapsSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Overlaps(FloatSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.OverlapsSpanSpanset(this.Ptr, ss.Ptr);
        }

        public bool Overleft(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverleftSpanFloat(this.Ptr, d);
        }

        public bool Overleft(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverleftNumspanTbox(this.Ptr, bbox.Ptr);
        }

        public bool Overleft(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverleftNumspanTnumber(this.Ptr, temp.Ptr);
        }

        public bool Overleft(FloatSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverleftSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Overleft(FloatSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.OverleftSpanSpanset(this.Ptr, ss.Ptr);
        }

        public bool Overright(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverrightSpanFloat(this.Ptr, d);
        }

        public bool Overright(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverrightNumspanTbox(this.Ptr, bbox.Ptr);
        }

        public bool Overright(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverrightNumspanTnumber(this.Ptr, temp.Ptr);
        }

        public bool Overright(FloatSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverrightSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Overright(FloatSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.OverrightSpanSpanset(this.Ptr, ss.Ptr);
        }

        public Span? Radians()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.FloatspanRadians(this.Ptr));
        }

        public bool Right(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.RightSpanFloat(this.Ptr, d);
        }

        public bool Right(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.RightNumspanTbox(this.Ptr, bbox.Ptr);
        }

        public bool Right(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.RightNumspanTnumber(this.Ptr, temp.Ptr);
        }

        public bool Right(FloatSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.RightSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Right(FloatSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.RightSpanSpanset(this.Ptr, ss.Ptr);
        }

        public Span? Round(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.FloatspanRound(this.Ptr, maxdd));
        }

        public bool Same(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.SameNumspanTbox(this.Ptr, bbox.Ptr);
        }

        public bool Same(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameNumspanTnumber(this.Ptr, temp.Ptr);
        }

        public Span? Scale(double width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.FloatspanScale(this.Ptr, width));
        }

        public Span? Shift(double shift)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.FloatspanShift(this.Ptr, shift));
        }

        public Span? ShiftScale(double shift, double width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.FloatspanShiftScale(this.Ptr, shift, width));
        }

        public Span? ToBigintspan()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.FloatspanToBigintspan(this.Ptr));
        }

        public Span? ToIntspan()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.FloatspanToIntspan(this.Ptr));
        }

        public SpanSet? Union(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpanFloat(this.Ptr, d));
        }

        public SpanSet? Union(FloatSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpanSet(this.Ptr, set.Ptr));
        }

        public SpanSet? Union(FloatSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpanSpan(this.Ptr, s2.Ptr));
        }

        public SpanSet? Union(FloatSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpanSpanset(this.Ptr, ss.Ptr));
        }

        public double Upper()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.FloatspanUpper(this.Ptr);
        }

        public double Width()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.FloatspanWidth(this.Ptr);
        }

        public static Span? FromFloat(double d)
            => MEOSFactory.WrapSpan(Meos.FloatToSpan(d));

        public static Span? FromText(string str)
            => MEOSFactory.WrapSpan(Meos.FloatspanIn(str));

        public static Span? GetBin(double value, double vsize, double vorigin)
            => MEOSFactory.WrapSpan(Meos.FloatspanGetBin(value, vsize, vorigin));

        public static Span? Make(double lower, double upper, bool lower_inc, bool upper_inc)
            => MEOSFactory.WrapSpan(Meos.FloatspanMake(lower, upper, lower_inc, upper_inc));

        public static SpanSet? Minus(double d, Span s)
        {
            using var _held = MEOSHold.Of(s);

            return MEOSFactory.WrapSpanSet(Meos.MinusFloatSpan(d, s.Ptr));
        }

        public static bool Overleft(double d, Span s)
        {
            using var _held = MEOSHold.Of(s);

            return Meos.OverleftFloatSpan(d, s.Ptr);
        }

        public static bool Overright(double d, Span s)
        {
            using var _held = MEOSHold.Of(s);

            return Meos.OverrightFloatSpan(d, s.Ptr);
        }

    }
}
