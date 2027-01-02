#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The TGeogPoint class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TGeogPoint : TPoint
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TGeogPoint(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int ADisjoint(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AdisjointTgeoGeo(this.Ptr, gs.Ptr);
        }

        public int ADisjoint(TGeogPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdisjointTgeoTgeo(this.Ptr, temp2.Ptr);
        }

        public int ADwithin(Geography gs, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AdwithinTgeoGeo(this.Ptr, gs.Ptr, dist, spheroid);
        }

        public int ADwithin(TGeogPoint temp2, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdwithinTgeoTgeo(this.Ptr, temp2.Ptr, dist, spheroid);
        }

        public int AEqual(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AlwaysEqTgeoGeo(this.Ptr, gs.Ptr);
        }

        public int AEqual(TGeogPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTgeoTgeo(this.Ptr, temp2.Ptr);
        }

        public int AIntersects(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AintersectsTgeoGeo(this.Ptr, gs.Ptr);
        }

        public int AIntersects(TGeogPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AintersectsTgeoTgeo(this.Ptr, temp2.Ptr);
        }

        public int ANotEqual(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AlwaysNeTgeoGeo(this.Ptr, gs.Ptr);
        }

        public int ANotEqual(TGeogPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTgeoTgeo(this.Ptr, temp2.Ptr);
        }

        public int AOverlaps(TGeogPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysOverlapsTgeoTgeo(this.Ptr, temp2.Ptr);
        }

        public int ATouches(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AtouchesTpointGeo(this.Ptr, gs.Ptr);
        }

        public bool Above(TGeogPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AboveTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Adjacent(TGeogPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdjacentTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool After(TGeogPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AfterTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Temporal? Bearing(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.BearingTpointPoint(this.Ptr, gs.Ptr));
        }

        public bool Before(TGeogPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BeforeTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Below(TGeogPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BelowTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Contained(TGeogPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainedTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Contains(TGeogPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainsTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public int EDisjoint(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EdisjointTgeoGeo(this.Ptr, gs.Ptr);
        }

        public int EDisjoint(TGeogPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EdisjointTgeoTgeo(this.Ptr, temp2.Ptr);
        }

        public int EDwithin(Geography gs, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EdwithinTgeoGeo(this.Ptr, gs.Ptr, dist, spheroid);
        }

        public int EDwithin(TGeogPoint temp2, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EdwithinTgeoTgeo(this.Ptr, temp2.Ptr, dist, spheroid);
        }

        public int EEqual(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EverEqTgeoGeo(this.Ptr, gs.Ptr);
        }

        public int EEqual(TGeogPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTgeoTgeo(this.Ptr, temp2.Ptr);
        }

        public int EIntersects(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EintersectsTgeoGeo(this.Ptr, gs.Ptr);
        }

        public int EIntersects(TGeogPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EintersectsTgeoTgeo(this.Ptr, temp2.Ptr);
        }

        public int ENotEqual(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EverNeTgeoGeo(this.Ptr, gs.Ptr);
        }

        public int ENotEqual(TGeogPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTgeoTgeo(this.Ptr, temp2.Ptr);
        }

        public int EOverlaps(TGeogPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverOverlapsTgeoTgeo(this.Ptr, temp2.Ptr);
        }

        public int ETouches(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EtouchesTpointGeo(this.Ptr, gs.Ptr);
        }

        public Temporal? GreatCircleDistance(Temporal b)
        {
            using var _held = MEOSHold.Of(this, b);

            return MEOSFactory.WrapTemporal(Meos.TgeogpointGreatCircleDistance(this.Ptr, b.Ptr));
        }

        public (Temporal?[], H3Index[]) H3indexSplit(int resolution, bool border_inc)
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.TgeogpointH3indexSplit(this.Ptr, resolution, border_inc);

            return (MEOSFactory.WrapTemporalArray(_answered.Item1), Array.ConvertAll(_answered.Item2, v => new H3Index(v)));
        }

        public double Nad(Geography gs, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.NadTgeoGeo(this.Ptr, gs.Ptr, spheroid);
        }

        public double Nad(TGeogPoint temp2, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.NadTgeoTgeo(this.Ptr, temp2.Ptr, spheroid);
        }

        public Temporal? Nai(Geography gs, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.NaiTgeoGeo(this.Ptr, gs.Ptr, spheroid));
        }

        public Temporal? Nai(TGeogPoint temp2, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.NaiTgeoTgeo(this.Ptr, temp2.Ptr, spheroid));
        }

        public bool Overabove(TGeogPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OveraboveTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overafter(TGeogPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverafterTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overbefore(TGeogPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbeforeTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overbelow(TGeogPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbelowTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overlaps(TGeogPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverlapsTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public (Temporal?[], Quadbin[]) QuadbinSplit(int resolution, bool border_inc)
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.TgeogpointQuadbinSplit(this.Ptr, resolution, border_inc);

            return (MEOSFactory.WrapTemporalArray(_answered.Item1), Array.ConvertAll(_answered.Item2, v => new Quadbin(v)));
        }

        public (Temporal?[], S2Cell[]) S2cellSplit(int resolution, bool border_inc)
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.TgeogpointS2cellSplit(this.Ptr, resolution, border_inc);

            return (MEOSFactory.WrapTemporalArray(_answered.Item1), Array.ConvertAll(_answered.Item2, v => new S2Cell(v)));
        }

        public bool Same(TGeogPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.SameTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Geo? ShortestLine(Geography gs, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapGeo(Meos.ShortestlineTgeoGeo(this.Ptr, gs.Ptr, spheroid));
        }

        public Geo? ShortestLine(TGeogPoint temp2, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapGeo(Meos.ShortestlineTgeoTgeo(this.Ptr, temp2.Ptr, spheroid));
        }

        public Temporal? TDisjoint(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TdisjointTgeoGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? TDisjoint(TGeogPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TdisjointTgeoTgeo(this.Ptr, temp2.Ptr));
        }

        public Temporal? TDistance(Geography gs, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTgeoGeo(this.Ptr, gs.Ptr, spheroid));
        }

        public Temporal? TDistance(TGeogPoint temp2, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTgeoTgeo(this.Ptr, temp2.Ptr, spheroid));
        }

        public Temporal? TDwithin(Geography gs, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TdwithinTgeoGeo(this.Ptr, gs.Ptr, dist, spheroid));
        }

        public Temporal? TDwithin(TGeogPoint temp2, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TdwithinTgeoTgeo(this.Ptr, temp2.Ptr, dist, spheroid));
        }

        public Temporal? TEqual(TGeogPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? TEqual(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TeqTgeoGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? TIntersects(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TintersectsTgeoGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? TIntersects(TGeogPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TintersectsTgeoTgeo(this.Ptr, temp2.Ptr));
        }

        public Temporal? TNotEqual(TGeogPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? TNotEqual(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TneTgeoGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? TTouches(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TtouchesTgeoGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? ToTgeography()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgeogpointToTgeography(this.Ptr));
        }

        public Temporal? ToTgeompoint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgeogpointToTgeompoint(this.Ptr));
        }

        public Temporal? ToTh3index(int resolution, bool border_inc)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgeogpointToTh3index(this.Ptr, resolution, border_inc));
        }

        public Temporal? ToTquadbin(int resolution, bool border_inc)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgeogpointToTquadbin(this.Ptr, resolution, border_inc));
        }

        public Temporal? ToTs2cell(int resolution, bool border_inc)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgeogpointToTs2cell(this.Ptr, resolution, border_inc));
        }

        public static Temporal? AppendInstantAgg(TGeogPoint[] values, string interp, double maxdist, Interval maxt)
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

        public static Temporal? AppendSequenceAgg(TGeogPoint[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalAppTseqTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalAppendFinalfn(_state));
        }

        public static Temporal? FromEWKB(byte[] wkb)
            => Temporal.FromBinary(wkb);

        public static Temporal? FromEWKT(string str)
            => TGeogPoint.FromText(str);

        public static Temporal? FromHexEWKB(string hexwkb)
            => Temporal.FromHexWKB(hexwkb);

        public static Temporal? FromMFJSON(string str)
            => MEOSFactory.WrapTemporal(Meos.TgeogpointFromMfjson(str));

        public static Temporal? FromText(string str)
            => MEOSFactory.WrapTemporal(Meos.TgeogpointIn(str));

        public static Temporal? MergeAgg(TGeogPoint[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalMergeTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? ReachabilityFilterAgg(TGeogPoint[] values, double maxspeed)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalReachabilityFilterTransfn(_state, _v.Ptr, maxspeed);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalReachabilityFilterFinalfn(_state));
        }

        public static Temporal? TCount(TGeogPoint[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalTcountTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static TemporalStats? TemporalStats(TGeogPoint[] values, int nbins)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalStatsTransfn(_state, _v.Ptr, nbins);
            }

            return MEOSFactory.WrapTemporalStats(Meos.TemporalStatsFinalfn(_state));
        }

        public static NDStats? TspatialStats(TGeogPoint[] values, int nbins)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TspatialStatsTransfn(_state, _v.Ptr, nbins);
            }

            return MEOSFactory.WrapNDStats(Meos.TspatialStatsFinalfn(_state));
        }

        public static Temporal? WCount(TGeogPoint[] values, Interval interv)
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
