#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The CBufferSet class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class CBufferSet : SpatialSet
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal CBufferSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public bool Contained(CBufferSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainedSetSet(this.Ptr, s2.Ptr);
        }

        public bool Contains(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.ContainsSetCbuffer(this.Ptr, cb.Ptr);
        }

        public bool Contains(CBufferSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainsSetSet(this.Ptr, s2.Ptr);
        }

        public double Distance(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.DistanceSetCbuffer(this.Ptr, cb.Ptr);
        }

        public double Distance(CBufferSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.DistanceCbuffersetCbufferset(this.Ptr, s2.Ptr);
        }

        public CBuffer? EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapCBuffer(Meos.CbuffersetEndValue(this.Ptr));
        }

        public Set? Intersection(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapSet(Meos.IntersectionSetCbuffer(this.Ptr, cb.Ptr));
        }

        public Set? Intersection(CBufferSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.IntersectionSetSet(this.Ptr, s2.Ptr));
        }

        public Set? Minus(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapSet(Meos.MinusSetCbuffer(this.Ptr, cb.Ptr));
        }

        public Set? Minus(CBufferSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.MinusSetSet(this.Ptr, s2.Ptr));
        }

        public bool Overlaps(CBufferSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverlapsSetSet(this.Ptr, s2.Ptr);
        }

        public CBuffer? StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapCBuffer(Meos.CbuffersetStartValue(this.Ptr));
        }

        public Set? Union(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapSet(Meos.UnionSetCbuffer(this.Ptr, cb.Ptr));
        }

        public Set? Union(CBufferSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.UnionSetSet(this.Ptr, s2.Ptr));
        }

        public CBuffer? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.CbuffersetValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return MEOSFactory.WrapCBuffer(Marshal.ReadIntPtr(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public CBuffer?[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapCBufferArray(Meos.CbuffersetValues(this.Ptr));
        }

        public static Set? FromEWKB(byte[] wkb)
            => Set.FromBinary(wkb);

        public static Set? FromEWKT(string str)
            => CBufferSet.FromText(str);

        public static Set? FromHexEWKB(string hexwkb)
            => Set.FromHexWKB(hexwkb);

        public static Set? FromText(string str)
            => MEOSFactory.WrapSet(Meos.CbuffersetIn(str));

        public static Set? Make(CBuffer[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _values = Marshal.AllocHGlobal(32 * Math.Max(values.Length, 1));
            byte[] _valuesValue = new byte[32];
            for (int i = 0; i < values.Length; i++)
            {
                Marshal.Copy(values[i].Ptr, _valuesValue, 0, 32);
                Marshal.Copy(_valuesValue, 0, IntPtr.Add(_values, i * 32), 32);
            }

            try
            {
                return MEOSFactory.WrapSet(Meos.CbuffersetMake(_values, values.Length));
            }
            finally
            {
                Marshal.FreeHGlobal(_values);
            }
        }

    }
}
