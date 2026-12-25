#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The IntSet class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class IntSet : Set
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal IntSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public bool Contained(IntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainedSetSet(this.Ptr, s2.Ptr);
        }

        public bool Contains(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.ContainsSetInt(this.Ptr, i);
        }

        public bool Contains(IntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainsSetSet(this.Ptr, s2.Ptr);
        }

        public int Distance(IntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.DistanceIntsetIntset(this.Ptr, s2.Ptr);
        }

        public int Distance(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.DistanceIntsetIntspan(this.Ptr, s.Ptr);
        }

        public int Distance(IntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.DistanceIntsetIntspanset(this.Ptr, ss.Ptr);
        }

        public int Distance(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.DistanceSetInt(this.Ptr, i);
        }

        public int EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.IntsetEndValue(this.Ptr);
        }

        public Set? Intersection(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.IntersectionSetInt(this.Ptr, i));
        }

        public Set? Intersection(IntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.IntersectionSetSet(this.Ptr, s2.Ptr));
        }

        public SpanSet? Intersection(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSetSpan(this.Ptr, s.Ptr));
        }

        public SpanSet? Intersection(IntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSetSpanset(this.Ptr, ss.Ptr));
        }

        public bool Left(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.LeftSetInt(this.Ptr, i);
        }

        public bool Left(IntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.LeftSetSet(this.Ptr, s2.Ptr);
        }

        public Set? Minus(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.MinusSetInt(this.Ptr, i));
        }

        public Set? Minus(IntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.MinusSetSet(this.Ptr, s2.Ptr));
        }

        public SpanSet? Minus(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.MinusSetSpan(this.Ptr, s.Ptr));
        }

        public SpanSet? Minus(IntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.MinusSetSpanset(this.Ptr, ss.Ptr));
        }

        public bool Overlaps(IntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverlapsSetSet(this.Ptr, s2.Ptr);
        }

        public bool Overleft(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverleftSetInt(this.Ptr, i);
        }

        public bool Overleft(IntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverleftSetSet(this.Ptr, s2.Ptr);
        }

        public bool Overright(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverrightSetInt(this.Ptr, i);
        }

        public bool Overright(IntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverrightSetSet(this.Ptr, s2.Ptr);
        }

        public bool Right(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.RightSetInt(this.Ptr, i);
        }

        public bool Right(IntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.RightSetSet(this.Ptr, s2.Ptr);
        }

        public Set? Scale(int width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.IntsetScale(this.Ptr, width));
        }

        public Set? Shift(int shift)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.IntsetShift(this.Ptr, shift));
        }

        public Set? ShiftScale(int shift, int width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.IntsetShiftScale(this.Ptr, shift, width));
        }

        public int StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.IntsetStartValue(this.Ptr);
        }

        public Set? ToFloatset()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.IntsetToFloatset(this.Ptr));
        }

        public Set? Union(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.UnionSetInt(this.Ptr, i));
        }

        public Set? Union(IntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.UnionSetSet(this.Ptr, s2.Ptr));
        }

        public SpanSet? Union(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.UnionSetSpan(this.Ptr, s.Ptr));
        }

        public SpanSet? Union(IntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.UnionSetSpanset(this.Ptr, ss.Ptr));
        }

        public int? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(4);
            try
            {
                if (!Meos.IntsetValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return Marshal.ReadInt32(_result);
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public int[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.IntsetValues(this.Ptr);
        }

        public static Set? FromInt(int i)
            => MEOSFactory.WrapSet(Meos.IntToSet(i));

        public static Set? FromText(string str)
            => MEOSFactory.WrapSet(Meos.IntsetIn(str));

        public static Set? Make(int[] values)
        {
            GCHandle _values = GCHandle.Alloc(values, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapSet(Meos.IntsetMake(_values.AddrOfPinnedObject(), values.Length));
            }
            finally
            {
                _values.Free();
            }
        }

        public static Set? Minus(int i, Set s)
        {
            using var _held = MEOSHold.Of(s);

            return MEOSFactory.WrapSet(Meos.MinusIntSet(i, s.Ptr));
        }

        public static bool Overleft(int i, Set s)
        {
            using var _held = MEOSHold.Of(s);

            return Meos.OverleftIntSet(i, s.Ptr);
        }

        public static bool Overright(int i, Set s)
        {
            using var _held = MEOSHold.Of(s);

            return Meos.OverrightIntSet(i, s.Ptr);
        }

    }
}
