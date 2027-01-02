#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The TsTzSet class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TsTzSet : Set
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TsTzSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public bool After(DateTime t)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AfterSetTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t));
        }

        public bool Before(DateTime t)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.BeforeSetTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t));
        }

        public bool Contained(TsTzSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainedSetSet(this.Ptr, s2.Ptr);
        }

        public bool Contains(DateTime t)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.ContainsSetTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t));
        }

        public bool Contains(TsTzSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainsSetSet(this.Ptr, s2.Ptr);
        }

        public Interval? Distance(DateTime t)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceSetTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t)));
        }

        public Interval? Distance(TsTzSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzsetTstzset(this.Ptr, s2.Ptr));
        }

        public Interval? Distance(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzsetTstzspan(this.Ptr, s.Ptr));
        }

        public Interval? Distance(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzsetTstzspanset(this.Ptr, ss.Ptr));
        }

        public DateTime EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToDateTime(Meos.TstzsetEndValue(this.Ptr));
        }

        public Set? Intersection(DateTime t)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.IntersectionSetTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t)));
        }

        public Set? Intersection(TsTzSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.IntersectionSetSet(this.Ptr, s2.Ptr));
        }

        public SpanSet? Intersection(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSetSpan(this.Ptr, s.Ptr));
        }

        public SpanSet? Intersection(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSetSpanset(this.Ptr, ss.Ptr));
        }

        public bool Left(TsTzSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.LeftSetSet(this.Ptr, s2.Ptr);
        }

        public Set? Minus(DateTime t)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.MinusSetTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t)));
        }

        public Set? Minus(TsTzSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.MinusSetSet(this.Ptr, s2.Ptr));
        }

        public SpanSet? Minus(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.MinusSetSpan(this.Ptr, s.Ptr));
        }

        public SpanSet? Minus(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.MinusSetSpanset(this.Ptr, ss.Ptr));
        }

        public bool Overafter(DateTime t)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverafterSetTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t));
        }

        public bool Overbefore(DateTime t)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverbeforeSetTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t));
        }

        public bool Overlaps(TsTzSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverlapsSetSet(this.Ptr, s2.Ptr);
        }

        public bool Overleft(TsTzSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverleftSetSet(this.Ptr, s2.Ptr);
        }

        public bool Overright(TsTzSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverrightSetSet(this.Ptr, s2.Ptr);
        }

        public bool Right(TsTzSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.RightSetSet(this.Ptr, s2.Ptr);
        }

        public Set? Scale(Interval duration)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapSet(Meos.TstzsetScale(this.Ptr, _duration));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public Set? Shift(Interval shift)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _shift = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(shift, _shift, false);
                return MEOSFactory.WrapSet(Meos.TstzsetShift(this.Ptr, _shift));
            }
            finally
            {
                Marshal.FreeHGlobal(_shift);
            }
        }

        public Set? ShiftScale(Interval shift, Interval duration)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _shift = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(shift, _shift, false);
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapSet(Meos.TstzsetShiftScale(this.Ptr, _shift, _duration));
            }
            finally
            {
                Marshal.FreeHGlobal(_shift);
                Marshal.FreeHGlobal(_duration);
            }
        }

        public DateTime StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToDateTime(Meos.TstzsetStartValue(this.Ptr));
        }

        public Set? ToDateset()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.TstzsetToDateset(this.Ptr));
        }

        public STBox? ToStbox()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBox(Meos.TstzsetToStbox(this.Ptr));
        }

        public Set? Tprecision(Interval duration, DateTime torigin, Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapSet(Meos.TstzsetTprecision(this.Ptr, _duration, MEOSConvert.ToTimestampTz(torigin), zone.Ptr));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public Set? Union(DateTime t)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.UnionSetTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t)));
        }

        public Set? Union(TsTzSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.UnionSetSet(this.Ptr, s2.Ptr));
        }

        public SpanSet? Union(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.UnionSetSpan(this.Ptr, s.Ptr));
        }

        public SpanSet? Union(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.UnionSetSpanset(this.Ptr, ss.Ptr));
        }

        public DateTime? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TstzsetValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return MEOSConvert.ToDateTime(Marshal.ReadInt64(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public long[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TstzsetValues(this.Ptr);
        }

        public static Set? FromText(string str)
            => MEOSFactory.WrapSet(Meos.TstzsetIn(str));

        public static Set? FromTimestamptz(DateTime t)
            => MEOSFactory.WrapSet(Meos.TimestamptzToSet(MEOSConvert.ToTimestampTz(t)));

        public static Set? Make(long[] values)
        {
            GCHandle _values = GCHandle.Alloc(values, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapSet(Meos.TstzsetMake(_values.AddrOfPinnedObject(), values.Length));
            }
            finally
            {
                _values.Free();
            }
        }

        public static Set? Minus(DateTime t, Set s)
        {
            using var _held = MEOSHold.Of(s);

            return MEOSFactory.WrapSet(Meos.MinusTimestamptzSet(MEOSConvert.ToTimestampTz(t), s.Ptr));
        }

        public static bool Overafter(DateTime t, Set s)
        {
            using var _held = MEOSHold.Of(s);

            return Meos.OverafterTimestamptzSet(MEOSConvert.ToTimestampTz(t), s.Ptr);
        }

        public static bool Overbefore(DateTime t, Set s)
        {
            using var _held = MEOSHold.Of(s);

            return Meos.OverbeforeTimestamptzSet(MEOSConvert.ToTimestampTz(t), s.Ptr);
        }

    }
}
