#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The PCPatchSet class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class PCPatchSet : SpatialSet
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal PCPatchSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public bool Contained(PCPatchSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainedSetSet(this.Ptr, s2.Ptr);
        }

        public bool Contains(PCPatch pa)
        {
            using var _held = MEOSHold.Of(this, pa);

            return Meos.ContainsSetPcpatch(this.Ptr, pa.Ptr);
        }

        public bool Contains(PCPatchSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainsSetSet(this.Ptr, s2.Ptr);
        }

        public PCPatch? EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPCPatch(Meos.PcpatchsetEndValue(this.Ptr));
        }

        public Set? Intersection(PCPatch pa)
        {
            using var _held = MEOSHold.Of(this, pa);

            return MEOSFactory.WrapSet(Meos.IntersectionSetPcpatch(this.Ptr, pa.Ptr));
        }

        public Set? Intersection(PCPatchSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.IntersectionSetSet(this.Ptr, s2.Ptr));
        }

        public Set? Minus(PCPatch pa)
        {
            using var _held = MEOSHold.Of(this, pa);

            return MEOSFactory.WrapSet(Meos.MinusSetPcpatch(this.Ptr, pa.Ptr));
        }

        public Set? Minus(PCPatchSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.MinusSetSet(this.Ptr, s2.Ptr));
        }

        public bool Overlaps(PCPatchSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverlapsSetSet(this.Ptr, s2.Ptr);
        }

        public PCPatch? StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPCPatch(Meos.PcpatchsetStartValue(this.Ptr));
        }

        public Set? Transform(uint pcid)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.PointcloudsetTransform(this.Ptr, pcid));
        }

        public Set? Union(PCPatch pa)
        {
            using var _held = MEOSHold.Of(this, pa);

            return MEOSFactory.WrapSet(Meos.UnionSetPcpatch(this.Ptr, pa.Ptr));
        }

        public Set? Union(PCPatchSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.UnionSetSet(this.Ptr, s2.Ptr));
        }

        public PCPatch? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.PcpatchsetValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return MEOSFactory.WrapPCPatch(Marshal.ReadIntPtr(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public PCPatch?[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPCPatchArray(Meos.PcpatchsetValues(this.Ptr));
        }

        public static Set? FromEWKB(byte[] wkb)
            => Set.FromBinary(wkb);

        public static Set? FromEWKT(string str)
            => PCPatchSet.FromText(str);

        public static Set? FromHexEWKB(string hexwkb)
            => Set.FromHexWKB(hexwkb);

        public static Set? FromText(string str)
            => MEOSFactory.WrapSet(Meos.PcpatchsetIn(str));

        public static Set? Make(PCPatch[] values)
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
                return MEOSFactory.WrapSet(Meos.PcpatchsetMake(_values.AddrOfPinnedObject(), values.Length));
            }
            finally
            {
                _values.Free();
            }
        }

    }
}
