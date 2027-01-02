#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The TNPoint class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TNPoint : TSpatial
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TNPoint(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int AEqual(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return Meos.AlwaysEqTnpointNpoint(this.Ptr, np.Ptr);
        }

        public int AEqual(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTnpointTnpoint(this.Ptr, temp2.Ptr);
        }

        public int ANotEqual(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return Meos.AlwaysNeTnpointNpoint(this.Ptr, np.Ptr);
        }

        public int ANotEqual(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTnpointTnpoint(this.Ptr, temp2.Ptr);
        }

        public int AOverlaps(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AlwaysOverlapsTnpointStbox(this.Ptr, bbox.Ptr);
        }

        public int AOverlaps(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysOverlapsTnpointTnpoint(this.Ptr, temp2.Ptr);
        }

        public bool Above(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AboveTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Adjacent(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdjacentTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool After(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AfterTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Temporal? AtGeometry(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TnpointAtGeom(this.Ptr, gs.Ptr));
        }

        public Temporal? AtStbox(STBox bbox, bool border_inc)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return MEOSFactory.WrapTemporal(Meos.TnpointAtStbox(this.Ptr, bbox.Ptr, border_inc));
        }

        public Temporal? AtValue(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return MEOSFactory.WrapTemporal(Meos.TnpointAtNpoint(this.Ptr, np.Ptr));
        }

        public new Temporal? AtValues(Set s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapTemporal(Meos.TnpointAtNpointset(this.Ptr, s.Ptr));
        }

        public bool Before(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BeforeTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Below(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BelowTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Contained(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainedTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool ContainedRid(BigIntSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedRidTnpointBigintset(this.Ptr, s.Ptr);
        }

        public bool ContainedRid(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainedRidTnpointTnpoint(this.Ptr, temp2.Ptr);
        }

        public bool Contains(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainsTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool ContainsRid(long rid)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.ContainsRidTnpointBigint(this.Ptr, rid);
        }

        public bool ContainsRid(BigIntSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainsRidTnpointBigintset(this.Ptr, s.Ptr);
        }

        public bool ContainsRid(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return Meos.ContainsRidTnpointNpoint(this.Ptr, np.Ptr);
        }

        public bool ContainsRid(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainsRidTnpointTnpoint(this.Ptr, temp2.Ptr);
        }

        public Temporal? CumulativeLength()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TnpointCumulativeLength(this.Ptr));
        }

        public int EEqual(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return Meos.EverEqTnpointNpoint(this.Ptr, np.Ptr);
        }

        public int EEqual(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTnpointTnpoint(this.Ptr, temp2.Ptr);
        }

        public int ENotEqual(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return Meos.EverNeTnpointNpoint(this.Ptr, np.Ptr);
        }

        public int ENotEqual(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTnpointTnpoint(this.Ptr, temp2.Ptr);
        }

        public int EOverlaps(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.EverOverlapsTnpointStbox(this.Ptr, bbox.Ptr);
        }

        public int EOverlaps(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverOverlapsTnpointTnpoint(this.Ptr, temp2.Ptr);
        }

        public NPoint? EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapNPoint(Meos.TnpointEndValue(this.Ptr));
        }

        public bool Left(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.LeftTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public double Length()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TnpointLength(this.Ptr);
        }

        public Temporal? MinusGeometry(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TnpointMinusGeom(this.Ptr, gs.Ptr));
        }

        public Temporal? MinusStbox(STBox bbox, bool border_inc)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return MEOSFactory.WrapTemporal(Meos.TnpointMinusStbox(this.Ptr, bbox.Ptr, border_inc));
        }

        public Temporal? MinusValue(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return MEOSFactory.WrapTemporal(Meos.TnpointMinusNpoint(this.Ptr, np.Ptr));
        }

        public new Temporal? MinusValues(Set s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapTemporal(Meos.TnpointMinusNpointset(this.Ptr, s.Ptr));
        }

        public double Nad(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.NadTnpointGeo(this.Ptr, gs.Ptr);
        }

        public double Nad(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return Meos.NadTnpointNpoint(this.Ptr, np.Ptr);
        }

        public double Nad(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.NadTnpointStbox(this.Ptr, bbox.Ptr);
        }

        public double Nad(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.NadTnpointTnpoint(this.Ptr, temp2.Ptr);
        }

        public Temporal? Nai(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.NaiTnpointGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? Nai(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return MEOSFactory.WrapTemporal(Meos.NaiTnpointNpoint(this.Ptr, np.Ptr));
        }

        public Temporal? Nai(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.NaiTnpointTnpoint(this.Ptr, temp2.Ptr));
        }

        public bool Overabove(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OveraboveTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overafter(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverafterTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overbefore(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbeforeTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overbelow(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbelowTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overlaps(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverlapsTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool OverlapsRid(BigIntSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverlapsRidTnpointBigintset(this.Ptr, s.Ptr);
        }

        public bool OverlapsRid(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverlapsRidTnpointTnpoint(this.Ptr, temp2.Ptr);
        }

        public bool Overleft(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverleftTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overright(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverrightTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public NSegment?[] Positions()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapNSegmentArray(Meos.TnpointPositions(this.Ptr));
        }

        public bool Right(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.RightTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public long Route()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TnpointRoute(this.Ptr);
        }

        public Set? Routes()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.TnpointRoutes(this.Ptr));
        }

        public bool Same(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.SameTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool SameRid(long rid)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.SameRidTnpointBigint(this.Ptr, rid);
        }

        public bool SameRid(BigIntSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.SameRidTnpointBigintset(this.Ptr, s.Ptr);
        }

        public bool SameRid(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return Meos.SameRidTnpointNpoint(this.Ptr, np.Ptr);
        }

        public bool SameRid(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.SameRidTnpointTnpoint(this.Ptr, temp2.Ptr);
        }

        public Geo? ShortestLine(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapGeo(Meos.ShortestlineTnpointGeo(this.Ptr, gs.Ptr));
        }

        public Geo? ShortestLine(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return MEOSFactory.WrapGeo(Meos.ShortestlineTnpointNpoint(this.Ptr, np.Ptr));
        }

        public Geo? ShortestLine(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapGeo(Meos.ShortestlineTnpointTnpoint(this.Ptr, temp2.Ptr));
        }

        public Temporal? Speed()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TnpointSpeed(this.Ptr));
        }

        public NPoint? StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapNPoint(Meos.TnpointStartValue(this.Ptr));
        }

        public Temporal? TDistance(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTnpointNpoint(this.Ptr, np.Ptr));
        }

        public Temporal? TDistance(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTnpointGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? TDistance(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTnpointTnpoint(this.Ptr, temp2.Ptr));
        }

        public Temporal? TEqual(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return MEOSFactory.WrapTemporal(Meos.TeqTnpointNpoint(this.Ptr, np.Ptr));
        }

        public Temporal? TEqual(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? TNotEqual(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return MEOSFactory.WrapTemporal(Meos.TneTnpointNpoint(this.Ptr, np.Ptr));
        }

        public Temporal? TNotEqual(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? ToTgeogpoint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TnpointToTgeogpoint(this.Ptr));
        }

        public Temporal? ToTgeompoint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TnpointToTgeompoint(this.Ptr));
        }

        public Geo? Trajectory()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.TnpointTrajectory(this.Ptr));
        }

        public Geo? TwCentroid()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.TnpointTwcentroid(this.Ptr));
        }

        public (SpanSet?[], NPoint?[]) Unnest()
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.TnpointUnnest(this.Ptr);

            return (MEOSFactory.WrapSpanSetArray(_answered.Item1), MEOSFactory.WrapNPointArray(_answered.Item2));
        }

        public NPoint? Value()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapNPoint(Meos.TnpointValue(this.Ptr));
        }

        public NPoint? ValueAtTimestamp(DateTime t, bool strict)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _value = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TnpointValueAtTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t), strict, _value))
                {
                    return null;
                }

                return MEOSFactory.WrapNPoint(Marshal.ReadIntPtr(_value));
            }
            finally
            {
                Marshal.FreeHGlobal(_value);
            }
        }

        public NPoint? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TnpointValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return MEOSFactory.WrapNPoint(Marshal.ReadIntPtr(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public NPoint?[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapNPointArray(Meos.TnpointValues(this.Ptr));
        }

        public static Temporal? AppendInstantAgg(TNPoint[] values, string interp, double maxdist, Interval maxt)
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

        public static Temporal? AppendSequenceAgg(TNPoint[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalAppTseqTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalAppendFinalfn(_state));
        }

        public static Temporal? FromBaseTemp(NPoint np, Temporal temp)
        {
            using var _held = MEOSHold.Of(np, temp);

            return MEOSFactory.WrapTemporal(Meos.TnpointFromBaseTemp(np.Ptr, temp.Ptr));
        }

        public static Temporal? FromEWKB(byte[] wkb)
            => Temporal.FromBinary(wkb);

        public static Temporal? FromEWKT(string str)
            => TNPoint.FromText(str);

        public static Temporal? FromHexEWKB(string hexwkb)
            => Temporal.FromHexWKB(hexwkb);

        public static Temporal? FromMFJSON(string mfjson)
            => MEOSFactory.WrapTemporal(Meos.TnpointFromMfjson(mfjson));

        public static Temporal? FromText(string str)
            => MEOSFactory.WrapTemporal(Meos.TnpointIn(str));

        public static Temporal? MergeAgg(TNPoint[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalMergeTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? TCentroid(TNPoint[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TnpointTcentroidTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TpointTcentroidFinalfn(_state));
        }

        public static Temporal? TCount(TNPoint[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalTcountTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static TemporalStats? TemporalStats(TNPoint[] values, int nbins)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalStatsTransfn(_state, _v.Ptr, nbins);
            }

            return MEOSFactory.WrapTemporalStats(Meos.TemporalStatsFinalfn(_state));
        }

        public static NDStats? TspatialStats(TNPoint[] values, int nbins)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TspatialStatsTransfn(_state, _v.Ptr, nbins);
            }

            return MEOSFactory.WrapNDStats(Meos.TspatialStatsFinalfn(_state));
        }

        public static Temporal? WCount(TNPoint[] values, Interval interv)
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
