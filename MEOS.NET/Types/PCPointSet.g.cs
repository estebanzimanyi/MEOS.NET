#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The PCPointSet class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class PCPointSet : SpatialSet
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal PCPointSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public bool Contained(PCPointSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainedSetSet(this.Ptr, s2.Ptr);
        }

        public bool Contains(PCPoint pt)
        {
            using var _held = MEOSHold.Of(this, pt);

            return Meos.ContainsSetPcpoint(this.Ptr, pt.Ptr);
        }

        public bool Contains(PCPointSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainsSetSet(this.Ptr, s2.Ptr);
        }

        public PCPoint? EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPCPoint(Meos.PcpointsetEndValue(this.Ptr));
        }

        public Set? Intersection(PCPoint pt)
        {
            using var _held = MEOSHold.Of(this, pt);

            return MEOSFactory.WrapSet(Meos.IntersectionSetPcpoint(this.Ptr, pt.Ptr));
        }

        public Set? Intersection(PCPointSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.IntersectionSetSet(this.Ptr, s2.Ptr));
        }

        public Set? Minus(PCPoint pt)
        {
            using var _held = MEOSHold.Of(this, pt);

            return MEOSFactory.WrapSet(Meos.MinusSetPcpoint(this.Ptr, pt.Ptr));
        }

        public Set? Minus(PCPointSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.MinusSetSet(this.Ptr, s2.Ptr));
        }

        public bool Overlaps(PCPointSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverlapsSetSet(this.Ptr, s2.Ptr);
        }

        public PCPoint? StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPCPoint(Meos.PcpointsetStartValue(this.Ptr));
        }

        public Set? Transform(uint pcid)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.PointcloudsetTransform(this.Ptr, pcid));
        }

        public Set? Union(PCPoint pt)
        {
            using var _held = MEOSHold.Of(this, pt);

            return MEOSFactory.WrapSet(Meos.UnionSetPcpoint(this.Ptr, pt.Ptr));
        }

        public Set? Union(PCPointSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.UnionSetSet(this.Ptr, s2.Ptr));
        }

        public PCPoint? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.PcpointsetValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return MEOSFactory.WrapPCPoint(Marshal.ReadIntPtr(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public PCPoint?[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPCPointArray(Meos.PcpointsetValues(this.Ptr));
        }

        public static Set? FromEWKB(byte[] wkb)
            => Set.FromBinary(wkb);

        public static Set? FromEWKT(string str)
            => PCPointSet.FromText(str);

        public static Set? FromHexEWKB(string hexwkb)
            => Set.FromHexWKB(hexwkb);

        public static Set? FromText(string str)
            => MEOSFactory.WrapSet(Meos.PcpointsetIn(str));

        public static Set? Make(PCPoint[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr[] _valuesValues = new IntPtr[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                _valuesValues[i] = values[i].Ptr;
            }

            GCHandle _values = GCHandle.Alloc(_valuesValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapSet(Meos.PcpointsetMake(_values.AddrOfPinnedObject(), values.Length));
            }
            finally
            {
                _values.Free();
            }
        }

    }
}
