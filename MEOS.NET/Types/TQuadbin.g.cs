#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The TQuadbin class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TQuadbin : TCellIndex
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TQuadbin(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int AEqual(QuadbinSet cells)
        {
            using var _held = MEOSHold.Of(this, cells);

            return Meos.AlwaysEqTquadbinQuadbinset(this.Ptr, cells.Ptr);
        }

        public int AEqual(Quadbin cell)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysEqTquadbinQuadbin(this.Ptr, cell.value);
        }

        public int AEqual(TQuadbin temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTquadbinTquadbin(this.Ptr, temp2.Ptr);
        }

        public int ANotEqual(Quadbin cell)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysNeTquadbinQuadbin(this.Ptr, cell.value);
        }

        public int ANotEqual(TQuadbin temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTquadbinTquadbin(this.Ptr, temp2.Ptr);
        }

        public int AOverlaps(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AlwaysOverlapsTcellindexStbox(this.Ptr, bbox.Ptr);
        }

        public bool Above(TQuadbin temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AboveTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Adjacent(TQuadbin temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdjacentTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool After(TQuadbin temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AfterTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Temporal? AtValue(Quadbin cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TquadbinAtValue(this.Ptr, cell.value));
        }

        public bool Before(TQuadbin temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BeforeTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Below(TQuadbin temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BelowTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Temporal? CellToQuadkey()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TquadbinCellToQuadkey(this.Ptr));
        }

        public bool Contained(TQuadbin temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainedTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Contains(TQuadbin temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainsTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public int EDwithin(Geometry gs, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EdwithinTgeoGeo(this.Ptr, gs.Ptr, dist, spheroid);
        }

        public int EDwithin(TQuadbin temp2, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EdwithinTgeoTgeo(this.Ptr, temp2.Ptr, dist, spheroid);
        }

        public int EEqual(QuadbinSet cells)
        {
            using var _held = MEOSHold.Of(this, cells);

            return Meos.EverEqTquadbinQuadbinset(this.Ptr, cells.Ptr);
        }

        public int EEqual(Quadbin cell)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverEqTquadbinQuadbin(this.Ptr, cell.value);
        }

        public int EEqual(TQuadbin temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTquadbinTquadbin(this.Ptr, temp2.Ptr);
        }

        public int EIntersects(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EintersectsTgeoGeo(this.Ptr, gs.Ptr);
        }

        public int EIntersects(TQuadbin temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EintersectsTgeoTgeo(this.Ptr, temp2.Ptr);
        }

        public int ENotEqual(Quadbin cell)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverNeTquadbinQuadbin(this.Ptr, cell.value);
        }

        public int ENotEqual(TQuadbin temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTquadbinTquadbin(this.Ptr, temp2.Ptr);
        }

        public int EOverlaps(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.EverOverlapsTcellindexStbox(this.Ptr, bbox.Ptr);
        }

        public Quadbin EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return new Quadbin(Meos.TquadbinEndValue(this.Ptr));
        }

        public Temporal? GridDistance(Temporal dest)
        {
            using var _held = MEOSHold.Of(this, dest);

            return MEOSFactory.WrapTemporal(Meos.TquadbinGridDistance(this.Ptr, dest.Ptr));
        }

        public bool Left(TQuadbin temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.LeftTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Temporal? MinusValue(Quadbin cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TquadbinMinusValue(this.Ptr, cell.value));
        }

        public bool Overabove(TQuadbin temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OveraboveTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overafter(TQuadbin temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverafterTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overbefore(TQuadbin temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbeforeTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overbelow(TQuadbin temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbelowTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overlaps(TQuadbin temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverlapsTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overleft(TQuadbin temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverleftTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overright(TQuadbin temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverrightTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Right(TQuadbin temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.RightTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Same(TQuadbin temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.SameTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Quadbin StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return new Quadbin(Meos.TquadbinStartValue(this.Ptr));
        }

        public Temporal? TEqual(Quadbin cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TeqTquadbinQuadbin(this.Ptr, cell.value));
        }

        public Temporal? TEqual(TQuadbin temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? TNotEqual(Quadbin cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TneTquadbinQuadbin(this.Ptr, cell.value));
        }

        public Temporal? TNotEqual(TQuadbin temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? ToTbigint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TquadbinToTbigint(this.Ptr));
        }

        public Temporal? ToTgeogpoint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TquadbinToTgeogpoint(this.Ptr));
        }

        public (SpanSet?[], Quadbin[]) Unnest()
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.TquadbinUnnest(this.Ptr);

            return (MEOSFactory.WrapSpanSetArray(_answered.Item1), Array.ConvertAll(_answered.Item2, v => new Quadbin(v)));
        }

        public Quadbin Value()
        {
            using var _held = MEOSHold.Of(this);

            return new Quadbin(Meos.TquadbinValue(this.Ptr));
        }

        public Quadbin? ValueAtTimestamp(DateTime t, bool strict)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TquadbinValueAtTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t), strict, _result))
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

        public Quadbin? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TquadbinValueN(this.Ptr, n, _result))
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

            return Array.ConvertAll(Meos.TquadbinValues(this.Ptr), v => new Quadbin(v));
        }

        public static Temporal? AppendInstantAgg(TQuadbin[] values, string interp, double maxdist, Interval maxt)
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

        public static Temporal? AppendSequenceAgg(TQuadbin[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalAppTseqTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalAppendFinalfn(_state));
        }

        public static Temporal? FromBaseTemp(Quadbin value, Temporal temp)
        {
            using var _held = MEOSHold.Of(temp);

            return MEOSFactory.WrapTemporal(Meos.TquadbinFromBaseTemp(value.value, temp.Ptr));
        }

        public static Temporal? FromEWKB(byte[] wkb)
            => Temporal.FromBinary(wkb);

        public static Temporal? FromEWKT(string str)
            => TQuadbin.FromText(str);

        public static Temporal? FromHexEWKB(string hexwkb)
            => Temporal.FromHexWKB(hexwkb);

        public static Temporal? FromMFJSON(string mfjson)
            => MEOSFactory.WrapTemporal(Meos.TquadbinFromMfjson(mfjson));

        public static Temporal? FromText(string str)
            => MEOSFactory.WrapTemporal(Meos.TquadbinIn(str));

        public static Temporal? MergeAgg(TQuadbin[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalMergeTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? TCount(TQuadbin[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalTcountTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? WCount(TQuadbin[] values, Interval interv)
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
