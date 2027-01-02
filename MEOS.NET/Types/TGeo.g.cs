#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>All PostGIS-derived spatiotemporal types (geometry/geography-based). Authoritative parent per MobilityDB manual Ch.7 Figure 7.1 (= the broad C predicate tgeo_type_all). NOTE: the narrower C predicate tgeo_type() and most tgeo_* functions reject points — class membership (manual) is broader than tgeo_* API applicability; see correction OM-M1.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TGeo : TSpatial
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TGeo(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public int ADisjoint(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AdisjointTgeoGeo(this.Ptr, gs.Ptr);
        }

        public int ADisjoint(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdisjointTgeoTgeo(this.Ptr, temp2.Ptr);
        }

        public int ADwithin(Geo gs, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AdwithinTgeoGeo(this.Ptr, gs.Ptr, dist, spheroid);
        }

        public int ADwithin(TGeo temp2, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdwithinTgeoTgeo(this.Ptr, temp2.Ptr, dist, spheroid);
        }

        public int AEqual(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AlwaysEqTgeoGeo(this.Ptr, gs.Ptr);
        }

        public int AEqual(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTgeoTgeo(this.Ptr, temp2.Ptr);
        }

        public int AIntersects(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AintersectsTgeoGeo(this.Ptr, gs.Ptr);
        }

        public int AIntersects(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AintersectsTgeoTgeo(this.Ptr, temp2.Ptr);
        }

        public int ANotEqual(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AlwaysNeTgeoGeo(this.Ptr, gs.Ptr);
        }

        public int ANotEqual(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTgeoTgeo(this.Ptr, temp2.Ptr);
        }

        public int AOverlaps(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AlwaysOverlapsTgeoStbox(this.Ptr, bbox.Ptr);
        }

        public int AOverlaps(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysOverlapsTgeoTgeo(this.Ptr, temp2.Ptr);
        }

        public Temporal? Affine(double a, double b, double c, double d, double e, double f, double g, double h, double i, double xoff, double yoff, double zoff)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgeoAffine(this.Ptr, a, b, c, d, e, f, g, h, i, xoff, yoff, zoff));
        }

        public Temporal? AtGeometry(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TgeoAtGeom(this.Ptr, gs.Ptr));
        }

        public Temporal? AtStbox(STBox bbox, bool border_inc)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return MEOSFactory.WrapTemporal(Meos.TgeoAtStbox(this.Ptr, bbox.Ptr, border_inc));
        }

        public Temporal? AtValue(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TgeoAtValue(this.Ptr, gs.Ptr));
        }

        public Temporal? Centroid(bool spheroid)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgeoCentroid(this.Ptr, spheroid));
        }

        public Geo? ConvexHull()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.TgeoConvexHull(this.Ptr));
        }

        public int EDisjoint(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EdisjointTgeoGeo(this.Ptr, gs.Ptr);
        }

        public int EDisjoint(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EdisjointTgeoTgeo(this.Ptr, temp2.Ptr);
        }

        public int EDwithin(Geo gs, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EdwithinTgeoGeo(this.Ptr, gs.Ptr, dist, spheroid);
        }

        public int EDwithin(TGeo temp2, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EdwithinTgeoTgeo(this.Ptr, temp2.Ptr, dist, spheroid);
        }

        public int EEqual(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EverEqTgeoGeo(this.Ptr, gs.Ptr);
        }

        public int EEqual(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTgeoTgeo(this.Ptr, temp2.Ptr);
        }

        public int EIntersects(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EintersectsTgeoGeo(this.Ptr, gs.Ptr);
        }

        public int EIntersects(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EintersectsTgeoTgeo(this.Ptr, temp2.Ptr);
        }

        public int ENotEqual(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EverNeTgeoGeo(this.Ptr, gs.Ptr);
        }

        public int ENotEqual(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTgeoTgeo(this.Ptr, temp2.Ptr);
        }

        public int EOverlaps(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.EverOverlapsTgeoStbox(this.Ptr, bbox.Ptr);
        }

        public int EOverlaps(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverOverlapsTgeoTgeo(this.Ptr, temp2.Ptr);
        }

        public Geo? EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.TgeoEndValue(this.Ptr));
        }

        public Temporal? Force2D()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgeoForce2d(this.Ptr));
        }

        public Temporal? Force3D(double zvalue)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgeoForce3d(this.Ptr, zvalue));
        }

        public STBox?[] MergeEachNStboxes(int elem_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBoxBlock(Meos.TgeoMergeEachNStboxes(this.Ptr, elem_count));
        }

        public STBox?[] MergeNStboxes(int box_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBoxBlock(Meos.TgeoMergeNStboxes(this.Ptr, box_count));
        }

        public STBox?[] MergeQueryStboxes(STBox query)
        {
            using var _held = MEOSHold.Of(this, query);

            return MEOSFactory.WrapSTBoxBlock(Meos.TgeoMergeQueryStboxes(this.Ptr, query.Ptr));
        }

        public Temporal? MinusGeometry(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TgeoMinusGeom(this.Ptr, gs.Ptr));
        }

        public Temporal? MinusStbox(STBox bbox, bool border_inc)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return MEOSFactory.WrapTemporal(Meos.TgeoMinusStbox(this.Ptr, bbox.Ptr, border_inc));
        }

        public Temporal? MinusValue(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TgeoMinusValue(this.Ptr, gs.Ptr));
        }

        public double Nad(Geo gs, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.NadTgeoGeo(this.Ptr, gs.Ptr, spheroid);
        }

        public double Nad(STBox bbox, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.NadTgeoStbox(this.Ptr, bbox.Ptr, spheroid);
        }

        public double Nad(TGeo temp2, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.NadTgeoTgeo(this.Ptr, temp2.Ptr, spheroid);
        }

        public Temporal? Nai(Geo gs, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.NaiTgeoGeo(this.Ptr, gs.Ptr, spheroid));
        }

        public Temporal? Nai(TGeo temp2, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.NaiTgeoTgeo(this.Ptr, temp2.Ptr, spheroid));
        }

        public Temporal? Rotate(double angle, double x0, double y0)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgeoRotate(this.Ptr, angle, x0, y0));
        }

        public Temporal? RotateOrigin(double angle, Geo origin)
        {
            using var _held = MEOSHold.Of(this, origin);

            return MEOSFactory.WrapTemporal(Meos.TgeoRotateOrigin(this.Ptr, angle, origin.Ptr));
        }

        public Temporal? RotateX(double angle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgeoRotateX(this.Ptr, angle));
        }

        public Temporal? RotateY(double angle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgeoRotateY(this.Ptr, angle));
        }

        public Temporal? RotateZ(double angle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgeoRotateZ(this.Ptr, angle));
        }

        public Temporal? Scale(double xfactor, double yfactor, double zfactor)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgeoScale(this.Ptr, xfactor, yfactor, zfactor));
        }

        public Temporal? ScaleGeo(Geo scale)
        {
            using var _held = MEOSHold.Of(this, scale);

            return MEOSFactory.WrapTemporal(Meos.TgeoScaleGeo(this.Ptr, scale.Ptr));
        }

        public Temporal? ScaleGeoOrigin(Geo scale, Geo sorigin)
        {
            using var _held = MEOSHold.Of(this, scale, sorigin);

            return MEOSFactory.WrapTemporal(Meos.TgeoScaleGeoOrigin(this.Ptr, scale.Ptr, sorigin.Ptr));
        }

        public Geo? ShortestLine(Geo gs, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapGeo(Meos.ShortestlineTgeoGeo(this.Ptr, gs.Ptr, spheroid));
        }

        public Geo? ShortestLine(TGeo temp2, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapGeo(Meos.ShortestlineTgeoTgeo(this.Ptr, temp2.Ptr, spheroid));
        }

        public STBox?[] SpaceBoxes(double xsize, double ysize, double zsize, Geo sorigin, bool bitmatrix, bool border_inc)
        {
            using var _held = MEOSHold.Of(this, sorigin);

            return MEOSFactory.WrapSTBoxBlock(Meos.TgeoSpaceBoxes(this.Ptr, xsize, ysize, zsize, sorigin.Ptr, bitmatrix, border_inc));
        }

        public (Temporal?[], Geo?[]) SpaceSplit(double xsize, double ysize, double zsize, Geo sorigin, bool bitmatrix, bool border_inc)
        {
            using var _held = MEOSHold.Of(this, sorigin);

            var _answered = Meos.TgeoSpaceSplit(this.Ptr, xsize, ysize, zsize, sorigin.Ptr, bitmatrix, border_inc);

            return (MEOSFactory.WrapTemporalArray(_answered.Item1), MEOSFactory.WrapGeoArray(_answered.Item2));
        }

        public STBox?[] SpaceTimeBoxes(double xsize, double ysize, double zsize, Interval duration, Geo sorigin, DateTime torigin, bool bitmatrix, bool border_inc, Text zone)
        {
            using var _held = MEOSHold.Of(this, sorigin, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapSTBoxBlock(Meos.TgeoSpaceTimeBoxes(this.Ptr, xsize, ysize, zsize, _duration, sorigin.Ptr, MEOSConvert.ToTimestampTz(torigin), bitmatrix, border_inc, zone.Ptr));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public (Temporal?[], Geo?[], DateTime[]) SpaceTimeSplit(double xsize, double ysize, double zsize, Interval duration, Geo sorigin, DateTime torigin, bool bitmatrix, bool border_inc, Text zone)
        {
            using var _held = MEOSHold.Of(this, sorigin, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                var _answered = Meos.TgeoSpaceTimeSplit(this.Ptr, xsize, ysize, zsize, _duration, sorigin.Ptr, MEOSConvert.ToTimestampTz(torigin), bitmatrix, border_inc, zone.Ptr);

                return (MEOSFactory.WrapTemporalArray(_answered.Item1), MEOSFactory.WrapGeoArray(_answered.Item2), MEOSConvert.ToDateTimeArray(_answered.Item3));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public double SpaceTimeVolume(bool spheroid)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TgeoSpaceTimeVolume(this.Ptr, spheroid);
        }

        public STBox?[] SplitEachNStboxes(int elem_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBoxBlock(Meos.TgeoSplitEachNStboxes(this.Ptr, elem_count));
        }

        public STBox?[] SplitNStboxes(int box_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBoxBlock(Meos.TgeoSplitNStboxes(this.Ptr, box_count));
        }

        public Geo? StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.TgeoStartValue(this.Ptr));
        }

        public STBox?[] Stboxes()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBoxBlock(Meos.TgeoStboxes(this.Ptr));
        }

        public Temporal? TDisjoint(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TdisjointTgeoGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? TDisjoint(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TdisjointTgeoTgeo(this.Ptr, temp2.Ptr));
        }

        public Temporal? TDistance(Geo gs, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTgeoGeo(this.Ptr, gs.Ptr, spheroid));
        }

        public Temporal? TDistance(TGeo temp2, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTgeoTgeo(this.Ptr, temp2.Ptr, spheroid));
        }

        public Temporal? TDwithin(Geo gs, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TdwithinTgeoGeo(this.Ptr, gs.Ptr, dist, spheroid));
        }

        public Temporal? TDwithin(TGeo temp2, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TdwithinTgeoTgeo(this.Ptr, temp2.Ptr, dist, spheroid));
        }

        public Temporal? TEqual(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TeqTgeoGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? TIntersects(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TintersectsTgeoGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? TIntersects(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TintersectsTgeoTgeo(this.Ptr, temp2.Ptr));
        }

        public Temporal? TNotEqual(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TneTgeoGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? TTouches(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TtouchesTgeoGeo(this.Ptr, gs.Ptr));
        }

        public STBox?[] TimeBoxes(Interval duration, DateTime torigin, bool bitmatrix, bool border_inc, Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapSTBoxBlock(Meos.TgeoTimeBoxes(this.Ptr, _duration, MEOSConvert.ToTimestampTz(torigin), bitmatrix, border_inc, zone.Ptr));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public Geo? ToGeomeas()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.TgeoToGeomeas(this.Ptr));
        }

        public Temporal? Translate(double deltax, double deltay, double deltaz)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgeoTranslate(this.Ptr, deltax, deltay, deltaz));
        }

        public Temporal? Transscale(double deltax, double deltay, double xfactor, double yfactor)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgeoTransscale(this.Ptr, deltax, deltay, xfactor, yfactor));
        }

        public Geo? TraversedArea(bool unary_union)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.TgeoTraversedArea(this.Ptr, unary_union));
        }

        public (SpanSet?[], Geo?[]) Unnest()
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.TgeoUnnest(this.Ptr);

            return (MEOSFactory.WrapSpanSetArray(_answered.Item1), MEOSFactory.WrapGeoArray(_answered.Item2));
        }

        public Geo? Value()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.TgeoValue(this.Ptr));
        }

        public Geo? ValueAtTimestamp(DateTime t, bool strict)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TgeoValueAtTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t), strict, _result))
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
                if (!Meos.TgeoValueN(this.Ptr, n, _result))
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

        public Geo?[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeoArray(Meos.TgeoValues(this.Ptr));
        }

        public static Temporal? FromBaseTemp(Geo gs, Temporal temp)
        {
            using var _held = MEOSHold.Of(gs, temp);

            return MEOSFactory.WrapTemporal(Meos.TgeoFromBaseTemp(gs.Ptr, temp.Ptr));
        }

        public static Temporal? FromBaseTstzset(Geo gs, Set s)
        {
            using var _held = MEOSHold.Of(gs, s);

            return MEOSFactory.WrapTemporal(Meos.TgeoseqFromBaseTstzset(gs.Ptr, s.Ptr));
        }

        public static Temporal? FromBaseTstzspan(Geo gs, Span s, string interp)
        {
            using var _held = MEOSHold.Of(gs, s);

            return MEOSFactory.WrapTemporal(Meos.TgeoseqFromBaseTstzspan(gs.Ptr, s.Ptr, Meos.InterptypeFromString(interp)));
        }

        public static Temporal? FromBaseTstzspanset(Geo gs, SpanSet ss, string interp)
        {
            using var _held = MEOSHold.Of(gs, ss);

            return MEOSFactory.WrapTemporal(Meos.TgeoseqsetFromBaseTstzspanset(gs.Ptr, ss.Ptr, Meos.InterptypeFromString(interp)));
        }

        public static Temporal? Make(Geo gs, DateTime t)
        {
            using var _held = MEOSHold.Of(gs);

            return MEOSFactory.WrapTemporal(Meos.TgeoinstMake(gs.Ptr, MEOSConvert.ToTimestampTz(t)));
        }

    }
}
