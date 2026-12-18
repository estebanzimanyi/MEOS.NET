#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The TH3Index class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TH3Index : TCellIndex
    {
        internal TH3Index(IntPtr ptr, MEOSHandle? owner = null) : base(ptr, owner) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int AEqual(H3Index cell)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysEqTh3indexH3index(this.Ptr, cell.value);
        }

        public int AEqual(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTh3indexTh3index(this.Ptr, temp2.Ptr);
        }

        public int AEqual(H3IndexSet cells)
        {
            using var _held = MEOSHold.Of(this, cells);

            return Meos.AlwaysEqTh3indexH3indexset(this.Ptr, cells.Ptr);
        }

        public int ANotEqual(H3Index cell)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysNeTh3indexH3index(this.Ptr, cell.value);
        }

        public int ANotEqual(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTh3indexTh3index(this.Ptr, temp2.Ptr);
        }

        public bool Above(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AboveTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Adjacent(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdjacentTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool After(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AfterTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Temporal? AreNeighborCells(Temporal dest)
        {
            using var _held = MEOSHold.Of(this, dest);

            return MEOSFactory.WrapTemporal(Meos.Th3indexAreNeighborCells(this.Ptr, dest.Ptr));
        }

        public Temporal? AtValue(H3Index cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexAtValue(this.Ptr, cell.value));
        }

        public bool Before(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BeforeTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Below(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BelowTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Temporal? CellToCenterChild(int resolution)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexCellToCenterChild(this.Ptr, resolution));
        }

        public Temporal? CellToCenterChildNext()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexCellToCenterChildNext(this.Ptr));
        }

        public Temporal? CellToChildPos(int resolution)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexCellToChildPos(this.Ptr, resolution));
        }

        public Temporal? CellToLocalIj(Temporal cell)
        {
            using var _held = MEOSHold.Of(this, cell);

            return MEOSFactory.WrapTemporal(Meos.Th3indexCellToLocalIj(this.Ptr, cell.Ptr));
        }

        public Temporal? CellToParentNext()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexCellToParentNext(this.Ptr));
        }

        public Temporal? CellToVertex(int vertex_num)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexCellToVertex(this.Ptr, vertex_num));
        }

        public Temporal? CellsToDirectedEdge(Temporal dest)
        {
            using var _held = MEOSHold.Of(this, dest);

            return MEOSFactory.WrapTemporal(Meos.Th3indexCellsToDirectedEdge(this.Ptr, dest.Ptr));
        }

        public Temporal? ChildPosToCell(Temporal parent, int resolution)
        {
            using var _held = MEOSHold.Of(this, parent);

            return MEOSFactory.WrapTemporal(Meos.Th3indexChildPosToCell(this.Ptr, parent.Ptr, resolution));
        }

        public bool Contained(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainedTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Contains(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainsTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Temporal? DirectedEdgeToBoundary()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexDirectedEdgeToBoundary(this.Ptr));
        }

        public int EDwithin(Geography gs, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EdwithinTgeoGeo(this.Ptr, gs.Ptr, dist, spheroid);
        }

        public int EDwithin(TH3Index temp2, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EdwithinTgeoTgeo(this.Ptr, temp2.Ptr, dist, spheroid);
        }

        public int EEqual(H3Index cell)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverEqTh3indexH3index(this.Ptr, cell.value);
        }

        public int EEqual(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTh3indexTh3index(this.Ptr, temp2.Ptr);
        }

        public int EEqual(H3IndexSet cells)
        {
            using var _held = MEOSHold.Of(this, cells);

            return Meos.EverEqTh3indexH3indexset(this.Ptr, cells.Ptr);
        }

        public int EIntersects(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EintersectsTgeoGeo(this.Ptr, gs.Ptr);
        }

        public int EIntersects(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EintersectsTgeoTgeo(this.Ptr, temp2.Ptr);
        }

        public int ENotEqual(H3Index cell)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverNeTh3indexH3index(this.Ptr, cell.value);
        }

        public int ENotEqual(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTh3indexTh3index(this.Ptr, temp2.Ptr);
        }

        public Temporal? EdgeLength()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexEdgeLength(this.Ptr));
        }

        public H3Index EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return new H3Index(Meos.Th3indexEndValue(this.Ptr));
        }

        public Temporal? GetBaseCellNumber()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexGetBaseCellNumber(this.Ptr));
        }

        public Temporal? GetDirectedEdgeDestination()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexGetDirectedEdgeDestination(this.Ptr));
        }

        public Temporal? GetDirectedEdgeOrigin()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexGetDirectedEdgeOrigin(this.Ptr));
        }

        public Temporal? GridDistance(Temporal dest)
        {
            using var _held = MEOSHold.Of(this, dest);

            return MEOSFactory.WrapTemporal(Meos.Th3indexGridDistance(this.Ptr, dest.Ptr));
        }

        public Temporal? IsPentagon()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexIsPentagon(this.Ptr));
        }

        public Temporal? IsResClassIii()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexIsResClassIii(this.Ptr));
        }

        public Temporal? IsValidDirectedEdge()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexIsValidDirectedEdge(this.Ptr));
        }

        public Temporal? IsValidVertex()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexIsValidVertex(this.Ptr));
        }

        public bool Left(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.LeftTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Temporal? LocalIjToCell(Temporal coord)
        {
            using var _held = MEOSHold.Of(this, coord);

            return MEOSFactory.WrapTemporal(Meos.Th3indexLocalIjToCell(this.Ptr, coord.Ptr));
        }

        public Temporal? MinusValue(H3Index cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexMinusValue(this.Ptr, cell.value));
        }

        public bool Overabove(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OveraboveTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overafter(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverafterTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overbefore(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbeforeTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overbelow(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbelowTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overlaps(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverlapsTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overleft(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverleftTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overright(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverrightTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Right(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.RightTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Same(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.SameTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public H3Index StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return new H3Index(Meos.Th3indexStartValue(this.Ptr));
        }

        public Temporal? TEqual(H3Index cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TeqTh3indexH3index(this.Ptr, cell.value));
        }

        public Temporal? TEqual(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTh3indexTh3index(this.Ptr, temp2.Ptr));
        }

        public Temporal? TNotEqual(H3Index cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TneTh3indexH3index(this.Ptr, cell.value));
        }

        public Temporal? TNotEqual(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TneTh3indexTh3index(this.Ptr, temp2.Ptr));
        }

        public Temporal? ToTbigint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexToTbigint(this.Ptr));
        }

        public Temporal? ToTgeogpoint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexToTgeogpoint(this.Ptr));
        }

        public Temporal? ToTgeompoint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexToTgeompoint(this.Ptr));
        }

        public (SpanSet?[], H3Index[]) Unnest()
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.Th3indexUnnest(this.Ptr);

            return (MEOSFactory.WrapSpanSetArray(_answered.Item1), Array.ConvertAll(_answered.Item2, v => new H3Index(v)));
        }

        public H3Index Value()
        {
            using var _held = MEOSHold.Of(this);

            return new H3Index(Meos.Th3indexValue(this.Ptr));
        }

        public H3Index? ValueAtTimestamptz(DateTime t, bool strict)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.Th3indexValueAtTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t), strict, _result))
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

        public H3Index? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.Th3indexValueN(this.Ptr, n, _result))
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

            return Array.ConvertAll(Meos.Th3indexValues(this.Ptr), v => new H3Index(v));
        }

        public Temporal? VertexToLatlng()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexVertexToLatlng(this.Ptr));
        }

        public static Temporal? AppendInstantAgg(TH3Index[] values, string interp, double maxdist, Interval maxt)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _maxt = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(maxt, _maxt, false);
                IntPtr _state = IntPtr.Zero;
                foreach (var _v in values)
                {
                    _state = Meos.TemporalAppTinstTransfn(_state, _v.Ptr, Meos.InterptypeFromString(interp), maxdist, _maxt);
                }

                return MEOSFactory.WrapTemporal(Meos.TemporalAppendFinalfn(_state));
            }
            finally
            {
                Marshal.FreeHGlobal(_maxt);
            }
        }

        public static Temporal? AppendSequenceAgg(TH3Index[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalAppTseqTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalAppendFinalfn(_state));
        }

        public static Temporal? FromBaseTemp(H3Index value, Temporal temp)
        {
            using var _held = MEOSHold.Of(temp);

            return MEOSFactory.WrapTemporal(Meos.Th3indexFromBaseTemp(value.value, temp.Ptr));
        }

        public static Temporal? FromEWKB(byte[] wkb)
            => Temporal.FromBinary(wkb);

        public static Temporal? FromEWKT(string str)
            => TH3Index.FromText(str);

        public static Temporal? FromHexEWKB(string hexwkb)
            => Temporal.FromHexWKB(hexwkb);

        public static Temporal? FromMFJSON(string mfjson)
            => MEOSFactory.WrapTemporal(Meos.Th3indexFromMfjson(mfjson));

        public static Temporal? FromText(string str)
            => MEOSFactory.WrapTemporal(Meos.Th3indexIn(str));

        public static Temporal? MergeAgg(TH3Index[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalMergeTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? TCount(TH3Index[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalTcountTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? WCount(TH3Index[] values, Interval interv)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _interv = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(interv, _interv, false);
                IntPtr _state = IntPtr.Zero;
                foreach (var _v in values)
                {
                    _state = Meos.TemporalWcountTransfn(_state, _v.Ptr, _interv);
                }

                return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
            }
            finally
            {
                Marshal.FreeHGlobal(_interv);
            }
        }

    }
}
