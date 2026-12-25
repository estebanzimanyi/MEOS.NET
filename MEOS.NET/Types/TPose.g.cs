#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The TPose class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TPose : TSpatial
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TPose(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int AEqual(Pose pose)
        {
            using var _held = MEOSHold.Of(this, pose);

            return Meos.AlwaysEqTposePose(this.Ptr, pose.Ptr);
        }

        public int AEqual(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTposeTpose(this.Ptr, temp2.Ptr);
        }

        public int ANotEqual(Pose pose)
        {
            using var _held = MEOSHold.Of(this, pose);

            return Meos.AlwaysNeTposePose(this.Ptr, pose.Ptr);
        }

        public int ANotEqual(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTposeTpose(this.Ptr, temp2.Ptr);
        }

        public int AOverlaps(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AlwaysOverlapsTposeStbox(this.Ptr, bbox.Ptr);
        }

        public int AOverlaps(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysOverlapsTposeTpose(this.Ptr, temp2.Ptr);
        }

        public bool Above(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AboveTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Adjacent(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdjacentTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool After(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AfterTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Temporal? AngularSpeed()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TposeAngularSpeed(this.Ptr));
        }

        public Temporal? ApplyGeo(Geo body)
        {
            using var _held = MEOSHold.Of(this, body);

            return MEOSFactory.WrapTemporal(Meos.TposeApplyGeo(this.Ptr, body.Ptr));
        }

        public string AsGeoPose(int conformance, int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TposeAsGeopose(this.Ptr, conformance, maxdd);
        }

        public string AsGeoPoseStream(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TposeAsGeoposeStream(this.Ptr, maxdd);
        }

        public string AsGeoPoseStreamElement(Temporal inst, int maxdd)
        {
            using var _held = MEOSHold.Of(this, inst);

            return Meos.TposeAsGeoposeStreamElement(this.Ptr, inst.Ptr, maxdd);
        }

        public string AsGeoPoseStreamHeader(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TposeAsGeoposeStreamHeader(this.Ptr, maxdd);
        }

        public Temporal? AtElevation(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapTemporal(Meos.TposeAtElevation(this.Ptr, s.Ptr));
        }

        public Temporal? AtGeometry(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TposeAtGeom(this.Ptr, gs.Ptr));
        }

        public Temporal? AtStbox(STBox bbox, bool border_inc)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return MEOSFactory.WrapTemporal(Meos.TposeAtStbox(this.Ptr, bbox.Ptr, border_inc));
        }

        public Temporal? AtValue(Pose pose)
        {
            using var _held = MEOSHold.Of(this, pose);

            return MEOSFactory.WrapTemporal(Meos.TposeAtPose(this.Ptr, pose.Ptr));
        }

        public bool Back(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BackTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Before(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BeforeTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Below(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BelowTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Temporal? ComposePose(Pose frame)
        {
            using var _held = MEOSHold.Of(this, frame);

            return MEOSFactory.WrapTemporal(Meos.TposeComposePose(this.Ptr, frame.Ptr));
        }

        public Temporal? ComposeTpose(Temporal frame)
        {
            using var _held = MEOSHold.Of(this, frame);

            return MEOSFactory.WrapTemporal(Meos.TposeComposeTpose(this.Ptr, frame.Ptr));
        }

        public bool Contained(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainedTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Contains(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainsTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public int EDwithin(Geography gs, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EdwithinTgeoGeo(this.Ptr, gs.Ptr, dist, spheroid);
        }

        public int EDwithin(Geometry gs, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EdwithinTgeoGeo(this.Ptr, gs.Ptr, dist, spheroid);
        }

        public int EDwithin(TPose temp2, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EdwithinTgeoTgeo(this.Ptr, temp2.Ptr, dist, spheroid);
        }

        public int EEqual(Pose pose)
        {
            using var _held = MEOSHold.Of(this, pose);

            return Meos.EverEqTposePose(this.Ptr, pose.Ptr);
        }

        public int EEqual(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTposeTpose(this.Ptr, temp2.Ptr);
        }

        public int EIntersects(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EintersectsTgeoGeo(this.Ptr, gs.Ptr);
        }

        public int EIntersects(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EintersectsTgeoGeo(this.Ptr, gs.Ptr);
        }

        public int EIntersects(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EintersectsTgeoTgeo(this.Ptr, temp2.Ptr);
        }

        public int ENotEqual(Pose pose)
        {
            using var _held = MEOSHold.Of(this, pose);

            return Meos.EverNeTposePose(this.Ptr, pose.Ptr);
        }

        public int ENotEqual(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTposeTpose(this.Ptr, temp2.Ptr);
        }

        public int EOverlaps(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.EverOverlapsTposeStbox(this.Ptr, bbox.Ptr);
        }

        public int EOverlaps(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverOverlapsTposeTpose(this.Ptr, temp2.Ptr);
        }

        public Pose? EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPose(Meos.TposeEndValue(this.Ptr));
        }

        public Temporal? Force2D()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TposeForce2d(this.Ptr));
        }

        public bool Front(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.FrontTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Temporal? Inverse()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TposeInverse(this.Ptr));
        }

        public bool Left(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.LeftTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Temporal? Make(Temporal ttheta)
        {
            using var _held = MEOSHold.Of(this, ttheta);

            return MEOSFactory.WrapTemporal(Meos.TposeMake(this.Ptr, ttheta.Ptr));
        }

        public Temporal? MinusElevation(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapTemporal(Meos.TposeMinusElevation(this.Ptr, s.Ptr));
        }

        public Temporal? MinusGeometry(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TposeMinusGeom(this.Ptr, gs.Ptr));
        }

        public Temporal? MinusStbox(STBox bbox, bool border_inc)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return MEOSFactory.WrapTemporal(Meos.TposeMinusStbox(this.Ptr, bbox.Ptr, border_inc));
        }

        public Temporal? MinusValue(Pose pose)
        {
            using var _held = MEOSHold.Of(this, pose);

            return MEOSFactory.WrapTemporal(Meos.TposeMinusPose(this.Ptr, pose.Ptr));
        }

        public double Nad(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.NadTposeGeo(this.Ptr, gs.Ptr);
        }

        public double Nad(Pose pose)
        {
            using var _held = MEOSHold.Of(this, pose);

            return Meos.NadTposePose(this.Ptr, pose.Ptr);
        }

        public double Nad(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.NadTposeStbox(this.Ptr, bbox.Ptr);
        }

        public double Nad(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.NadTposeTpose(this.Ptr, temp2.Ptr);
        }

        public double Nad(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.NadTposeGeo(this.Ptr, gs.Ptr);
        }

        public double Nad(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.NadTposeGeo(this.Ptr, gs.Ptr);
        }

        public Temporal? Nai(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.NaiTposeGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? Nai(Pose pose)
        {
            using var _held = MEOSHold.Of(this, pose);

            return MEOSFactory.WrapTemporal(Meos.NaiTposePose(this.Ptr, pose.Ptr));
        }

        public Temporal? Nai(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.NaiTposeTpose(this.Ptr, temp2.Ptr));
        }

        public Temporal? Nai(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.NaiTposeGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? Nai(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.NaiTposeGeo(this.Ptr, gs.Ptr));
        }

        public bool Overabove(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OveraboveTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overafter(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverafterTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overback(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbackTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overbefore(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbeforeTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overbelow(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbelowTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overfront(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverfrontTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overlaps(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverlapsTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overleft(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverleftTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overright(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverrightTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Temporal? Pitch()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TposePitch(this.Ptr));
        }

        public Set? Points()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.TposePoints(this.Ptr));
        }

        public bool Right(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.RightTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Temporal? Roll()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TposeRoll(this.Ptr));
        }

        public Temporal? Rotate(double angle, double x0, double y0)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TposeRotate(this.Ptr, angle, x0, y0));
        }

        public Temporal? RotateX(double angle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TposeRotateX(this.Ptr, angle));
        }

        public Temporal? RotateY(double angle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TposeRotateY(this.Ptr, angle));
        }

        public Temporal? RotateZ(double angle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TposeRotateZ(this.Ptr, angle));
        }

        public bool Same(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.SameTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Geo? ShortestLine(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapGeo(Meos.ShortestlineTposeGeo(this.Ptr, gs.Ptr));
        }

        public Geo? ShortestLine(Pose pose)
        {
            using var _held = MEOSHold.Of(this, pose);

            return MEOSFactory.WrapGeo(Meos.ShortestlineTposePose(this.Ptr, pose.Ptr));
        }

        public Geo? ShortestLine(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapGeo(Meos.ShortestlineTposeTpose(this.Ptr, temp2.Ptr));
        }

        public Geo? ShortestLine(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapGeo(Meos.ShortestlineTposeGeo(this.Ptr, gs.Ptr));
        }

        public Geo? ShortestLine(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapGeo(Meos.ShortestlineTposeGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? Speed()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TposeSpeed(this.Ptr));
        }

        public Pose? StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPose(Meos.TposeStartValue(this.Ptr));
        }

        public Temporal? TDistance(Pose pose)
        {
            using var _held = MEOSHold.Of(this, pose);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTposePose(this.Ptr, pose.Ptr));
        }

        public Temporal? TDistance(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTposeGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? TDistance(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTposeTpose(this.Ptr, temp2.Ptr));
        }

        public Temporal? TDistance(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTposeGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? TDistance(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTposeGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? TEqual(Pose pose)
        {
            using var _held = MEOSHold.Of(this, pose);

            return MEOSFactory.WrapTemporal(Meos.TeqTposePose(this.Ptr, pose.Ptr));
        }

        public Temporal? TEqual(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? TNotEqual(Pose pose)
        {
            using var _held = MEOSHold.Of(this, pose);

            return MEOSFactory.WrapTemporal(Meos.TneTposePose(this.Ptr, pose.Ptr));
        }

        public Temporal? TNotEqual(TPose temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? ToTgeogpoint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TposeToTgeogpoint(this.Ptr));
        }

        public Temporal? ToTgeompoint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TposeToTgeompoint(this.Ptr));
        }

        public Temporal? ToTpoint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TposeToTpoint(this.Ptr));
        }

        public Geo? Trajectory()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.TposeTrajectory(this.Ptr));
        }

        public Temporal? Translate(double deltax, double deltay, double deltaz)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TposeTranslate(this.Ptr, deltax, deltay, deltaz));
        }

        public (SpanSet?[], Pose?[]) Unnest()
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.TposeUnnest(this.Ptr);

            return (MEOSFactory.WrapSpanSetArray(_answered.Item1), MEOSFactory.WrapPoseArray(_answered.Item2));
        }

        public Pose? Value()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPose(Meos.TposeValue(this.Ptr));
        }

        public Pose? ValueAtTimestamp(DateTime t, bool strict)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TposeValueAtTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t), strict, _result))
                {
                    return null;
                }

                return MEOSFactory.WrapPose(Marshal.ReadIntPtr(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public Pose? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TposeValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return MEOSFactory.WrapPose(Marshal.ReadIntPtr(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public Pose?[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPoseArray(Meos.TposeValues(this.Ptr));
        }

        public Temporal? Yaw()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TposeYaw(this.Ptr));
        }

        public static Temporal? AppendInstantAgg(TPose[] values, string interp, double maxdist, Interval maxt)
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

        public static Temporal? AppendSequenceAgg(TPose[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalAppTseqTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalAppendFinalfn(_state));
        }

        public static Temporal? FromBaseTemp(Pose pose, Temporal temp)
        {
            using var _held = MEOSHold.Of(pose, temp);

            return MEOSFactory.WrapTemporal(Meos.TposeFromBaseTemp(pose.Ptr, temp.Ptr));
        }

        public static Temporal? FromEWKB(byte[] wkb)
            => Temporal.FromBinary(wkb);

        public static Temporal? FromEWKT(string str)
            => TPose.FromText(str);

        public static Temporal? FromGeoPose(string json)
            => MEOSFactory.WrapTemporal(Meos.TposeFromGeopose(json));

        public static Temporal? FromHexEWKB(string hexwkb)
            => Temporal.FromHexWKB(hexwkb);

        public static Temporal? FromMFJSON(string str)
            => MEOSFactory.WrapTemporal(Meos.TposeFromMfjson(str));

        public static Temporal? FromText(string str)
            => MEOSFactory.WrapTemporal(Meos.TposeIn(str));

        public static Temporal? MergeAgg(TPose[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalMergeTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? TCount(TPose[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalTcountTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? WCount(TPose[] values, Interval interv)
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
