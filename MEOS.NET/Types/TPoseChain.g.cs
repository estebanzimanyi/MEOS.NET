#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The TPoseChain class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TPoseChain : TSpatial
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TPoseChain(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int AEqual(PoseChain posechain)
        {
            using var _held = MEOSHold.Of(this, posechain);

            return Meos.AlwaysEqTposechainPosechain(this.Ptr, posechain.Ptr);
        }

        public int AEqual(TPoseChain temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTposechainTposechain(this.Ptr, temp2.Ptr);
        }

        public int ANotEqual(PoseChain posechain)
        {
            using var _held = MEOSHold.Of(this, posechain);

            return Meos.AlwaysNeTposechainPosechain(this.Ptr, posechain.Ptr);
        }

        public int ANotEqual(TPoseChain temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTposechainTposechain(this.Ptr, temp2.Ptr);
        }

        public int AOverlaps(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AlwaysOverlapsTposechainStbox(this.Ptr, bbox.Ptr);
        }

        public bool Above(TPoseChain temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AboveTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Adjacent(TPoseChain temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdjacentTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool After(TPoseChain temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AfterTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public string AsGeoPose(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TposechainAsGeopose(this.Ptr, maxdd);
        }

        public Temporal? AtStbox(STBox bbox, bool border_inc)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return MEOSFactory.WrapTemporal(Meos.TposechainAtStbox(this.Ptr, bbox.Ptr, border_inc));
        }

        public Temporal? AtValue(PoseChain pc)
        {
            using var _held = MEOSHold.Of(this, pc);

            return MEOSFactory.WrapTemporal(Meos.TposechainAtValue(this.Ptr, pc.Ptr));
        }

        public bool Back(TPoseChain temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BackTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Before(TPoseChain temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BeforeTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Below(TPoseChain temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BelowTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Contained(TPoseChain temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainedTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Contains(TPoseChain temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainsTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public int EEqual(PoseChain posechain)
        {
            using var _held = MEOSHold.Of(this, posechain);

            return Meos.EverEqTposechainPosechain(this.Ptr, posechain.Ptr);
        }

        public int EEqual(TPoseChain temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTposechainTposechain(this.Ptr, temp2.Ptr);
        }

        public int ENotEqual(PoseChain posechain)
        {
            using var _held = MEOSHold.Of(this, posechain);

            return Meos.EverNeTposechainPosechain(this.Ptr, posechain.Ptr);
        }

        public int ENotEqual(TPoseChain temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTposechainTposechain(this.Ptr, temp2.Ptr);
        }

        public int EOverlaps(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.EverOverlapsTposechainStbox(this.Ptr, bbox.Ptr);
        }

        public PoseChain? EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPoseChain(Meos.TposechainEndValue(this.Ptr));
        }

        public bool Front(TPoseChain temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.FrontTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Left(TPoseChain temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.LeftTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Temporal? MinusStbox(STBox bbox, bool border_inc)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return MEOSFactory.WrapTemporal(Meos.TposechainMinusStbox(this.Ptr, bbox.Ptr, border_inc));
        }

        public Temporal? MinusValue(PoseChain pc)
        {
            using var _held = MEOSHold.Of(this, pc);

            return MEOSFactory.WrapTemporal(Meos.TposechainMinusValue(this.Ptr, pc.Ptr));
        }

        public double Nad(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.NadTposechainGeo(this.Ptr, gs.Ptr);
        }

        public double Nad(PoseChain pc)
        {
            using var _held = MEOSHold.Of(this, pc);

            return Meos.NadTposechainPosechain(this.Ptr, pc.Ptr);
        }

        public double Nad(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.NadTposechainStbox(this.Ptr, bbox.Ptr);
        }

        public double Nad(TPoseChain temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.NadTposechainTposechain(this.Ptr, temp2.Ptr);
        }

        public double Nad(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.NadTposechainGeo(this.Ptr, gs.Ptr);
        }

        public double Nad(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.NadTposechainGeo(this.Ptr, gs.Ptr);
        }

        public Temporal? Nai(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.NaiTposechainGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? Nai(PoseChain pc)
        {
            using var _held = MEOSHold.Of(this, pc);

            return MEOSFactory.WrapTemporal(Meos.NaiTposechainPosechain(this.Ptr, pc.Ptr));
        }

        public Temporal? Nai(TPoseChain temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.NaiTposechainTposechain(this.Ptr, temp2.Ptr));
        }

        public Temporal? Nai(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.NaiTposechainGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? Nai(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.NaiTposechainGeo(this.Ptr, gs.Ptr));
        }

        public int NumPoses()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TposechainNumPoses(this.Ptr);
        }

        public bool Overabove(TPoseChain temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OveraboveTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overafter(TPoseChain temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverafterTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overback(TPoseChain temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbackTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overbefore(TPoseChain temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbeforeTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overbelow(TPoseChain temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbelowTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overfront(TPoseChain temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverfrontTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overlaps(TPoseChain temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverlapsTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overleft(TPoseChain temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverleftTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overright(TPoseChain temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverrightTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Right(TPoseChain temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.RightTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Temporal? Rotate(double angle, double x0, double y0)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TposechainRotate(this.Ptr, angle, x0, y0));
        }

        public Temporal? RotateX(double angle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TposechainRotateX(this.Ptr, angle));
        }

        public Temporal? RotateY(double angle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TposechainRotateY(this.Ptr, angle));
        }

        public Temporal? RotateZ(double angle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TposechainRotateZ(this.Ptr, angle));
        }

        public bool Same(TPoseChain temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.SameTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Geo? ShortestLine(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapGeo(Meos.ShortestlineTposechainGeo(this.Ptr, gs.Ptr));
        }

        public Geo? ShortestLine(PoseChain pc)
        {
            using var _held = MEOSHold.Of(this, pc);

            return MEOSFactory.WrapGeo(Meos.ShortestlineTposechainPosechain(this.Ptr, pc.Ptr));
        }

        public Geo? ShortestLine(TPoseChain temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapGeo(Meos.ShortestlineTposechainTposechain(this.Ptr, temp2.Ptr));
        }

        public Geo? ShortestLine(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapGeo(Meos.ShortestlineTposechainGeo(this.Ptr, gs.Ptr));
        }

        public Geo? ShortestLine(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapGeo(Meos.ShortestlineTposechainGeo(this.Ptr, gs.Ptr));
        }

        public PoseChain? StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPoseChain(Meos.TposechainStartValue(this.Ptr));
        }

        public Temporal? TDistance(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTposechainGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? TDistance(PoseChain pc)
        {
            using var _held = MEOSHold.Of(this, pc);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTposechainPosechain(this.Ptr, pc.Ptr));
        }

        public Temporal? TDistance(TPoseChain temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTposechainTposechain(this.Ptr, temp2.Ptr));
        }

        public Temporal? TDistance(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTposechainGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? TDistance(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTposechainGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? TEqual(PoseChain posechain)
        {
            using var _held = MEOSHold.Of(this, posechain);

            return MEOSFactory.WrapTemporal(Meos.TeqTposechainPosechain(this.Ptr, posechain.Ptr));
        }

        public Temporal? TEqual(TPoseChain temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? TNotEqual(PoseChain posechain)
        {
            using var _held = MEOSHold.Of(this, posechain);

            return MEOSFactory.WrapTemporal(Meos.TneTposechainPosechain(this.Ptr, posechain.Ptr));
        }

        public Temporal? TNotEqual(TPoseChain temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? ToTgeogpoint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TposechainToTgeogpoint(this.Ptr));
        }

        public Temporal? ToTgeompoint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TposechainToTgeompoint(this.Ptr));
        }

        public Temporal? ToTpose()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TposechainToTpose(this.Ptr));
        }

        public Temporal? Translate(double deltax, double deltay, double deltaz)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TposechainTranslate(this.Ptr, deltax, deltay, deltaz));
        }

        public (SpanSet?[], PoseChain?[]) Unnest()
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.TposechainUnnest(this.Ptr);

            return (MEOSFactory.WrapSpanSetArray(_answered.Item1), MEOSFactory.WrapPoseChainArray(_answered.Item2));
        }

        public PoseChain? Value()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPoseChain(Meos.TposechainValue(this.Ptr));
        }

        public PoseChain? ValueAtTimestamp(DateTime t, bool strict)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TposechainValueAtTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t), strict, _result))
                {
                    return null;
                }

                return MEOSFactory.WrapPoseChain(Marshal.ReadIntPtr(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public PoseChain? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TposechainValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return MEOSFactory.WrapPoseChain(Marshal.ReadIntPtr(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public PoseChain?[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPoseChainArray(Meos.TposechainValues(this.Ptr));
        }

        public static Temporal? AppendInstantAgg(TPoseChain[] values, string interp, double maxdist, Interval maxt)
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

        public static Temporal? AppendSequenceAgg(TPoseChain[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalAppTseqTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalAppendFinalfn(_state));
        }

        public static string AsGeoPoseArray(Temporal[] temparr, int maxdd)
        {
            using var _held = MEOSHold.Of([.. temparr]);

            IntPtr[] _temparrValues = new IntPtr[temparr.Length];
            for (int i = 0; i < temparr.Length; i++)
            {
                _temparrValues[i] = temparr[i].Ptr;
            }

            GCHandle _temparr = GCHandle.Alloc(_temparrValues, GCHandleType.Pinned);
            try
            {
                return Meos.TposechainarrAsGeopose(_temparr.AddrOfPinnedObject(), temparr.Length, maxdd);
            }
            finally
            {
                _temparr.Free();
            }
        }

        public static Temporal? FromBaseTemp(PoseChain pc, Temporal temp)
        {
            using var _held = MEOSHold.Of(pc, temp);

            return MEOSFactory.WrapTemporal(Meos.TposechainFromBaseTemp(pc.Ptr, temp.Ptr));
        }

        public static Temporal? FromEWKB(byte[] wkb)
            => Temporal.FromBinary(wkb);

        public static Temporal? FromEWKT(string str)
            => TPoseChain.FromText(str);

        public static Temporal? FromGeoPose(string json)
            => MEOSFactory.WrapTemporal(Meos.TposechainFromGeopose(json));

        public static Temporal? FromHexEWKB(string hexwkb)
            => Temporal.FromHexWKB(hexwkb);

        public static Temporal? FromMFJSON(string mfjson)
            => MEOSFactory.WrapTemporal(Meos.TposechainFromMfjson(mfjson));

        public static Temporal? FromText(string str)
            => MEOSFactory.WrapTemporal(Meos.TposechainIn(str));

        public static Temporal? MergeAgg(TPoseChain[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalMergeTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? TCount(TPoseChain[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalTcountTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static TemporalStats? TemporalStats(TPoseChain[] values, int nbins)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalStatsTransfn(_state, _v.Ptr, nbins);
            }

            return MEOSFactory.WrapTemporalStats(Meos.TemporalStatsFinalfn(_state));
        }

        public static NDStats? TspatialStats(TPoseChain[] values, int nbins)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TspatialStatsTransfn(_state, _v.Ptr, nbins);
            }

            return MEOSFactory.WrapNDStats(Meos.TspatialStatsFinalfn(_state));
        }

        public static Temporal? WCount(TPoseChain[] values, Interval interv)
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
