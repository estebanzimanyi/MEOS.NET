#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The TRGeometry class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TRGeometry : TSpatial
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TRGeometry(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int AContains(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AcontainsTrgeometryGeo(this.Ptr, gs.Ptr);
        }

        public int AContains(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AcontainsTrgeometryTrgeometry(this.Ptr, temp2.Ptr);
        }

        public int ACovers(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AcoversTrgeometryGeo(this.Ptr, gs.Ptr);
        }

        public int ACovers(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AcoversTrgeometryTrgeometry(this.Ptr, temp2.Ptr);
        }

        public int ADisjoint(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AdisjointTrgeometryGeo(this.Ptr, gs.Ptr);
        }

        public int ADisjoint(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdisjointTrgeometryTrgeometry(this.Ptr, temp2.Ptr);
        }

        public int ADisjoint(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AdisjointTrgeometryGeo(this.Ptr, gs.Ptr);
        }

        public int ADwithin(Geometry gs, double dist)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AdwithinTrgeometryGeo(this.Ptr, gs.Ptr, dist);
        }

        public int ADwithin(TRGeometry temp2, double dist)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdwithinTrgeometryTrgeometry(this.Ptr, temp2.Ptr, dist);
        }

        public int AEqual(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AlwaysEqTrgeometryGeo(this.Ptr, gs.Ptr);
        }

        public int AEqual(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTrgeometryTrgeometry(this.Ptr, temp2.Ptr);
        }

        public int AIntersects(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AintersectsTrgeometryGeo(this.Ptr, gs.Ptr);
        }

        public int AIntersects(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AintersectsTrgeometryTrgeometry(this.Ptr, temp2.Ptr);
        }

        public int AIntersects(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AintersectsTrgeometryGeo(this.Ptr, gs.Ptr);
        }

        public int ANotEqual(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AlwaysNeTrgeometryGeo(this.Ptr, gs.Ptr);
        }

        public int ANotEqual(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTrgeometryTrgeometry(this.Ptr, temp2.Ptr);
        }

        public int AOverlaps(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AlwaysOverlapsTrgeometryStbox(this.Ptr, bbox.Ptr);
        }

        public int ATouches(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AtouchesTrgeometryGeo(this.Ptr, gs.Ptr);
        }

        public int ATouches(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AtouchesTrgeometryTrgeometry(this.Ptr, temp2.Ptr);
        }

        public int ATouches(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AtouchesTrgeometryGeo(this.Ptr, gs.Ptr);
        }

        public bool Above(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AboveTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Adjacent(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdjacentTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool After(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AfterTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Temporal? AngularSpeed()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TrgeometryAngularSpeed(this.Ptr));
        }

        public new string AsEWKT(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TrgeometryAsEwkt(this.Ptr, maxdd);
        }

        public new string AsText(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TrgeometryAsText(this.Ptr, maxdd);
        }

        public new Temporal? AsTinstant()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TrgeometryAsTinstant(this.Ptr));
        }

        public new Temporal? AsTsequence(string interp)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TrgeometryAsTsequence(this.Ptr, Meos.InterptypeFromString(interp)));
        }

        public new Temporal? AsTsequenceset(string interp)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TrgeometryAsTsequenceset(this.Ptr, Meos.InterptypeFromString(interp)));
        }

        public Temporal? AtGeometry(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TrgeometryAtGeom(this.Ptr, gs.Ptr));
        }

        public Temporal? AtStbox(STBox bbox, bool border_inc)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return MEOSFactory.WrapTemporal(Meos.TrgeometryAtStbox(this.Ptr, bbox.Ptr, border_inc));
        }

        public Temporal? AtValue(Pose pose)
        {
            using var _held = MEOSHold.Of(this, pose);

            return MEOSFactory.WrapTemporal(Meos.TrgeometryAtValue(this.Ptr, pose.Ptr));
        }

        public bool Back(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BackTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Before(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BeforeTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Below(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BelowTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Temporal? BodyPointTrajectory(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TrgeometryBodyPointTrajectory(this.Ptr, gs.Ptr));
        }

        public Temporal? Centroid()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TrgeometryCentroid(this.Ptr));
        }

        public bool Contained(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainedTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Contains(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainsTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Geo? ConvexHull()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.TrgeometryConvexHull(this.Ptr));
        }

        public Temporal? CumulativeLength()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TrgeometryCumulativeLength(this.Ptr));
        }

        public int EContains(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EcontainsTrgeometryGeo(this.Ptr, gs.Ptr);
        }

        public int EContains(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EcontainsTrgeometryTrgeometry(this.Ptr, temp2.Ptr);
        }

        public int ECovers(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EcoversTrgeometryGeo(this.Ptr, gs.Ptr);
        }

        public int ECovers(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EcoversTrgeometryTrgeometry(this.Ptr, temp2.Ptr);
        }

        public int EDisjoint(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EdisjointTrgeometryGeo(this.Ptr, gs.Ptr);
        }

        public int EDisjoint(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EdisjointTrgeometryTrgeometry(this.Ptr, temp2.Ptr);
        }

        public int EDisjoint(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EdisjointTrgeometryGeo(this.Ptr, gs.Ptr);
        }

        public int EDwithin(Geometry gs, double dist)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EdwithinTrgeometryGeo(this.Ptr, gs.Ptr, dist);
        }

        public int EDwithin(TRGeometry temp2, double dist)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EdwithinTrgeometryTrgeometry(this.Ptr, temp2.Ptr, dist);
        }

        public int EEqual(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EverEqTrgeometryGeo(this.Ptr, gs.Ptr);
        }

        public int EEqual(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTrgeometryTrgeometry(this.Ptr, temp2.Ptr);
        }

        public int EIntersects(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EintersectsTrgeometryGeo(this.Ptr, gs.Ptr);
        }

        public int EIntersects(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EintersectsTrgeometryTrgeometry(this.Ptr, temp2.Ptr);
        }

        public int EIntersects(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EintersectsTrgeometryGeo(this.Ptr, gs.Ptr);
        }

        public int ENotEqual(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EverNeTrgeometryGeo(this.Ptr, gs.Ptr);
        }

        public int ENotEqual(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTrgeometryTrgeometry(this.Ptr, temp2.Ptr);
        }

        public int EOverlaps(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.EverOverlapsTrgeometryStbox(this.Ptr, bbox.Ptr);
        }

        public int ETouches(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EtouchesTrgeometryGeo(this.Ptr, gs.Ptr);
        }

        public int ETouches(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EtouchesTrgeometryTrgeometry(this.Ptr, temp2.Ptr);
        }

        public int ETouches(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EtouchesTrgeometryGeo(this.Ptr, gs.Ptr);
        }

        public Geo? EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.TrgeometryEndValue(this.Ptr));
        }

        public Temporal? Force2D()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TrgeometryForce2d(this.Ptr));
        }

        public bool Front(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.FrontTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Geo? Geom()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.TrgeometryGeom(this.Ptr));
        }

        public bool Left(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.LeftTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public double Length()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TrgeometryLength(this.Ptr);
        }

        public STBox?[] MergeEachNStboxes(int elem_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBoxBlock(Meos.TrgeometryMergeEachNStboxes(this.Ptr, elem_count));
        }

        public STBox?[] MergeNStboxes(int box_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBoxBlock(Meos.TrgeometryMergeNStboxes(this.Ptr, box_count));
        }

        public STBox?[] MergeQueryStboxes(STBox query)
        {
            using var _held = MEOSHold.Of(this, query);

            return MEOSFactory.WrapSTBoxBlock(Meos.TrgeometryMergeQueryStboxes(this.Ptr, query.Ptr));
        }

        public Temporal? MinusGeometry(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TrgeometryMinusGeom(this.Ptr, gs.Ptr));
        }

        public Temporal? MinusStbox(STBox bbox, bool border_inc)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return MEOSFactory.WrapTemporal(Meos.TrgeometryMinusStbox(this.Ptr, bbox.Ptr, border_inc));
        }

        public Temporal? MinusValue(Pose pose)
        {
            using var _held = MEOSHold.Of(this, pose);

            return MEOSFactory.WrapTemporal(Meos.TrgeometryMinusValue(this.Ptr, pose.Ptr));
        }

        public double Nad(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.NadTrgeometryGeo(this.Ptr, gs.Ptr);
        }

        public double Nad(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.NadTrgeometryStbox(this.Ptr, bbox.Ptr);
        }

        public double Nad(TGeomPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.NadTrgeometryTpoint(this.Ptr, temp2.Ptr);
        }

        public double Nad(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.NadTrgeometryTrgeometry(this.Ptr, temp2.Ptr);
        }

        public Temporal? Nai(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.NaiTrgeometryGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? Nai(TGeomPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.NaiTrgeometryTpoint(this.Ptr, temp2.Ptr));
        }

        public Temporal? Nai(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.NaiTrgeometryTrgeometry(this.Ptr, temp2.Ptr));
        }

        public bool Overabove(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OveraboveTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overafter(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverafterTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overback(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbackTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overbefore(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbeforeTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overbelow(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbelowTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overfront(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverfrontTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overlaps(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverlapsTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overleft(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverleftTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overright(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverrightTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Temporal? Pitch()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TrgeometryPitch(this.Ptr));
        }

        public Set? Points()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.TrgeometryPoints(this.Ptr));
        }

        public bool Right(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.RightTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Temporal? Roll()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TrgeometryRoll(this.Ptr));
        }

        public Temporal? Rotate(double angle, double x0, double y0)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TrgeometryRotate(this.Ptr, angle, x0, y0));
        }

        public Temporal? RotateX(double angle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TrgeometryRotateX(this.Ptr, angle));
        }

        public Temporal? RotateY(double angle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TrgeometryRotateY(this.Ptr, angle));
        }

        public Temporal? RotateZ(double angle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TrgeometryRotateZ(this.Ptr, angle));
        }

        public bool Same(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.SameTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Geo? ShortestLine(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapGeo(Meos.ShortestlineTrgeometryGeo(this.Ptr, gs.Ptr));
        }

        public Geo? ShortestLine(TGeomPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapGeo(Meos.ShortestlineTrgeometryTpoint(this.Ptr, temp2.Ptr));
        }

        public Geo? ShortestLine(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapGeo(Meos.ShortestlineTrgeometryTrgeometry(this.Ptr, temp2.Ptr));
        }

        public STBox?[] SpaceBoxes(double xsize, double ysize, double zsize, Geo sorigin, bool bitmatrix, bool border_inc)
        {
            using var _held = MEOSHold.Of(this, sorigin);

            return MEOSFactory.WrapSTBoxBlock(Meos.TrgeometrySpaceBoxes(this.Ptr, xsize, ysize, zsize, sorigin.Ptr, bitmatrix, border_inc));
        }

        public STBox?[] SpaceTimeBoxes(double xsize, double ysize, double zsize, Interval duration, Geo sorigin, DateTime torigin, bool bitmatrix, bool border_inc, Text zone)
        {
            using var _held = MEOSHold.Of(this, sorigin, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapSTBoxBlock(Meos.TrgeometrySpaceTimeBoxes(this.Ptr, xsize, ysize, zsize, _duration, sorigin.Ptr, MEOSConvert.ToTimestampTz(torigin), bitmatrix, border_inc, zone.Ptr));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public double SpaceTimeVolume()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TrgeometrySpaceTimeVolume(this.Ptr);
        }

        public Temporal? Speed()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TrgeometrySpeed(this.Ptr));
        }

        public STBox?[] SplitEachNStboxes(int elem_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBoxBlock(Meos.TrgeometrySplitEachNStboxes(this.Ptr, elem_count));
        }

        public STBox?[] SplitNStboxes(int box_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBoxBlock(Meos.TrgeometrySplitNStboxes(this.Ptr, box_count));
        }

        public Geo? StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.TrgeometryStartValue(this.Ptr));
        }

        public STBox?[] Stboxes()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBoxBlock(Meos.TrgeometryStboxes(this.Ptr));
        }

        public Temporal? TContains(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TcontainsTrgeometryGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? TContains(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TcontainsTrgeometryTrgeometry(this.Ptr, temp2.Ptr));
        }

        public Temporal? TCovers(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TcoversTrgeometryGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? TCovers(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TcoversTrgeometryTrgeometry(this.Ptr, temp2.Ptr));
        }

        public Temporal? TDisjoint(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TdisjointTrgeometryGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? TDisjoint(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TdisjointTrgeometryTrgeometry(this.Ptr, temp2.Ptr));
        }

        public Temporal? TDistance(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTrgeometryGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? TDistance(TGeomPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTrgeometryTpoint(this.Ptr, temp2.Ptr));
        }

        public Temporal? TDistance(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTrgeometryTrgeometry(this.Ptr, temp2.Ptr));
        }

        public Temporal? TDwithin(Geometry gs, double dist)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TdwithinTrgeometryGeo(this.Ptr, gs.Ptr, dist));
        }

        public Temporal? TDwithin(TRGeometry temp2, double dist)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TdwithinTrgeometryTrgeometry(this.Ptr, temp2.Ptr, dist));
        }

        public Temporal? TEqual(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TeqTrgeometryGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? TEqual(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? TIntersects(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TintersectsTrgeometryGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? TIntersects(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TintersectsTrgeometryTrgeometry(this.Ptr, temp2.Ptr));
        }

        public Temporal? TNotEqual(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TneTrgeometryGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? TNotEqual(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? TTouches(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TtouchesTrgeometryGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? TTouches(TRGeometry temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TtouchesTrgeometryTrgeometry(this.Ptr, temp2.Ptr));
        }

        public STBox?[] TimeBoxes(Interval duration, DateTime torigin, bool bitmatrix, bool border_inc, Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapSTBoxBlock(Meos.TrgeometryTimeBoxes(this.Ptr, _duration, MEOSConvert.ToTimestampTz(torigin), bitmatrix, border_inc, zone.Ptr));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public Temporal? ToTgeogpoint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TrgeometryToTgeogpoint(this.Ptr));
        }

        public Temporal? ToTgeography()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TrgeometryToTgeography(this.Ptr));
        }

        public Temporal? ToTgeometry()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TrgeometryToTgeometry(this.Ptr));
        }

        public Temporal? ToTgeompoint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TrgeometryToTgeompoint(this.Ptr));
        }

        public Temporal? ToTpose()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TrgeometryToTpose(this.Ptr));
        }

        public Temporal? Translate(double deltax, double deltay, double deltaz)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TrgeometryTranslate(this.Ptr, deltax, deltay, deltaz));
        }

        public Geo? TraversedArea(bool unary_union)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.TrgeometryTraversedArea(this.Ptr, unary_union));
        }

        public Geo? TwCentroid()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.TrgeometryTwcentroid(this.Ptr));
        }

        public (SpanSet?[], Geo?[]) Unnest()
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.TrgeometryUnnest(this.Ptr);

            return (MEOSFactory.WrapSpanSetArray(_answered.Item1), MEOSFactory.WrapGeoArray(_answered.Item2));
        }

        public Pose? Value()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPose(Meos.TrgeometryValue(this.Ptr));
        }

        public Geo? ValueAtTimestamp(DateTime t, bool strict)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TrgeometryValueAtTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t), strict, _result))
                {
                    return null;
                }

                return MEOSFactory.WrapGeo(Marshal.ReadIntPtr(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public Geo? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TrgeometryValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return MEOSFactory.WrapGeo(Marshal.ReadIntPtr(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public Pose?[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPoseArray(Meos.TrgeometryValues(this.Ptr));
        }

        public Temporal? Yaw()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TrgeometryYaw(this.Ptr));
        }

        public static Temporal? AppendInstantAgg(TRGeometry[] values, string interp, double maxdist, Interval maxt)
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

        public static Temporal? AppendSequenceAgg(TRGeometry[] values)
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
            => TRGeometry.FromText(str);

        public static Temporal? FromGeometryTpose(Geo gs, Temporal temp)
        {
            using var _held = MEOSHold.Of(gs, temp);

            return MEOSFactory.WrapTemporal(Meos.GeometryTposeToTrgeometry(gs.Ptr, temp.Ptr));
        }

        public static Temporal? FromHexEWKB(string hexwkb)
            => Temporal.FromHexWKB(hexwkb);

        public static Temporal? FromMFJSON(string mfjson)
            => MEOSFactory.WrapTemporal(Meos.TrgeometryFromMfjson(mfjson));

        public static Temporal? FromText(string str)
            => MEOSFactory.WrapTemporal(Meos.TrgeometryIn(str));

        public static Temporal? MergeAgg(TRGeometry[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalMergeTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? TCount(TRGeometry[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalTcountTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static TemporalStats? TemporalStats(TRGeometry[] values, int nbins)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalStatsTransfn(_state, _v.Ptr, nbins);
            }

            return MEOSFactory.WrapTemporalStats(Meos.TemporalStatsFinalfn(_state));
        }

        public static NDStats? TspatialStats(TRGeometry[] values, int nbins)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TspatialStatsTransfn(_state, _v.Ptr, nbins);
            }

            return MEOSFactory.WrapNDStats(Meos.TspatialStatsFinalfn(_state));
        }

        public static Temporal? WCount(TRGeometry[] values, Interval interv)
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
