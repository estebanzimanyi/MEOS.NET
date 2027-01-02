#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Structures;

namespace MEOS.NET.Functions
{
    /// <summary>The MEOS functions <c>meos_internal_geo.h</c> declares.</summary>
    public static partial class Meos
    {
        public static IntPtr MeosProjGetContext()
            => SafeExecution<IntPtr>(() => Native.MeosProjGetContext());

        public static ulong DatumGeoRound(ulong value, ulong size)
            => SafeExecution<ulong>(() => Native.DatumGeoRound(value, size));

        public static IntPtr PointRound(IntPtr gs, int maxdd)
            => SafeExecution<IntPtr>(() => Native.PointRound(gs, maxdd));

        public static IntPtr GeogCentroid(IntPtr gs, bool use_spheroid)
            => SafeExecution<IntPtr>(() => Native.GeogCentroid(gs, use_spheroid));

        public static IntPtr GeogShortestline(IntPtr gs1, IntPtr gs2, bool use_spheroid)
            => SafeExecution<IntPtr>(() => Native.GeogShortestline(gs1, gs2, use_spheroid));

        public static IntPtr GeomCentroid(IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.GeomCentroid(gs));

        public static IntPtr GeomShortestline(IntPtr gs1, IntPtr gs2)
            => SafeExecution<IntPtr>(() => Native.GeomShortestline(gs1, gs2));

        public static IntPtr GeomShortestline2d(IntPtr gs1, IntPtr gs2)
            => SafeExecution<IntPtr>(() => Native.GeomShortestline2d(gs1, gs2));

        public static IntPtr GeomShortestline3d(IntPtr gs1, IntPtr gs2)
            => SafeExecution<IntPtr>(() => Native.GeomShortestline3d(gs1, gs2));

        public static bool GeogContains(IntPtr gs1, IntPtr gs2)
            => SafeExecution<bool>(() => Native.GeogContains(gs1, gs2));

        public static bool GeogCovers(IntPtr gs1, IntPtr gs2)
            => SafeExecution<bool>(() => Native.GeogCovers(gs1, gs2));

        public static bool GeogDisjoint(IntPtr gs1, IntPtr gs2, bool use_spheroid)
            => SafeExecution<bool>(() => Native.GeogDisjoint(gs1, gs2, use_spheroid));

        public static bool GeogDwithin(IntPtr g1, IntPtr g2, double tolerance, bool use_spheroid)
            => SafeExecution<bool>(() => Native.GeogDwithin(g1, g2, tolerance, use_spheroid));

        public static bool GeogIntersects(IntPtr gs1, IntPtr gs2, bool use_spheroid)
            => SafeExecution<bool>(() => Native.GeogIntersects(gs1, gs2, use_spheroid));

        public static bool GeogTouches(IntPtr gs1, IntPtr gs2)
            => SafeExecution<bool>(() => Native.GeogTouches(gs1, gs2));

        public static bool GeomContains(IntPtr gs1, IntPtr gs2)
            => SafeExecution<bool>(() => Native.GeomContains(gs1, gs2));

        public static bool GeomCovers(IntPtr gs1, IntPtr gs2)
            => SafeExecution<bool>(() => Native.GeomCovers(gs1, gs2));

        public static bool GeomDisjoint(IntPtr gs1, IntPtr gs2)
            => SafeExecution<bool>(() => Native.GeomDisjoint(gs1, gs2));

        public static bool GeomDisjoint2d(IntPtr gs1, IntPtr gs2)
            => SafeExecution<bool>(() => Native.GeomDisjoint2d(gs1, gs2));

        public static bool GeomDwithin(IntPtr gs1, IntPtr gs2, double dist)
            => SafeExecution<bool>(() => Native.GeomDwithin(gs1, gs2, dist));

        public static bool GeomDwithin2d(IntPtr gs1, IntPtr gs2, double dist)
            => SafeExecution<bool>(() => Native.GeomDwithin2d(gs1, gs2, dist));

        public static bool GeomDwithin3d(IntPtr gs1, IntPtr gs2, double dist)
            => SafeExecution<bool>(() => Native.GeomDwithin3d(gs1, gs2, dist));

        public static bool GeomIntersects(IntPtr gs1, IntPtr gs2)
            => SafeExecution<bool>(() => Native.GeomIntersects(gs1, gs2));

        public static bool GeomIntersects2d(IntPtr gs1, IntPtr gs2)
            => SafeExecution<bool>(() => Native.GeomIntersects2d(gs1, gs2));

        public static bool GeomIntersects3d(IntPtr gs1, IntPtr gs2)
            => SafeExecution<bool>(() => Native.GeomIntersects3d(gs1, gs2));

        public static string GeomRelate(IntPtr gs1, IntPtr gs2)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.GeomRelate(gs1, gs2, out _size));
            if (_p == IntPtr.Zero)
            {
                return null!;
            }

            try
            {
                return Marshal.PtrToStringUTF8(_p, (int)_size - 1);
            }
            finally
            {
                Marshal.FreeCoTaskMem(_p);
            }
        }

        public static bool GeomRelatePattern(IntPtr gs1, IntPtr gs2, string patt)
            => SafeExecution<bool>(() => Native.GeomRelatePattern(gs1, gs2, patt));

        public static bool GeomTouches(IntPtr gs1, IntPtr gs2)
            => SafeExecution<bool>(() => Native.GeomTouches(gs1, gs2));

        public static double GeogArea(IntPtr gs, bool use_spheroid)
            => SafeExecution<double>(() => Native.GeogArea(gs, use_spheroid));

        public static double GeogDistance(IntPtr g1, IntPtr g2, bool use_spheroid)
            => SafeExecution<double>(() => Native.GeogDistance(g1, g2, use_spheroid));

        public static double GeogLength(IntPtr gs, bool use_spheroid)
            => SafeExecution<double>(() => Native.GeogLength(gs, use_spheroid));

        public static double GeogPerimeter(IntPtr gs, bool use_spheroid)
            => SafeExecution<double>(() => Native.GeogPerimeter(gs, use_spheroid));

        public static double GeomArea(IntPtr gs)
            => SafeExecution<double>(() => Native.GeomArea(gs));

        public static double GeomDistance(IntPtr gs1, IntPtr gs2)
            => SafeExecution<double>(() => Native.GeomDistance(gs1, gs2));

        public static double GeomDistance2d(IntPtr gs1, IntPtr gs2)
            => SafeExecution<double>(() => Native.GeomDistance2d(gs1, gs2));

        public static double GeomDistance3d(IntPtr gs1, IntPtr gs2)
            => SafeExecution<double>(() => Native.GeomDistance3d(gs1, gs2));

        public static double GeomLength(IntPtr gs)
            => SafeExecution<double>(() => Native.GeomLength(gs));

        public static double GeomMaxDistance(IntPtr gs1, IntPtr gs2)
            => SafeExecution<double>(() => Native.GeomMaxDistance(gs1, gs2));

        public static double GeomMaxDistance2d(IntPtr gs1, IntPtr gs2)
            => SafeExecution<double>(() => Native.GeomMaxDistance2d(gs1, gs2));

        public static double GeomMaxDistance3d(IntPtr gs1, IntPtr gs2)
            => SafeExecution<double>(() => Native.GeomMaxDistance3d(gs1, gs2));

        public static double GeomPerimeter(IntPtr gs)
            => SafeExecution<double>(() => Native.GeomPerimeter(gs));

        public static IntPtr GeoScaleGeoIntl(IntPtr gs, IntPtr scale, IntPtr sorigin)
            => SafeExecution<IntPtr>(() => Native.GeoScaleGeoIntl(gs, scale, sorigin));

        public static void StboxSet(bool hasx, bool hasz, bool geodetic, int srid, double xmin, double xmax, double ymin, double ymax, double zmin, double zmax, IntPtr s, IntPtr result)
            => SafeExecution(() => Native.StboxSet(hasx, hasz, geodetic, srid, xmin, xmax, ymin, ymax, zmin, zmax, s, result));

        public static void GboxSetStbox(IntPtr bbox, int srid, IntPtr result)
            => SafeExecution(() => Native.GboxSetStbox(bbox, srid, result));

        public static bool GeoSetStbox(IntPtr gs, IntPtr result)
            => SafeExecution<bool>(() => Native.GeoSetStbox(gs, result));

        public static void GeoarrSetStbox(IntPtr values, int count, IntPtr result)
            => SafeExecution(() => Native.GeoarrSetStbox(values, count, result));

        public static bool SpatialSetStbox(ulong d, int basetype, IntPtr result)
            => SafeExecution<bool>(() => Native.SpatialSetStbox(d, basetype, result));

        public static void SpatialsetSetStbox(IntPtr set, IntPtr result)
            => SafeExecution(() => Native.SpatialsetSetStbox(set, result));

        public static ulong DistanceSpatialsetValue(IntPtr s, ulong value, bool spheroid)
            => SafeExecution<ulong>(() => Native.DistanceSpatialsetValue(s, value, spheroid));

        public static ulong DistanceSpatialsetSpatialset(IntPtr s1, IntPtr s2, bool spheroid)
            => SafeExecution<ulong>(() => Native.DistanceSpatialsetSpatialset(s1, s2, spheroid));

        public static void StboxSetBox3d(IntPtr bbox, IntPtr result)
            => SafeExecution(() => Native.StboxSetBox3d(bbox, result));

        public static void StboxSetGbox(IntPtr bbox, IntPtr result)
            => SafeExecution(() => Native.StboxSetGbox(bbox, result));

        public static void TstzsetSetStbox(IntPtr s, IntPtr result)
            => SafeExecution(() => Native.TstzsetSetStbox(s, result));

        public static void TimestamptzSetStbox(long t, IntPtr result)
            => SafeExecution(() => Native.TimestamptzSetStbox(t, result));

        public static void TstzspanSetStbox(IntPtr s, IntPtr result)
            => SafeExecution(() => Native.TstzspanSetStbox(s, result));

        public static void TstzspansetSetStbox(IntPtr s, IntPtr result)
            => SafeExecution(() => Native.TstzspansetSetStbox(s, result));

        public static void StboxExpand(IntPtr box1, IntPtr box2)
            => SafeExecution(() => Native.StboxExpand(box1, box2));

        public static bool StboxExpandSpaceSet(IntPtr bbox, double d, IntPtr result)
            => SafeExecution<bool>(() => Native.StboxExpandSpaceSet(bbox, d, result));

        public static IntPtr StboxShiftScaleTimeIntl(IntPtr bbox, IntPtr shift, IntPtr duration)
            => SafeExecution<IntPtr>(() => Native.StboxShiftScaleTimeIntl(bbox, shift, duration));

        public static bool StboxContains(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.StboxContains(box1, box2));

        public static bool StboxContained(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.StboxContained(box1, box2));

        public static bool StboxOverlaps(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.StboxOverlaps(box1, box2));

        public static bool StboxSame(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.StboxSame(box1, box2));

        public static bool StboxAdjacent(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.StboxAdjacent(box1, box2));

        public static bool StboxContiguous(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.StboxContiguous(box1, box2));

        public static bool StboxLeft(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.StboxLeft(box1, box2));

        public static bool StboxRight(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.StboxRight(box1, box2));

        public static bool StboxOverleft(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.StboxOverleft(box1, box2));

        public static bool StboxOverright(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.StboxOverright(box1, box2));

        public static bool StboxBelow(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.StboxBelow(box1, box2));

        public static bool StboxAbove(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.StboxAbove(box1, box2));

        public static bool StboxOverbelow(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.StboxOverbelow(box1, box2));

        public static bool StboxOverabove(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.StboxOverabove(box1, box2));

        public static bool StboxFront(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.StboxFront(box1, box2));

        public static bool StboxBack(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.StboxBack(box1, box2));

        public static bool StboxOverfront(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.StboxOverfront(box1, box2));

        public static bool StboxOverback(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.StboxOverback(box1, box2));

        public static bool StboxBefore(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.StboxBefore(box1, box2));

        public static bool StboxAfter(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.StboxAfter(box1, box2));

        public static bool StboxOverbefore(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.StboxOverbefore(box1, box2));

        public static bool StboxOverafter(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.StboxOverafter(box1, box2));

        public static bool InterStboxStbox(IntPtr box1, IntPtr box2, IntPtr result)
            => SafeExecution<bool>(() => Native.InterStboxStbox(box1, box2, result));

        public static IntPtr StboxGeo(IntPtr bbox)
            => SafeExecution<IntPtr>(() => Native.StboxGeo(bbox));

        public static IntPtr StboxSortkeyIntl(IntPtr bbox, IntPtr size)
            => SafeExecution<IntPtr>(() => Native.StboxSortkeyIntl(bbox, size));

        public static IntPtr TgeogpointinstFromMfjson(IntPtr mfjson, int srid)
            => SafeExecution<IntPtr>(() => Native.TgeogpointinstFromMfjson(mfjson, srid));

        public static IntPtr TgeogpointinstIn(string str)
            => SafeExecution<IntPtr>(() => Native.TgeogpointinstIn(str));

        public static IntPtr TgeogpointseqFromMfjson(IntPtr mfjson, int srid, int interp)
            => SafeExecution<IntPtr>(() => Native.TgeogpointseqFromMfjson(mfjson, srid, interp));

        public static IntPtr TgeogpointseqIn(string str, int interp)
            => SafeExecution<IntPtr>(() => Native.TgeogpointseqIn(str, interp));

        public static IntPtr TgeogpointseqsetFromMfjson(IntPtr mfjson, int srid, int interp)
            => SafeExecution<IntPtr>(() => Native.TgeogpointseqsetFromMfjson(mfjson, srid, interp));

        public static IntPtr TgeogpointseqsetIn(string str)
            => SafeExecution<IntPtr>(() => Native.TgeogpointseqsetIn(str));

        public static IntPtr TgeompointinstFromMfjson(IntPtr mfjson, int srid)
            => SafeExecution<IntPtr>(() => Native.TgeompointinstFromMfjson(mfjson, srid));

        public static IntPtr TgeompointinstIn(string str)
            => SafeExecution<IntPtr>(() => Native.TgeompointinstIn(str));

        public static IntPtr TgeompointseqFromMfjson(IntPtr mfjson, int srid, int interp)
            => SafeExecution<IntPtr>(() => Native.TgeompointseqFromMfjson(mfjson, srid, interp));

        public static IntPtr TgeompointseqIn(string str, int interp)
            => SafeExecution<IntPtr>(() => Native.TgeompointseqIn(str, interp));

        public static IntPtr TgeompointseqsetFromMfjson(IntPtr mfjson, int srid, int interp)
            => SafeExecution<IntPtr>(() => Native.TgeompointseqsetFromMfjson(mfjson, srid, interp));

        public static IntPtr TgeompointseqsetIn(string str)
            => SafeExecution<IntPtr>(() => Native.TgeompointseqsetIn(str));

        public static IntPtr TgeographyinstFromMfjson(IntPtr mfjson, int srid)
            => SafeExecution<IntPtr>(() => Native.TgeographyinstFromMfjson(mfjson, srid));

        public static IntPtr TgeographyinstIn(string str)
            => SafeExecution<IntPtr>(() => Native.TgeographyinstIn(str));

        public static IntPtr TgeographyseqFromMfjson(IntPtr mfjson, int srid, int interp)
            => SafeExecution<IntPtr>(() => Native.TgeographyseqFromMfjson(mfjson, srid, interp));

        public static IntPtr TgeographyseqIn(string str, int interp)
            => SafeExecution<IntPtr>(() => Native.TgeographyseqIn(str, interp));

        public static IntPtr TgeographyseqsetFromMfjson(IntPtr mfjson, int srid, int interp)
            => SafeExecution<IntPtr>(() => Native.TgeographyseqsetFromMfjson(mfjson, srid, interp));

        public static IntPtr TgeographyseqsetIn(string str)
            => SafeExecution<IntPtr>(() => Native.TgeographyseqsetIn(str));

        public static IntPtr TgeometryinstFromMfjson(IntPtr mfjson, int srid)
            => SafeExecution<IntPtr>(() => Native.TgeometryinstFromMfjson(mfjson, srid));

        public static IntPtr TgeometryinstIn(string str)
            => SafeExecution<IntPtr>(() => Native.TgeometryinstIn(str));

        public static IntPtr TgeometryseqFromMfjson(IntPtr mfjson, int srid, int interp)
            => SafeExecution<IntPtr>(() => Native.TgeometryseqFromMfjson(mfjson, srid, interp));

        public static IntPtr TgeometryseqIn(string str, int interp)
            => SafeExecution<IntPtr>(() => Native.TgeometryseqIn(str, interp));

        public static IntPtr TgeometryseqsetFromMfjson(IntPtr mfjson, int srid, int interp)
            => SafeExecution<IntPtr>(() => Native.TgeometryseqsetFromMfjson(mfjson, srid, interp));

        public static IntPtr TgeometryseqsetIn(string str)
            => SafeExecution<IntPtr>(() => Native.TgeometryseqsetIn(str));

        public static IntPtr TspatialToGeomeasIntl(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TspatialToGeomeasIntl(temp));

        public static bool TpointTfloatToGeomeasIntl(IntPtr tpoint, IntPtr meas, bool segmentize, IntPtr result)
            => SafeExecution<bool>(() => Native.TpointTfloatToGeomeasIntl(tpoint, meas, segmentize, result));

        public static IntPtr TgeoScaleGeoIntl(IntPtr temp, IntPtr scale, IntPtr sorigin)
            => SafeExecution<IntPtr>(() => Native.TgeoScaleGeoIntl(temp, scale, sorigin));

        public static void TspatialSetStbox(IntPtr temp, IntPtr result)
            => SafeExecution(() => Native.TspatialSetStbox(temp, result));

        public static void TgeoinstSetStbox(IntPtr inst, IntPtr bbox)
            => SafeExecution(() => Native.TgeoinstSetStbox(inst, bbox));

        public static void TspatialseqSetStbox(IntPtr seq, IntPtr bbox)
            => SafeExecution(() => Native.TspatialseqSetStbox(seq, bbox));

        public static void TspatialseqsetSetStbox(IntPtr ss, IntPtr bbox)
            => SafeExecution(() => Native.TspatialseqsetSetStbox(ss, bbox));

        public static IntPtr TgeoRestrictElevation(IntPtr temp, IntPtr s, bool atfunc)
            => SafeExecution<IntPtr>(() => Native.TgeoRestrictElevation(temp, s, atfunc));

        public static IntPtr TgeoRestrictElevationIntl(IntPtr temp, IntPtr s, bool atfunc)
            => SafeExecution<IntPtr>(() => Native.TgeoRestrictElevationIntl(temp, s, atfunc));

        public static IntPtr TgeoRestrictGeom(IntPtr temp, IntPtr gs, bool atfunc)
            => SafeExecution<IntPtr>(() => Native.TgeoRestrictGeom(temp, gs, atfunc));

        public static IntPtr TgeoRestrictStbox(IntPtr temp, IntPtr bbox, bool border_inc, bool atfunc)
            => SafeExecution<IntPtr>(() => Native.TgeoRestrictStbox(temp, bbox, border_inc, atfunc));

        public static IntPtr TgeoinstRestrictGeom(IntPtr inst, IntPtr gs, bool atfunc)
            => SafeExecution<IntPtr>(() => Native.TgeoinstRestrictGeom(inst, gs, atfunc));

        public static IntPtr TgeoinstRestrictStbox(IntPtr inst, IntPtr bbox, bool border_inc, bool atfunc)
            => SafeExecution<IntPtr>(() => Native.TgeoinstRestrictStbox(inst, bbox, border_inc, atfunc));

        public static IntPtr TgeoseqRestrictGeom(IntPtr seq, IntPtr gs, bool atfunc)
            => SafeExecution<IntPtr>(() => Native.TgeoseqRestrictGeom(seq, gs, atfunc));

        public static IntPtr TgeoseqRestrictStbox(IntPtr seq, IntPtr bbox, bool border_inc, bool atfunc)
            => SafeExecution<IntPtr>(() => Native.TgeoseqRestrictStbox(seq, bbox, border_inc, atfunc));

        public static IntPtr TgeoseqsetRestrictGeom(IntPtr ss, IntPtr gs, bool atfunc)
            => SafeExecution<IntPtr>(() => Native.TgeoseqsetRestrictGeom(ss, gs, atfunc));

        public static IntPtr TgeoseqsetRestrictStbox(IntPtr ss, IntPtr bbox, bool border_inc, bool atfunc)
            => SafeExecution<IntPtr>(() => Native.TgeoseqsetRestrictStbox(ss, bbox, border_inc, atfunc));

        public static IntPtr GeoEdgeCtxMake(IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.GeoEdgeCtxMake(gs));

        public static bool GeoIsPlanarLinear(IntPtr gs)
            => SafeExecution<bool>(() => Native.GeoIsPlanarLinear(gs));

        public static bool GeoClipSubject(IntPtr gs)
            => SafeExecution<bool>(() => Native.GeoClipSubject(gs));

        public static bool GeoIsPlanarAreal(IntPtr gs)
            => SafeExecution<bool>(() => Native.GeoIsPlanarAreal(gs));

        public static bool GeoEveryPartBoundsArea(IntPtr gs)
            => SafeExecution<bool>(() => Native.GeoEveryPartBoundsArea(gs));

        public static bool GeoIsPointSet(IntPtr gs)
            => SafeExecution<bool>(() => Native.GeoIsPointSet(gs));

        public static int GeoMeosCoverage(IntPtr gs)
            => SafeExecution<int>(() => Native.GeoMeosCoverage(gs));

        public static IntPtr GeoPointsCovered(IntPtr pts, IntPtr gs, bool covered)
            => SafeExecution<IntPtr>(() => Native.GeoPointsCovered(pts, gs, covered));

        public static IntPtr GeoClipLinearGeom(IntPtr line, IntPtr gs, bool inside)
            => SafeExecution<IntPtr>(() => Native.GeoClipLinearGeom(line, gs, inside));

        public static void GeoEdgeCtxFree(IntPtr ctx)
            => SafeExecution(() => Native.GeoEdgeCtxFree(ctx));

        public static IntPtr TpointLinearInterGeom(IntPtr temp, IntPtr gs, bool clip)
            => SafeExecution<IntPtr>(() => Native.TpointLinearInterGeom(temp, gs, clip));

        public static IntPtr TpointLinearUnionBoundary(IntPtr temp, IntPtr gs, IntPtr flat)
            => SafeExecution<IntPtr>(() => Native.TpointLinearUnionBoundary(temp, gs, flat));

        public static IntPtr TpointLinearInterGeomCtx(IntPtr temp, IntPtr ctx, bool clip)
            => SafeExecution<IntPtr>(() => Native.TpointLinearInterGeomCtx(temp, ctx, clip));

        public static IntPtr TpointLinearDwithinGeom(IntPtr temp, IntPtr gs, double dist)
            => SafeExecution<IntPtr>(() => Native.TpointLinearDwithinGeom(temp, gs, dist));

        public static IntPtr TpointLinearDwithinGeomCtx(IntPtr temp, IntPtr ctx, double dist)
            => SafeExecution<IntPtr>(() => Native.TpointLinearDwithinGeomCtx(temp, ctx, dist));

        public static IntPtr TpointLinearDistanceGeom(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TpointLinearDistanceGeom(temp, gs));

        public static IntPtr TpointLinearRestrictGeom(IntPtr temp, IntPtr gs, bool atfunc)
            => SafeExecution<IntPtr>(() => Native.TpointLinearRestrictGeom(temp, gs, atfunc));

        public static IntPtr TpointLinearRestrictGeom3d(IntPtr temp, IntPtr gs, bool atfunc)
            => SafeExecution<IntPtr>(() => Native.TpointLinearRestrictGeom3d(temp, gs, atfunc));

        public static int GeomMeosCoverage(IntPtr geom)
            => SafeExecution<int>(() => Native.GeomMeosCoverage(geom));

        public static double StboxNad(IntPtr box1, IntPtr box2, bool spheroid)
            => SafeExecution<double>(() => Native.StboxNad(box1, box2, spheroid));

        public static int SpatialSrid(ulong d, int basetype)
            => SafeExecution<int>(() => Native.SpatialSrid(d, basetype));

        public static bool SpatialSetSrid(ulong d, int basetype, int srid)
            => SafeExecution<bool>(() => Native.SpatialSetSrid(d, basetype, srid));

        public static int TspatialinstSrid(IntPtr inst)
            => SafeExecution<int>(() => Native.TspatialinstSrid(inst));

        public static IntPtr TpointseqAzimuth(IntPtr seq)
            => SafeExecution<IntPtr>(() => Native.TpointseqAzimuth(seq));

        public static IntPtr TpointseqCumulativeLength(IntPtr seq, double prevlength, bool spheroid)
            => SafeExecution<IntPtr>(() => Native.TpointseqCumulativeLength(seq, prevlength, spheroid));

        public static bool TpointseqIsSimple(IntPtr seq)
            => SafeExecution<bool>(() => Native.TpointseqIsSimple(seq));

        public static double TpointseqLength(IntPtr seq, bool spheroid)
            => SafeExecution<double>(() => Native.TpointseqLength(seq, spheroid));

        public static IntPtr TpointseqLinearTrajectory(IntPtr seq, bool unary_union)
            => SafeExecution<IntPtr>(() => Native.TpointseqLinearTrajectory(seq, unary_union));

        public static IntPtr TgeoinstStboxes(IntPtr inst)
            => SafeExecution<IntPtr>(() => Native.TgeoinstStboxes(inst));

        public static IntPtr[] TgeoseqStboxes(IntPtr seq)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TgeoseqStboxes(seq, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] TgeoseqSplitNStboxes(IntPtr seq, int max_count)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TgeoseqSplitNStboxes(seq, max_count, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] TgeoseqSplitEachNStboxes(IntPtr seq, int elem_count)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TgeoseqSplitEachNStboxes(seq, elem_count, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr TpointseqsetAzimuth(IntPtr ss)
            => SafeExecution<IntPtr>(() => Native.TpointseqsetAzimuth(ss));

        public static IntPtr TpointseqsetCumulativeLength(IntPtr ss, bool spheroid)
            => SafeExecution<IntPtr>(() => Native.TpointseqsetCumulativeLength(ss, spheroid));

        public static bool TpointseqsetIsSimple(IntPtr ss)
            => SafeExecution<bool>(() => Native.TpointseqsetIsSimple(ss));

        public static double TpointseqsetLength(IntPtr ss, bool spheroid)
            => SafeExecution<double>(() => Native.TpointseqsetLength(ss, spheroid));

        public static IntPtr[] TgeoseqsetStboxes(IntPtr ss)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TgeoseqsetStboxes(ss, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] TgeoseqsetSplitNStboxes(IntPtr ss, int max_count)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TgeoseqsetSplitNStboxes(ss, max_count, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] TgeoseqsetSplitEachNStboxes(IntPtr ss, int elem_count)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TgeoseqsetSplitEachNStboxes(ss, elem_count, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] TgeoStboxesIntl(IntPtr temp)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TgeoStboxesIntl(temp, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] TgeoSplitNStboxesIntl(IntPtr temp, int box_count)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TgeoSplitNStboxesIntl(temp, box_count, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] TgeoSplitEachNStboxesIntl(IntPtr temp, int elem_count)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TgeoSplitEachNStboxesIntl(temp, elem_count, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] TgeoMergeNStboxesIntl(IntPtr temp, int box_count)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TgeoMergeNStboxesIntl(temp, box_count, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] TgeoMergeEachNStboxesIntl(IntPtr temp, int elem_count)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TgeoMergeEachNStboxesIntl(temp, elem_count, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] TgeoMergeQueryStboxesIntl(IntPtr temp, IntPtr query)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TgeoMergeQueryStboxesIntl(temp, query, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr TpointGetCoord(IntPtr temp, int coord)
            => SafeExecution<IntPtr>(() => Native.TpointGetCoord(temp, coord));

        public static IntPtr TgeominstTgeoginst(IntPtr inst, bool oper)
            => SafeExecution<IntPtr>(() => Native.TgeominstTgeoginst(inst, oper));

        public static IntPtr TgeomseqTgeogseq(IntPtr seq, bool oper)
            => SafeExecution<IntPtr>(() => Native.TgeomseqTgeogseq(seq, oper));

        public static IntPtr TgeomseqsetTgeogseqset(IntPtr ss, bool oper)
            => SafeExecution<IntPtr>(() => Native.TgeomseqsetTgeogseqset(ss, oper));

        public static IntPtr TgeomTgeog(IntPtr temp, bool oper)
            => SafeExecution<IntPtr>(() => Native.TgeomTgeog(temp, oper));

        public static IntPtr TgeoTpoint(IntPtr temp, bool oper)
            => SafeExecution<IntPtr>(() => Native.TgeoTpoint(temp, oper));

        public static void TspatialinstSetSrid(IntPtr inst, int srid)
            => SafeExecution(() => Native.TspatialinstSetSrid(inst, srid));

        public static IntPtr[] TpointseqMakeSimple(IntPtr seq)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TpointseqMakeSimple(seq, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = Marshal.ReadIntPtr(_p, _i * IntPtr.Size); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static void TspatialseqSetSrid(IntPtr seq, int srid)
            => SafeExecution(() => Native.TspatialseqSetSrid(seq, srid));

        public static IntPtr[] TpointseqsetMakeSimple(IntPtr ss)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TpointseqsetMakeSimple(ss, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = Marshal.ReadIntPtr(_p, _i * IntPtr.Size); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static void TspatialseqsetSetSrid(IntPtr ss, int srid)
            => SafeExecution(() => Native.TspatialseqsetSetSrid(ss, srid));

        public static IntPtr TpointseqTwcentroid(IntPtr seq)
            => SafeExecution<IntPtr>(() => Native.TpointseqTwcentroid(seq));

        public static IntPtr TpointseqsetTwcentroid(IntPtr ss)
            => SafeExecution<IntPtr>(() => Native.TpointseqsetTwcentroid(ss));

    }
}
