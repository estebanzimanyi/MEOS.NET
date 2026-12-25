#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The BigIntSet class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class BigIntSet : Set
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal BigIntSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public bool Contained(BigIntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainedSetSet(this.Ptr, s2.Ptr);
        }

        public bool ContainedRid(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedRidBigintsetTnpoint(this.Ptr, temp.Ptr);
        }

        public bool Contains(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.ContainsSetBigint(this.Ptr, i);
        }

        public bool Contains(BigIntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainsSetSet(this.Ptr, s2.Ptr);
        }

        public bool ContainsRid(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsRidBigintsetTnpoint(this.Ptr, temp.Ptr);
        }

        public long Distance(BigIntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.DistanceBigintsetBigintset(this.Ptr, s2.Ptr);
        }

        public long Distance(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.DistanceBigintsetBigintspan(this.Ptr, s.Ptr);
        }

        public long Distance(BigIntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.DistanceBigintsetBigintspanset(this.Ptr, ss.Ptr);
        }

        public long Distance(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.DistanceSetBigint(this.Ptr, i);
        }

        public long EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.BigintsetEndValue(this.Ptr);
        }

        public Set? Intersection(long i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.IntersectionSetBigint(this.Ptr, i));
        }

        public Set? Intersection(BigIntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.IntersectionSetSet(this.Ptr, s2.Ptr));
        }

        public SpanSet? Intersection(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSetSpan(this.Ptr, s.Ptr));
        }

        public SpanSet? Intersection(BigIntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSetSpanset(this.Ptr, ss.Ptr));
        }

        public bool Left(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.LeftSetBigint(this.Ptr, i);
        }

        public bool Left(BigIntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.LeftSetSet(this.Ptr, s2.Ptr);
        }

        public Set? Minus(long i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.MinusSetBigint(this.Ptr, i));
        }

        public Set? Minus(BigIntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.MinusSetSet(this.Ptr, s2.Ptr));
        }

        public SpanSet? Minus(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.MinusSetSpan(this.Ptr, s.Ptr));
        }

        public SpanSet? Minus(BigIntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.MinusSetSpanset(this.Ptr, ss.Ptr));
        }

        public bool Overlaps(BigIntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverlapsSetSet(this.Ptr, s2.Ptr);
        }

        public bool OverlapsRid(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsRidBigintsetTnpoint(this.Ptr, temp.Ptr);
        }

        public bool Overleft(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverleftSetBigint(this.Ptr, i);
        }

        public bool Overleft(BigIntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverleftSetSet(this.Ptr, s2.Ptr);
        }

        public bool Overright(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverrightSetBigint(this.Ptr, i);
        }

        public bool Overright(BigIntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverrightSetSet(this.Ptr, s2.Ptr);
        }

        public bool Right(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.RightSetBigint(this.Ptr, i);
        }

        public bool Right(BigIntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.RightSetSet(this.Ptr, s2.Ptr);
        }

        public bool SameRid(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameRidBigintsetTnpoint(this.Ptr, temp.Ptr);
        }

        public Set? Scale(long width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.BigintsetScale(this.Ptr, width));
        }

        public Set? Shift(long shift)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.BigintsetShift(this.Ptr, shift));
        }

        public Set? ShiftScale(long shift, long width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.BigintsetShiftScale(this.Ptr, shift, width));
        }

        public long StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.BigintsetStartValue(this.Ptr);
        }

        public Set? Union(long i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.UnionSetBigint(this.Ptr, i));
        }

        public Set? Union(BigIntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.UnionSetSet(this.Ptr, s2.Ptr));
        }

        public SpanSet? Union(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.UnionSetSpan(this.Ptr, s.Ptr));
        }

        public SpanSet? Union(BigIntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.UnionSetSpanset(this.Ptr, ss.Ptr));
        }

        public long? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.BigintsetValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return Marshal.ReadInt64(_result);
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public long[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.BigintsetValues(this.Ptr);
        }

        public static Set? FromBigint(long i)
            => MEOSFactory.WrapSet(Meos.BigintToSet(i));

        public static Set? FromText(string str)
            => MEOSFactory.WrapSet(Meos.BigintsetIn(str));

        public static Set? Make(long[] values)
        {
            GCHandle _values = GCHandle.Alloc(values, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapSet(Meos.BigintsetMake(_values.AddrOfPinnedObject(), values.Length));
            }
            finally
            {
                _values.Free();
            }
        }

        public static Set? Minus(long i, Set s)
        {
            using var _held = MEOSHold.Of(s);

            return MEOSFactory.WrapSet(Meos.MinusBigintSet(i, s.Ptr));
        }

        public static bool Overleft(long i, Set s)
        {
            using var _held = MEOSHold.Of(s);

            return Meos.OverleftBigintSet(i, s.Ptr);
        }

        public static bool Overright(long i, Set s)
        {
            using var _held = MEOSHold.Of(s);

            return Meos.OverrightBigintSet(i, s.Ptr);
        }

    }
}
