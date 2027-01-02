#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The DateSpan class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class DateSpan : Span
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal DateSpan(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public bool Adjacent(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AdjacentSpanDate(this.Ptr, MEOSConvert.ToDateADT(d));
        }

        public bool Adjacent(DateSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.AdjacentSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Adjacent(DateSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.AdjacentSpanSpanset(this.Ptr, ss.Ptr);
        }

        public bool After(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AfterSpanDate(this.Ptr, MEOSConvert.ToDateADT(d));
        }

        public bool Before(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.BeforeSpanDate(this.Ptr, MEOSConvert.ToDateADT(d));
        }

        public Span?[] Bins(Interval duration, DateOnly torigin, bool border_inc)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapSpanBlock(Meos.DatespanBins(this.Ptr, _duration, MEOSConvert.ToDateADT(torigin), border_inc));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public bool Contained(DateSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainedSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Contained(DateSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.ContainedSpanSpanset(this.Ptr, ss.Ptr);
        }

        public bool Contains(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.ContainsSpanDate(this.Ptr, MEOSConvert.ToDateADT(d));
        }

        public bool Contains(DateSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainsSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Contains(DateSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.ContainsSpanSpanset(this.Ptr, ss.Ptr);
        }

        public int Distance(DateSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.DistanceDatespanDatespan(this.Ptr, s2.Ptr);
        }

        public int Distance(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.DistanceSpanDate(this.Ptr, MEOSConvert.ToDateADT(d));
        }

        public Interval? Duration()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToStruct<Interval>(Meos.DatespanDuration(this.Ptr));
        }

        public Span? Intersection(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.IntersectionSpanDate(this.Ptr, MEOSConvert.ToDateADT(d)));
        }

        public SpanSet? Intersection(DateSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpanSet(this.Ptr, set.Ptr));
        }

        public Span? Intersection(DateSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSpan(Meos.IntersectionSpanSpan(this.Ptr, s2.Ptr));
        }

        public SpanSet? Intersection(DateSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpanSpanset(this.Ptr, ss.Ptr));
        }

        public bool Left(DateSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.LeftSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Left(DateSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.LeftSpanSpanset(this.Ptr, ss.Ptr);
        }

        public DateOnly Lower()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToDateOnly(Meos.DatespanLower(this.Ptr));
        }

        public SpanSet? Minus(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpanDate(this.Ptr, MEOSConvert.ToDateADT(d)));
        }

        public SpanSet? Minus(DateSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpanSet(this.Ptr, set.Ptr));
        }

        public SpanSet? Minus(DateSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpanSpan(this.Ptr, s2.Ptr));
        }

        public SpanSet? Minus(DateSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpanSpanset(this.Ptr, ss.Ptr));
        }

        public bool Overafter(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverafterSpanDate(this.Ptr, MEOSConvert.ToDateADT(d));
        }

        public bool Overbefore(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverbeforeSpanDate(this.Ptr, MEOSConvert.ToDateADT(d));
        }

        public bool Overlaps(DateSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverlapsSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Overlaps(DateSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.OverlapsSpanSpanset(this.Ptr, ss.Ptr);
        }

        public bool Overleft(DateSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverleftSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Overleft(DateSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.OverleftSpanSpanset(this.Ptr, ss.Ptr);
        }

        public bool Overright(DateSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverrightSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Overright(DateSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.OverrightSpanSpanset(this.Ptr, ss.Ptr);
        }

        public bool Right(DateSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.RightSpanSpan(this.Ptr, s2.Ptr);
        }

        public bool Right(DateSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.RightSpanSpanset(this.Ptr, ss.Ptr);
        }

        public Span? Scale(int width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.DatespanScale(this.Ptr, width));
        }

        public Span? Shift(int shift)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.DatespanShift(this.Ptr, shift));
        }

        public Span? ShiftScale(int shift, int width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.DatespanShiftScale(this.Ptr, shift, width));
        }

        public Span? ToTstzspan()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.DatespanToTstzspan(this.Ptr));
        }

        public SpanSet? Union(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpanDate(this.Ptr, MEOSConvert.ToDateADT(d)));
        }

        public SpanSet? Union(DateSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpanSet(this.Ptr, set.Ptr));
        }

        public SpanSet? Union(DateSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpanSpan(this.Ptr, s2.Ptr));
        }

        public SpanSet? Union(DateSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpanSpanset(this.Ptr, ss.Ptr));
        }

        public DateOnly Upper()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToDateOnly(Meos.DatespanUpper(this.Ptr));
        }

        public Set? Weekdays(int weekdays)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.DatespanWeekdays(this.Ptr, weekdays));
        }

        public static Span? FromDate(DateOnly d)
            => MEOSFactory.WrapSpan(Meos.DateToSpan(MEOSConvert.ToDateADT(d)));

        public static Span? FromText(string str)
            => MEOSFactory.WrapSpan(Meos.DatespanIn(str));

        public static Span? GetBin(DateOnly d, Interval duration, DateOnly torigin)
        {
            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapSpan(Meos.DatespanGetBin(MEOSConvert.ToDateADT(d), _duration, MEOSConvert.ToDateADT(torigin)));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public static Span? Make(DateOnly lower, DateOnly upper, bool lower_inc, bool upper_inc)
            => MEOSFactory.WrapSpan(Meos.DatespanMake(MEOSConvert.ToDateADT(lower), MEOSConvert.ToDateADT(upper), lower_inc, upper_inc));

        public static SpanSet? Minus(DateOnly d, Span s)
        {
            using var _held = MEOSHold.Of(s);

            return MEOSFactory.WrapSpanSet(Meos.MinusDateSpan(MEOSConvert.ToDateADT(d), s.Ptr));
        }

        public static bool Overafter(DateOnly d, Span s)
        {
            using var _held = MEOSHold.Of(s);

            return Meos.OverafterDateSpan(MEOSConvert.ToDateADT(d), s.Ptr);
        }

        public static bool Overbefore(DateOnly d, Span s)
        {
            using var _held = MEOSHold.Of(s);

            return Meos.OverbeforeDateSpan(MEOSConvert.ToDateADT(d), s.Ptr);
        }

    }
}
