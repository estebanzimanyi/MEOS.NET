#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The QuadbinSet class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class QuadbinSet : SpatialSet
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal QuadbinSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int AEqual(TQuadbin tqb)
        {
            using var _held = MEOSHold.Of(this, tqb);

            return Meos.AlwaysEqQuadbinsetTquadbin(this.Ptr, tqb.Ptr);
        }

        public Set? CompactCells()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.QuadbinsetCompactCells(this.Ptr));
        }

        public bool Contained(QuadbinSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainedSetSet(this.Ptr, s2.Ptr);
        }

        public bool Contains(Quadbin cell)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.ContainsSetQuadbin(this.Ptr, cell.value);
        }

        public bool Contains(QuadbinSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainsSetSet(this.Ptr, s2.Ptr);
        }

        public Set? CoverCells(int resolution)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.QuadbinsetCoverCells(this.Ptr, resolution));
        }

        public int EEqual(TQuadbin tqb)
        {
            using var _held = MEOSHold.Of(this, tqb);

            return Meos.EverEqQuadbinsetTquadbin(this.Ptr, tqb.Ptr);
        }

        public Quadbin EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return new Quadbin(Meos.QuadbinsetEndValue(this.Ptr));
        }

        public Set? GridDisk(int k)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.QuadbinsetGridDisk(this.Ptr, k));
        }

        public Set? Intersection(Quadbin cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.IntersectionSetQuadbin(this.Ptr, cell.value));
        }

        public Set? Intersection(QuadbinSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.IntersectionSetSet(this.Ptr, s2.Ptr));
        }

        public Set? Minus(Quadbin cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.MinusSetQuadbin(this.Ptr, cell.value));
        }

        public Set? Minus(QuadbinSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.MinusSetSet(this.Ptr, s2.Ptr));
        }

        public bool Overlaps(QuadbinSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverlapsSetSet(this.Ptr, s2.Ptr);
        }

        public Quadbin StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return new Quadbin(Meos.QuadbinsetStartValue(this.Ptr));
        }

        public Set? UncompactCells(int resolution)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.QuadbinsetUncompactCells(this.Ptr, resolution));
        }

        public Set? Union(Quadbin cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.UnionSetQuadbin(this.Ptr, cell.value));
        }

        public Set? Union(QuadbinSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.UnionSetSet(this.Ptr, s2.Ptr));
        }

        public Quadbin? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.QuadbinsetValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return new Quadbin(Marshal.PtrToStructure<ulong>(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public Quadbin[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return Array.ConvertAll(Meos.QuadbinsetValues(this.Ptr), v => new Quadbin(v));
        }

        public static Set? FromEWKB(byte[] wkb)
            => Set.FromBinary(wkb);

        public static Set? FromEWKT(string str)
            => QuadbinSet.FromText(str);

        public static Set? FromHexEWKB(string hexwkb)
            => Set.FromHexWKB(hexwkb);

        public static Set? FromText(string str)
            => MEOSFactory.WrapSet(Meos.QuadbinsetIn(str));

        public static Set? Make(Quadbin[] values)
        {
            GCHandle _values = GCHandle.Alloc(values, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapSet(Meos.QuadbinsetMake(_values.AddrOfPinnedObject(), values.Length));
            }
            finally
            {
                _values.Free();
            }
        }

        public static Set? Minus(Quadbin cell, Set s)
        {
            using var _held = MEOSHold.Of(s);

            return MEOSFactory.WrapSet(Meos.MinusQuadbinSet(cell.value, s.Ptr));
        }

    }
}
