#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The TS2Cell class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TS2Cell : TCellIndex
    {
        internal TS2Cell(IntPtr ptr, MEOSHandle? owner = null) : base(ptr, owner) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int AEqual(S2CellSet cells)
        {
            using var _held = MEOSHold.Of(this, cells);

            return Meos.AlwaysEqTs2cellS2cellset(this.Ptr, cells.Ptr);
        }

        public int AEqual(S2Cell cell)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysEqTs2cellS2cell(this.Ptr, cell.value);
        }

        public int AEqual(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTs2cellTs2cell(this.Ptr, temp2.Ptr);
        }

        public int ANotEqual(S2Cell cell)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysNeTs2cellS2cell(this.Ptr, cell.value);
        }

        public int ANotEqual(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTs2cellTs2cell(this.Ptr, temp2.Ptr);
        }

        public bool Above(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AboveTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Adjacent(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdjacentTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool After(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AfterTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Temporal? AtValue(S2Cell cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Ts2cellAtValue(this.Ptr, cell.value));
        }

        public bool Before(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BeforeTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Below(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BelowTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Temporal? CellToToken()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Ts2cellCellToToken(this.Ptr));
        }

        public bool Contained(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainedTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Contains(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainsTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public int EDwithin(Geography gs, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EdwithinTgeoGeo(this.Ptr, gs.Ptr, dist, spheroid);
        }

        public int EDwithin(TS2Cell temp2, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EdwithinTgeoTgeo(this.Ptr, temp2.Ptr, dist, spheroid);
        }

        public int EEqual(S2CellSet cells)
        {
            using var _held = MEOSHold.Of(this, cells);

            return Meos.EverEqTs2cellS2cellset(this.Ptr, cells.Ptr);
        }

        public int EEqual(S2Cell cell)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverEqTs2cellS2cell(this.Ptr, cell.value);
        }

        public int EEqual(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTs2cellTs2cell(this.Ptr, temp2.Ptr);
        }

        public int EIntersects(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EintersectsTgeoGeo(this.Ptr, gs.Ptr);
        }

        public int EIntersects(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EintersectsTgeoTgeo(this.Ptr, temp2.Ptr);
        }

        public int ENotEqual(S2Cell cell)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverNeTs2cellS2cell(this.Ptr, cell.value);
        }

        public int ENotEqual(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTs2cellTs2cell(this.Ptr, temp2.Ptr);
        }

        public S2Cell EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return new S2Cell(Meos.Ts2cellEndValue(this.Ptr));
        }

        public Temporal? GridDistance(Temporal dest)
        {
            using var _held = MEOSHold.Of(this, dest);

            return MEOSFactory.WrapTemporal(Meos.Ts2cellGridDistance(this.Ptr, dest.Ptr));
        }

        public bool Left(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.LeftTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Temporal? MinusValue(S2Cell cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Ts2cellMinusValue(this.Ptr, cell.value));
        }

        public bool Overabove(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OveraboveTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overafter(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverafterTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overbefore(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbeforeTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overbelow(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbelowTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overlaps(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverlapsTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overleft(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverleftTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overright(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverrightTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Right(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.RightTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Same(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.SameTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public S2Cell StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return new S2Cell(Meos.Ts2cellStartValue(this.Ptr));
        }

        public Temporal? TEqual(S2Cell cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TeqTs2cellS2cell(this.Ptr, cell.value));
        }

        public Temporal? TEqual(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTs2cellTs2cell(this.Ptr, temp2.Ptr));
        }

        public Temporal? TNotEqual(S2Cell cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TneTs2cellS2cell(this.Ptr, cell.value));
        }

        public Temporal? TNotEqual(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TneTs2cellTs2cell(this.Ptr, temp2.Ptr));
        }

        public Temporal? ToTbigint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Ts2cellToTbigint(this.Ptr));
        }

        public Temporal? ToTgeompoint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Ts2cellToTgeompoint(this.Ptr));
        }

        public (SpanSet?[], S2Cell[]) Unnest()
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.Ts2cellUnnest(this.Ptr);

            return (MEOSFactory.WrapSpanSetArray(_answered.Item1), Array.ConvertAll(_answered.Item2, v => new S2Cell(v)));
        }

        public S2Cell Value()
        {
            using var _held = MEOSHold.Of(this);

            return new S2Cell(Meos.Ts2cellValue(this.Ptr));
        }

        public S2Cell? ValueAtTimestamptz(DateTime t, bool strict)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.Ts2cellValueAtTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t), strict, _result))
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

        public S2Cell? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.Ts2cellValueN(this.Ptr, n, _result))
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

            return Array.ConvertAll(Meos.Ts2cellValues(this.Ptr), v => new S2Cell(v));
        }

        public static Temporal? AppendInstantAgg(TS2Cell[] values, string interp, double maxdist, Interval maxt)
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

        public static Temporal? AppendSequenceAgg(TS2Cell[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalAppTseqTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalAppendFinalfn(_state));
        }

        public static Temporal? FromBaseTemp(S2Cell value, Temporal temp)
        {
            using var _held = MEOSHold.Of(temp);

            return MEOSFactory.WrapTemporal(Meos.Ts2cellFromBaseTemp(value.value, temp.Ptr));
        }

        public static Temporal? FromEWKB(byte[] wkb)
            => Temporal.FromBinary(wkb);

        public static Temporal? FromEWKT(string str)
            => TS2Cell.FromText(str);

        public static Temporal? FromHexEWKB(string hexwkb)
            => Temporal.FromHexWKB(hexwkb);

        public static Temporal? FromMFJSON(string mfjson)
            => MEOSFactory.WrapTemporal(Meos.Ts2cellFromMfjson(mfjson));

        public static Temporal? FromText(string str)
            => MEOSFactory.WrapTemporal(Meos.Ts2cellIn(str));

        public static Temporal? MergeAgg(TS2Cell[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalMergeTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? TCount(TS2Cell[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalTcountTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? WCount(TS2Cell[] values, Interval interv)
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
