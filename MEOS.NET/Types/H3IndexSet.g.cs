#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The H3IndexSet class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class H3IndexSet : SpatialSet
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal H3IndexSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int AEqual(TH3Index th3idx)
        {
            using var _held = MEOSHold.Of(this, th3idx);

            return Meos.AlwaysEqH3indexsetTh3index(this.Ptr, th3idx.Ptr);
        }

        public Set? CompactCells()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.H3CompactCells(this.Ptr));
        }

        public bool Contained(H3IndexSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainedSetSet(this.Ptr, s2.Ptr);
        }

        public bool Contains(H3Index cell)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.ContainsSetH3index(this.Ptr, cell.value);
        }

        public bool Contains(H3IndexSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainsSetSet(this.Ptr, s2.Ptr);
        }

        public Set? CoverCells(int resolution)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.H3indexsetCoverCells(this.Ptr, resolution));
        }

        public int EEqual(TH3Index th3idx)
        {
            using var _held = MEOSHold.Of(this, th3idx);

            return Meos.EverEqH3indexsetTh3index(this.Ptr, th3idx.Ptr);
        }

        public H3Index EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return new H3Index(Meos.H3indexsetEndValue(this.Ptr));
        }

        public Set? GridDisk(int k)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.H3indexsetGridDisk(this.Ptr, k));
        }

        public Set? Intersection(H3Index cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.IntersectionSetH3index(this.Ptr, cell.value));
        }

        public Set? Intersection(H3IndexSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.IntersectionSetSet(this.Ptr, s2.Ptr));
        }

        public Set? Minus(H3Index cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.MinusSetH3index(this.Ptr, cell.value));
        }

        public Set? Minus(H3IndexSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.MinusSetSet(this.Ptr, s2.Ptr));
        }

        public bool Overlaps(H3IndexSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverlapsSetSet(this.Ptr, s2.Ptr);
        }

        public H3Index StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return new H3Index(Meos.H3indexsetStartValue(this.Ptr));
        }

        public Set? UncompactCells(int resolution)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.H3UncompactCells(this.Ptr, resolution));
        }

        public Set? Union(H3Index cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.UnionSetH3index(this.Ptr, cell.value));
        }

        public Set? Union(H3IndexSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.UnionSetSet(this.Ptr, s2.Ptr));
        }

        public H3Index? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.H3indexsetValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return new H3Index(Marshal.PtrToStructure<ulong>(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public H3Index[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return Array.ConvertAll(Meos.H3indexsetValues(this.Ptr), v => new H3Index(v));
        }

        public static Set? FromEWKB(byte[] wkb)
            => Set.FromBinary(wkb);

        public static Set? FromEWKT(string str)
            => H3IndexSet.FromText(str);

        public static Set? FromHexEWKB(string hexwkb)
            => Set.FromHexWKB(hexwkb);

        public static Set? FromText(string str)
            => MEOSFactory.WrapSet(Meos.H3indexsetIn(str));

        public static Set? Make(H3Index[] values)
        {
            GCHandle _values = GCHandle.Alloc(values, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapSet(Meos.H3indexsetMake(_values.AddrOfPinnedObject(), values.Length));
            }
            finally
            {
                _values.Free();
            }
        }

        public static Set? Minus(H3Index cell, Set s)
        {
            using var _held = MEOSHold.Of(s);

            return MEOSFactory.WrapSet(Meos.MinusH3indexSet(cell.value, s.Ptr));
        }

    }
}
