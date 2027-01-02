#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The DateSet class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class DateSet : Set
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal DateSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public bool After(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AfterSetDate(this.Ptr, MEOSConvert.ToDateADT(d));
        }

        public bool Before(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.BeforeSetDate(this.Ptr, MEOSConvert.ToDateADT(d));
        }

        public bool Contained(DateSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainedSetSet(this.Ptr, s2.Ptr);
        }

        public bool Contains(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.ContainsSetDate(this.Ptr, MEOSConvert.ToDateADT(d));
        }

        public bool Contains(DateSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainsSetSet(this.Ptr, s2.Ptr);
        }

        public int Distance(DateSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.DistanceDatesetDateset(this.Ptr, s2.Ptr);
        }

        public int Distance(DateSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.DistanceDatesetDatespan(this.Ptr, s.Ptr);
        }

        public int Distance(DateSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.DistanceDatesetDatespanset(this.Ptr, ss.Ptr);
        }

        public int Distance(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.DistanceSetDate(this.Ptr, MEOSConvert.ToDateADT(d));
        }

        public DateOnly EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToDateOnly(Meos.DatesetEndValue(this.Ptr));
        }

        public Set? Intersection(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.IntersectionSetDate(this.Ptr, MEOSConvert.ToDateADT(d)));
        }

        public Set? Intersection(DateSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.IntersectionSetSet(this.Ptr, s2.Ptr));
        }

        public SpanSet? Intersection(DateSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSetSpan(this.Ptr, s.Ptr));
        }

        public SpanSet? Intersection(DateSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSetSpanset(this.Ptr, ss.Ptr));
        }

        public bool Left(DateSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.LeftSetSet(this.Ptr, s2.Ptr);
        }

        public Set? Minus(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.MinusSetDate(this.Ptr, MEOSConvert.ToDateADT(d)));
        }

        public Set? Minus(DateSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.MinusSetSet(this.Ptr, s2.Ptr));
        }

        public SpanSet? Minus(DateSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.MinusSetSpan(this.Ptr, s.Ptr));
        }

        public SpanSet? Minus(DateSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.MinusSetSpanset(this.Ptr, ss.Ptr));
        }

        public Set? Origins(Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            return MEOSFactory.WrapSet(Meos.DatesetOrigins(this.Ptr, zone.Ptr));
        }

        public Set? OriginsInterval(Text zone, Interval local)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _local = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(local, _local, false);
                return MEOSFactory.WrapSet(Meos.DatesetOriginsInterval(this.Ptr, zone.Ptr, _local));
            }
            finally
            {
                Marshal.FreeHGlobal(_local);
            }
        }

        public bool Overafter(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverafterSetDate(this.Ptr, MEOSConvert.ToDateADT(d));
        }

        public bool Overbefore(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverbeforeSetDate(this.Ptr, MEOSConvert.ToDateADT(d));
        }

        public bool Overlaps(DateSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverlapsSetSet(this.Ptr, s2.Ptr);
        }

        public bool Overleft(DateSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverleftSetSet(this.Ptr, s2.Ptr);
        }

        public bool Overright(DateSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverrightSetSet(this.Ptr, s2.Ptr);
        }

        public bool Right(DateSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.RightSetSet(this.Ptr, s2.Ptr);
        }

        public Set? Scale(int width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.DatesetScale(this.Ptr, width));
        }

        public Set? Shift(int shift)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.DatesetShift(this.Ptr, shift));
        }

        public Set? ShiftScale(int shift, int width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.DatesetShiftScale(this.Ptr, shift, width));
        }

        public DateOnly StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToDateOnly(Meos.DatesetStartValue(this.Ptr));
        }

        public Set? ToTstzset()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.DatesetToTstzset(this.Ptr));
        }

        public Set? Union(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.UnionSetDate(this.Ptr, MEOSConvert.ToDateADT(d)));
        }

        public Set? Union(DateSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.UnionSetSet(this.Ptr, s2.Ptr));
        }

        public SpanSet? Union(DateSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.UnionSetSpan(this.Ptr, s.Ptr));
        }

        public SpanSet? Union(DateSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.UnionSetSpanset(this.Ptr, ss.Ptr));
        }

        public DateOnly? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(4);
            try
            {
                if (!Meos.DatesetValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return MEOSConvert.ToDateOnly(Marshal.ReadInt32(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public int[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.DatesetValues(this.Ptr);
        }

        public static Set? FromDate(DateOnly d)
            => MEOSFactory.WrapSet(Meos.DateToSet(MEOSConvert.ToDateADT(d)));

        public static Set? FromText(string str)
            => MEOSFactory.WrapSet(Meos.DatesetIn(str));

        public static Set? Make(int[] values)
        {
            GCHandle _values = GCHandle.Alloc(values, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapSet(Meos.DatesetMake(_values.AddrOfPinnedObject(), values.Length));
            }
            finally
            {
                _values.Free();
            }
        }

        public static Set? Minus(DateOnly d, Set s)
        {
            using var _held = MEOSHold.Of(s);

            return MEOSFactory.WrapSet(Meos.MinusDateSet(MEOSConvert.ToDateADT(d), s.Ptr));
        }

        public static bool Overafter(DateOnly d, Set s)
        {
            using var _held = MEOSHold.Of(s);

            return Meos.OverafterDateSet(MEOSConvert.ToDateADT(d), s.Ptr);
        }

        public static bool Overbefore(DateOnly d, Set s)
        {
            using var _held = MEOSHold.Of(s);

            return Meos.OverbeforeDateSet(MEOSConvert.ToDateADT(d), s.Ptr);
        }

    }
}
