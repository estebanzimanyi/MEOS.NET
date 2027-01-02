#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The S2CellSet class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class S2CellSet : SpatialSet
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal S2CellSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int AEqual(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysEqS2cellsetTs2cell(this.Ptr, temp.Ptr);
        }

        public Set? CompactCells()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.S2cellsetCompactCells(this.Ptr));
        }

        public bool Contained(S2CellSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainedSetSet(this.Ptr, s2.Ptr);
        }

        public bool Contains(S2Cell cell)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.ContainsSetS2cell(this.Ptr, cell.value);
        }

        public bool Contains(S2CellSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainsSetSet(this.Ptr, s2.Ptr);
        }

        public Set? CoverCells(int resolution)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.S2cellsetCoverCells(this.Ptr, resolution));
        }

        public int EEqual(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverEqS2cellsetTs2cell(this.Ptr, temp.Ptr);
        }

        public S2Cell EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return new S2Cell(Meos.S2cellsetEndValue(this.Ptr));
        }

        public Set? Intersection(S2Cell cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.IntersectionSetS2cell(this.Ptr, cell.value));
        }

        public Set? Intersection(S2CellSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.IntersectionSetSet(this.Ptr, s2.Ptr));
        }

        public Set? Minus(S2Cell cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.MinusSetS2cell(this.Ptr, cell.value));
        }

        public Set? Minus(S2CellSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.MinusSetSet(this.Ptr, s2.Ptr));
        }

        public bool Overlaps(S2CellSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverlapsSetSet(this.Ptr, s2.Ptr);
        }

        public S2Cell StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return new S2Cell(Meos.S2cellsetStartValue(this.Ptr));
        }

        public Set? UncompactCells(int resolution)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.S2cellsetUncompactCells(this.Ptr, resolution));
        }

        public Set? Union(S2Cell cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.UnionSetS2cell(this.Ptr, cell.value));
        }

        public Set? Union(S2CellSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.UnionSetSet(this.Ptr, s2.Ptr));
        }

        public S2Cell? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.S2cellsetValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return new S2Cell(Marshal.PtrToStructure<ulong>(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public S2Cell[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return Array.ConvertAll(Meos.S2cellsetValues(this.Ptr), v => new S2Cell(v));
        }

        public static Set? FromEWKB(byte[] wkb)
            => Set.FromBinary(wkb);

        public static Set? FromEWKT(string str)
            => S2CellSet.FromText(str);

        public static Set? FromHexEWKB(string hexwkb)
            => Set.FromHexWKB(hexwkb);

        public static Set? FromText(string str)
            => MEOSFactory.WrapSet(Meos.S2cellsetIn(str));

        public static Set? Make(S2Cell[] values)
        {
            GCHandle _values = GCHandle.Alloc(values, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapSet(Meos.S2cellsetMake(_values.AddrOfPinnedObject(), values.Length));
            }
            finally
            {
                _values.Free();
            }
        }

        public static Set? Minus(S2Cell cell, Set s)
        {
            using var _held = MEOSHold.Of(s);

            return MEOSFactory.WrapSet(Meos.MinusS2cellSet(cell.value, s.Ptr));
        }

    }
}
