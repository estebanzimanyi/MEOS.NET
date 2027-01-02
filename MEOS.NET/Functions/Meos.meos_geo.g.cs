#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Structures;

namespace MEOS.NET.Functions
{
    /// <summary>The MEOS functions <c>meos_geo.h</c> declares.</summary>
    public static partial class Meos
    {
        public static IntPtr Box3dMake(double xmin, double xmax, double ymin, double ymax, double zmin, double zmax, int srid)
            => SafeExecution<IntPtr>(() => Native.Box3dMake(xmin, xmax, ymin, ymax, zmin, zmax, srid));

        public static IntPtr Box3dIn(string str)
            => SafeExecution<IntPtr>(() => Native.Box3dIn(str));

        public static string Box3dOut(IntPtr bbox, int maxdd)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.Box3dOut(bbox, maxdd, out _size));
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

        public static IntPtr GboxMake(bool hasz, bool hasm, bool geodetic, double xmin, double xmax, double ymin, double ymax, double zmin, double zmax, double mmin, double mmax)
            => SafeExecution<IntPtr>(() => Native.GboxMake(hasz, hasm, geodetic, xmin, xmax, ymin, ymax, zmin, zmax, mmin, mmax));

        public static IntPtr GboxIn(string str)
            => SafeExecution<IntPtr>(() => Native.GboxIn(str));

        public static string GboxOut(IntPtr bbox, int maxdd)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.GboxOut(bbox, maxdd, out _size));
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

        public static IntPtr GeoAsEwkb(IntPtr gs, byte variant, IntPtr size)
            => SafeExecution<IntPtr>(() => Native.GeoAsEwkb(gs, variant, size));

        public static byte[] GeoarrAsEwkt(IntPtr geoarr, int count, int maxdd)
        {
            IntPtr _p = SafeExecution<IntPtr>(() => Native.GeoarrAsEwkt(geoarr, count, maxdd));
            int _n = count;
            byte[] _out = new byte[_n];
            Marshal.Copy(_p, _out, 0, _n);
            return _out;
        }

        public static byte[] GeoarrAsText(IntPtr geoarr, int count, int maxdd)
        {
            IntPtr _p = SafeExecution<IntPtr>(() => Native.GeoarrAsText(geoarr, count, maxdd));
            int _n = count;
            byte[] _out = new byte[_n];
            Marshal.Copy(_p, _out, 0, _n);
            return _out;
        }

        public static string GeoAsEwkt(IntPtr gs, int maxdd)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.GeoAsEwkt(gs, maxdd, out _size));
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

        public static string GeoAsGeojson(IntPtr gs, int option, int maxdd, string srs)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.GeoAsGeojson(gs, option, maxdd, srs, out _size));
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

        public static string GeoAsHexewkb(IntPtr gs, byte variant)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.GeoAsHexewkb(gs, variant, out _size));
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

        public static string GeoAsHexwkb(IntPtr gs, byte variant)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.GeoAsHexwkb(gs, variant, out _size));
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

        public static string GeoAsSvg(IntPtr gs, bool relative, int maxdd)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.GeoAsSvg(gs, relative, maxdd, out _size));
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

        public static string GeoAsText(IntPtr gs, int maxdd)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.GeoAsText(gs, maxdd, out _size));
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

        public static IntPtr GeoAsWkb(IntPtr gs, byte variant, IntPtr size)
            => SafeExecution<IntPtr>(() => Native.GeoAsWkb(gs, variant, size));

        public static IntPtr GeoFromEwkb(IntPtr wkb, ulong wkb_size, int srid)
            => SafeExecution<IntPtr>(() => Native.GeoFromEwkb(wkb, wkb_size, srid));

        public static IntPtr GeoFromGeojson(string geojson)
            => SafeExecution<IntPtr>(() => Native.GeoFromGeojson(geojson));

        public static IntPtr GeoFromText(string wkt, int srid)
            => SafeExecution<IntPtr>(() => Native.GeoFromText(wkt, srid));

        public static string GeoOut(IntPtr gs)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.GeoOut(gs, out _size));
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

        public static IntPtr GeogFromEwkb(IntPtr wkb, ulong wkb_size)
            => SafeExecution<IntPtr>(() => Native.GeogFromEwkb(wkb, wkb_size));

        public static IntPtr GeogFromEwkt(string ewkt)
            => SafeExecution<IntPtr>(() => Native.GeogFromEwkt(ewkt));

        public static IntPtr GeogFromGeojson(string geojson)
            => SafeExecution<IntPtr>(() => Native.GeogFromGeojson(geojson));

        public static IntPtr GeogFromHexewkb(string hexwkb)
            => SafeExecution<IntPtr>(() => Native.GeogFromHexewkb(hexwkb));

        public static IntPtr GeogIn(string str, int typmod)
            => SafeExecution<IntPtr>(() => Native.GeogIn(str, typmod));

        public static IntPtr GeomFromEwkt(string ewkt)
            => SafeExecution<IntPtr>(() => Native.GeomFromEwkt(ewkt));

        public static IntPtr GeomFromHexewkb(string hexwkb)
            => SafeExecution<IntPtr>(() => Native.GeomFromHexewkb(hexwkb));

        public static IntPtr GeomIn(string str, int typmod)
            => SafeExecution<IntPtr>(() => Native.GeomIn(str, typmod));

        public static IntPtr GeoCopy(IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.GeoCopy(gs));

        public static IntPtr GeogpointMake2d(int srid, double x, double y)
            => SafeExecution<IntPtr>(() => Native.GeogpointMake2d(srid, x, y));

        public static IntPtr GeogpointMake3dz(int srid, double x, double y, double z)
            => SafeExecution<IntPtr>(() => Native.GeogpointMake3dz(srid, x, y, z));

        public static IntPtr GeompointMake2d(int srid, double x, double y)
            => SafeExecution<IntPtr>(() => Native.GeompointMake2d(srid, x, y));

        public static IntPtr GeompointMake3dz(int srid, double x, double y, double z)
            => SafeExecution<IntPtr>(() => Native.GeompointMake3dz(srid, x, y, z));

        public static IntPtr GeomToGeog(IntPtr geom)
            => SafeExecution<IntPtr>(() => Native.GeomToGeog(geom));

        public static IntPtr GeogToGeom(IntPtr geog)
            => SafeExecution<IntPtr>(() => Native.GeogToGeom(geog));

        public static bool GeoIsEmpty(IntPtr gs)
            => SafeExecution<bool>(() => Native.GeoIsEmpty(gs));

        public static bool GeoIsUnitary(IntPtr gs)
            => SafeExecution<bool>(() => Native.GeoIsUnitary(gs));

        public static int GeoMemSize(IntPtr gs)
            => SafeExecution<int>(() => Native.GeoMemSize(gs));

        public static double GeoArea(IntPtr gs, bool spheroid)
            => SafeExecution<double>(() => Native.GeoArea(gs, spheroid));

        public static IntPtr GeoCentroid(IntPtr gs, bool spheroid)
            => SafeExecution<IntPtr>(() => Native.GeoCentroid(gs, spheroid));

        public static double GeoLength(IntPtr gs, bool spheroid)
            => SafeExecution<double>(() => Native.GeoLength(gs, spheroid));

        public static double GeoPerimeter(IntPtr gs, bool spheroid)
            => SafeExecution<double>(() => Native.GeoPerimeter(gs, spheroid));

        public static string? GeoTypename(int geotype)
            => Marshal.PtrToStringUTF8(SafeExecution<IntPtr>(() => Native.GeoTypename(geotype)));

        public static bool GeomAzimuth(IntPtr gs1, IntPtr gs2, IntPtr result)
            => SafeExecution<bool>(() => Native.GeomAzimuth(gs1, gs2, result));

        public static int LineNumPoints(IntPtr gs)
            => SafeExecution<int>(() => Native.LineNumPoints(gs));

        public static IntPtr LinePointN(IntPtr geom, int n)
            => SafeExecution<IntPtr>(() => Native.LinePointN(geom, n));

        public static IntPtr GeoAffine(IntPtr gs, double a, double b, double c, double d, double e, double f, double g, double h, double i, double xoff, double yoff, double zoff)
            => SafeExecution<IntPtr>(() => Native.GeoAffine(gs, a, b, c, d, e, f, g, h, i, xoff, yoff, zoff));

        public static IntPtr GeoReverse(IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.GeoReverse(gs));

        public static IntPtr GeoRotate(IntPtr gs, double angle, double x0, double y0)
            => SafeExecution<IntPtr>(() => Native.GeoRotate(gs, angle, x0, y0));

        public static IntPtr GeoRotateOrigin(IntPtr gs, double angle, IntPtr origin)
            => SafeExecution<IntPtr>(() => Native.GeoRotateOrigin(gs, angle, origin));

        public static IntPtr GeoRotateX(IntPtr gs, double angle)
            => SafeExecution<IntPtr>(() => Native.GeoRotateX(gs, angle));

        public static IntPtr GeoRotateY(IntPtr gs, double angle)
            => SafeExecution<IntPtr>(() => Native.GeoRotateY(gs, angle));

        public static IntPtr GeoRotateZ(IntPtr gs, double angle)
            => SafeExecution<IntPtr>(() => Native.GeoRotateZ(gs, angle));

        public static IntPtr GeoRound(IntPtr gs, int maxdd)
            => SafeExecution<IntPtr>(() => Native.GeoRound(gs, maxdd));

        public static IntPtr GeoScale(IntPtr gs, double xfactor, double yfactor, double zfactor)
            => SafeExecution<IntPtr>(() => Native.GeoScale(gs, xfactor, yfactor, zfactor));

        public static IntPtr GeoScaleGeo(IntPtr gs, IntPtr scale)
            => SafeExecution<IntPtr>(() => Native.GeoScaleGeo(gs, scale));

        public static IntPtr GeoScaleGeoOrigin(IntPtr gs, IntPtr scale, IntPtr sorigin)
            => SafeExecution<IntPtr>(() => Native.GeoScaleGeoOrigin(gs, scale, sorigin));

        public static IntPtr GeoSegmentize(IntPtr gs, double max_seg_length)
            => SafeExecution<IntPtr>(() => Native.GeoSegmentize(gs, max_seg_length));

        public static IntPtr GeoTranslate(IntPtr gs, double deltax, double deltay, double deltaz)
            => SafeExecution<IntPtr>(() => Native.GeoTranslate(gs, deltax, deltay, deltaz));

        public static IntPtr GeoTransscale(IntPtr gs, double deltax, double deltay, double xfactor, double yfactor)
            => SafeExecution<IntPtr>(() => Native.GeoTransscale(gs, deltax, deltay, xfactor, yfactor));

        public static IntPtr GeoSetSrid(IntPtr gs, int srid)
            => SafeExecution<IntPtr>(() => Native.GeoSetSrid(gs, srid));

        public static int GeoSrid(IntPtr gs)
            => SafeExecution<int>(() => Native.GeoSrid(gs));

        public static string? SridSrs(int srid, bool short_crs)
            => Marshal.PtrToStringUTF8(SafeExecution<IntPtr>(() => Native.SridSrs(srid, short_crs)));

        public static int SrsSrid(string srs)
            => SafeExecution<int>(() => Native.SrsSrid(srs));

        public static IntPtr GeoTransform(IntPtr geom, int srid_to)
            => SafeExecution<IntPtr>(() => Native.GeoTransform(geom, srid_to));

        public static IntPtr GeoTransformPipeline(IntPtr gs, string pipelinestr, int srid, bool is_forward)
            => SafeExecution<IntPtr>(() => Native.GeoTransformPipeline(gs, pipelinestr, srid, is_forward));

        public static IntPtr GeoCollectGarray(IntPtr gsarr, int count)
            => SafeExecution<IntPtr>(() => Native.GeoCollectGarray(gsarr, count));

        public static IntPtr GeoMakelineGarray(IntPtr gsarr, int count)
            => SafeExecution<IntPtr>(() => Native.GeoMakelineGarray(gsarr, count));

        public static int GeoNumPoints(IntPtr gs)
            => SafeExecution<int>(() => Native.GeoNumPoints(gs));

        public static int GeoNumGeometries(IntPtr gs)
            => SafeExecution<int>(() => Native.GeoNumGeometries(gs));

        public static IntPtr GeoGeometryN(IntPtr geom, int n)
            => SafeExecution<IntPtr>(() => Native.GeoGeometryN(geom, n));

        public static IntPtr[] GeoPointarr(IntPtr gs)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.GeoPointarr(gs, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = Marshal.ReadIntPtr(_p, _i * IntPtr.Size); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr GeoPoints(IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.GeoPoints(gs));

        public static IntPtr GeomArrayUnion(IntPtr gsarr, int count)
            => SafeExecution<IntPtr>(() => Native.GeomArrayUnion(gsarr, count));

        public static IntPtr GeogArrayUnion(IntPtr gsarr, int count)
            => SafeExecution<IntPtr>(() => Native.GeogArrayUnion(gsarr, count));

        public static IntPtr GeomBoundary(IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.GeomBoundary(gs));

        public static IntPtr GeomBuffer(IntPtr gs, double size, string options)
            => SafeExecution<IntPtr>(() => Native.GeomBuffer(gs, size, options));

        public static IntPtr GeomConvexHull(IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.GeomConvexHull(gs));

        public static IntPtr GeomDifference2d(IntPtr gs1, IntPtr gs2)
            => SafeExecution<IntPtr>(() => Native.GeomDifference2d(gs1, gs2));

        public static bool GeomIsSimple(IntPtr gs)
            => SafeExecution<bool>(() => Native.GeomIsSimple(gs));

        public static IntPtr GeomIntersection2d(IntPtr gs1, IntPtr gs2)
            => SafeExecution<IntPtr>(() => Native.GeomIntersection2d(gs1, gs2));

        public static IntPtr GeomIntersection2dColl(IntPtr gs1, IntPtr gs2)
            => SafeExecution<IntPtr>(() => Native.GeomIntersection2dColl(gs1, gs2));

        public static IntPtr GeomMinimumBoundingRadius(IntPtr geom, IntPtr radius)
            => SafeExecution<IntPtr>(() => Native.GeomMinimumBoundingRadius(geom, radius));

        public static IntPtr GeomOrientedEnvelope(IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.GeomOrientedEnvelope(gs));

        public static IntPtr GeomSymdifference2d(IntPtr gs1, IntPtr gs2)
            => SafeExecution<IntPtr>(() => Native.GeomSymdifference2d(gs1, gs2));

        public static IntPtr GeomUnaryUnion(IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.GeomUnaryUnion(gs));

        public static IntPtr GeomUnion2d(IntPtr gs1, IntPtr gs2)
            => SafeExecution<IntPtr>(() => Native.GeomUnion2d(gs1, gs2));

        public static IntPtr LineInterpolatePoint(IntPtr gs, double distance_fraction, bool repeat, bool spheroid)
            => SafeExecution<IntPtr>(() => Native.LineInterpolatePoint(gs, distance_fraction, repeat, spheroid));

        public static double LineLocatePoint(IntPtr gs1, IntPtr gs2, bool spheroid)
            => SafeExecution<double>(() => Native.LineLocatePoint(gs1, gs2, spheroid));

        public static IntPtr LineSubstring(IntPtr gs, double origin, double to, bool spheroid)
            => SafeExecution<IntPtr>(() => Native.LineSubstring(gs, origin, to, spheroid));

        public static bool GeoContains(IntPtr gs1, IntPtr gs2)
            => SafeExecution<bool>(() => Native.GeoContains(gs1, gs2));

        public static bool GeoCovers(IntPtr gs1, IntPtr gs2)
            => SafeExecution<bool>(() => Native.GeoCovers(gs1, gs2));

        public static bool GeoDisjoint(IntPtr gs1, IntPtr gs2, bool spheroid)
            => SafeExecution<bool>(() => Native.GeoDisjoint(gs1, gs2, spheroid));

        public static bool GeoDwithin(IntPtr gs1, IntPtr gs2, double dist, bool spheroid)
            => SafeExecution<bool>(() => Native.GeoDwithin(gs1, gs2, dist, spheroid));

        public static bool GeoIntersects(IntPtr gs1, IntPtr gs2, bool spheroid)
            => SafeExecution<bool>(() => Native.GeoIntersects(gs1, gs2, spheroid));

        public static string GeoRelate(IntPtr gs1, IntPtr gs2)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.GeoRelate(gs1, gs2, out _size));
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

        public static bool GeoRelatePattern(IntPtr gs1, IntPtr gs2, string patt)
            => SafeExecution<bool>(() => Native.GeoRelatePattern(gs1, gs2, patt));

        public static bool GeoTouches(IntPtr gs1, IntPtr gs2)
            => SafeExecution<bool>(() => Native.GeoTouches(gs1, gs2));

        public static IntPtr[] GeoStboxes(IntPtr gs)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.GeoStboxes(gs, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] GeoMergeEachNStboxes(IntPtr gs, int elem_count)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.GeoMergeEachNStboxes(gs, elem_count, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] GeoMergeNStboxes(IntPtr gs, int box_count)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.GeoMergeNStboxes(gs, box_count, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] GeoMergeQueryStboxes(IntPtr gs, IntPtr query)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.GeoMergeQueryStboxes(gs, query, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] GeoSplitEachNStboxes(IntPtr gs, int elem_count)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.GeoSplitEachNStboxes(gs, elem_count, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] GeoSplitNStboxes(IntPtr gs, int box_count)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.GeoSplitNStboxes(gs, box_count, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static double GeoDistance(IntPtr gs1, IntPtr gs2, bool spheroid)
            => SafeExecution<double>(() => Native.GeoDistance(gs1, gs2, spheroid));

        public static double GeoMaxDistance(IntPtr gs1, IntPtr gs2)
            => SafeExecution<double>(() => Native.GeoMaxDistance(gs1, gs2));

        public static IntPtr GeoShortestline(IntPtr gs1, IntPtr gs2, bool spheroid)
            => SafeExecution<IntPtr>(() => Native.GeoShortestline(gs1, gs2, spheroid));

        public static int GeoEquals(IntPtr gs1, IntPtr gs2)
            => SafeExecution<int>(() => Native.GeoEquals(gs1, gs2));

        public static bool GeoSame(IntPtr gs1, IntPtr gs2)
            => SafeExecution<bool>(() => Native.GeoSame(gs1, gs2));

        public static IntPtr GeogsetIn(string str)
            => SafeExecution<IntPtr>(() => Native.GeogsetIn(str));

        public static IntPtr GeomsetIn(string str)
            => SafeExecution<IntPtr>(() => Native.GeomsetIn(str));

        public static string SpatialsetAsText(IntPtr set, int maxdd)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.SpatialsetAsText(set, maxdd, out _size));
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

        public static IntPtr SpatialsetAsEwkb(IntPtr s, byte variant, IntPtr size_out)
            => SafeExecution<IntPtr>(() => Native.SpatialsetAsEwkb(s, variant, size_out));

        public static string SpatialsetAsEwkt(IntPtr set, int maxdd)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.SpatialsetAsEwkt(set, maxdd, out _size));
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

        public static string SpatialsetAsHexewkb(IntPtr s, byte variant)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.SpatialsetAsHexewkb(s, variant, out _size));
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

        public static IntPtr GeosetMake(IntPtr values, int count)
            => SafeExecution<IntPtr>(() => Native.GeosetMake(values, count));

        public static IntPtr GeoToSet(IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.GeoToSet(gs));

        public static IntPtr GeosetToGeo(IntPtr s)
            => SafeExecution<IntPtr>(() => Native.GeosetToGeo(s));

        public static IntPtr SpatialsetToGeom(IntPtr s)
            => SafeExecution<IntPtr>(() => Native.SpatialsetToGeom(s));

        public static IntPtr SpatialsetToGeog(IntPtr s)
            => SafeExecution<IntPtr>(() => Native.SpatialsetToGeog(s));

        public static IntPtr GeomsetToGeogset(IntPtr s)
            => SafeExecution<IntPtr>(() => Native.GeomsetToGeogset(s));

        public static IntPtr GeogsetToGeomset(IntPtr s)
            => SafeExecution<IntPtr>(() => Native.GeogsetToGeomset(s));

        public static IntPtr GeosetEndValue(IntPtr s)
            => SafeExecution<IntPtr>(() => Native.GeosetEndValue(s));

        public static IntPtr GeosetStartValue(IntPtr s)
            => SafeExecution<IntPtr>(() => Native.GeosetStartValue(s));

        public static bool GeosetValueN(IntPtr s, int n, IntPtr result)
            => SafeExecution<bool>(() => Native.GeosetValueN(s, n, result));

        public static IntPtr[] GeosetValues(IntPtr s)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.GeosetValues(s, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = Marshal.ReadIntPtr(_p, _i * IntPtr.Size); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static bool ContainedGeoSet(IntPtr gs, IntPtr s)
            => SafeExecution<bool>(() => Native.ContainedGeoSet(gs, s));

        public static bool ContainsSetGeo(IntPtr s, IntPtr gs)
            => SafeExecution<bool>(() => Native.ContainsSetGeo(s, gs));

        public static IntPtr GeoUnionTransfn(IntPtr state, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.GeoUnionTransfn(state, gs));

        public static IntPtr IntersectionGeoSet(IntPtr gs, IntPtr s)
            => SafeExecution<IntPtr>(() => Native.IntersectionGeoSet(gs, s));

        public static IntPtr IntersectionSetGeo(IntPtr s, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.IntersectionSetGeo(s, gs));

        public static IntPtr MinusGeoSet(IntPtr gs, IntPtr s)
            => SafeExecution<IntPtr>(() => Native.MinusGeoSet(gs, s));

        public static IntPtr MinusSetGeo(IntPtr s, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.MinusSetGeo(s, gs));

        public static IntPtr UnionGeoSet(IntPtr gs, IntPtr s)
            => SafeExecution<IntPtr>(() => Native.UnionGeoSet(gs, s));

        public static IntPtr UnionSetGeo(IntPtr s, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.UnionSetGeo(s, gs));

        public static double DistanceGeosetGeoset(IntPtr s1, IntPtr s2, bool spheroid)
            => SafeExecution<double>(() => Native.DistanceGeosetGeoset(s1, s2, spheroid));

        public static double DistanceSetGeo(IntPtr s, IntPtr gs, bool spheroid)
            => SafeExecution<double>(() => Native.DistanceSetGeo(s, gs, spheroid));

        public static IntPtr SpatialsetSetSrid(IntPtr s, int srid)
            => SafeExecution<IntPtr>(() => Native.SpatialsetSetSrid(s, srid));

        public static int SpatialsetSrid(IntPtr s)
            => SafeExecution<int>(() => Native.SpatialsetSrid(s));

        public static IntPtr SpatialsetTransform(IntPtr s, int srid)
            => SafeExecution<IntPtr>(() => Native.SpatialsetTransform(s, srid));

        public static IntPtr SpatialsetTransformPipeline(IntPtr s, string pipelinestr, int srid, bool is_forward)
            => SafeExecution<IntPtr>(() => Native.SpatialsetTransformPipeline(s, pipelinestr, srid, is_forward));

        public static IntPtr StboxAsEwkb(IntPtr bbox, byte variant, IntPtr size_out)
            => SafeExecution<IntPtr>(() => Native.StboxAsEwkb(bbox, variant, size_out));

        public static string StboxAsHexewkb(IntPtr bbox, byte variant)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.StboxAsHexewkb(bbox, variant, out _size));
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

        public static string StboxAsHexwkb(IntPtr bbox, byte variant)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.StboxAsHexwkb(bbox, variant, out _size));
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

        public static string StboxAsText(IntPtr bbox, int maxdd)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.StboxAsText(bbox, maxdd, out _size));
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

        public static IntPtr StboxAsWkb(IntPtr bbox, byte variant, IntPtr size_out)
            => SafeExecution<IntPtr>(() => Native.StboxAsWkb(bbox, variant, size_out));

        public static IntPtr StboxFromHexwkb(string hexwkb)
            => SafeExecution<IntPtr>(() => Native.StboxFromHexwkb(hexwkb));

        public static IntPtr StboxFromWkb(IntPtr wkb, ulong size)
            => SafeExecution<IntPtr>(() => Native.StboxFromWkb(wkb, size));

        public static IntPtr StboxIn(string str)
            => SafeExecution<IntPtr>(() => Native.StboxIn(str));

        public static string StboxOut(IntPtr bbox, int maxdd)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.StboxOut(bbox, maxdd, out _size));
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

        public static IntPtr GeoTimestamptzToStbox(IntPtr gs, long t)
            => SafeExecution<IntPtr>(() => Native.GeoTimestamptzToStbox(gs, t));

        public static IntPtr GeoTstzspanToStbox(IntPtr gs, IntPtr s)
            => SafeExecution<IntPtr>(() => Native.GeoTstzspanToStbox(gs, s));

        public static IntPtr StboxCopy(IntPtr bbox)
            => SafeExecution<IntPtr>(() => Native.StboxCopy(bbox));

        public static IntPtr StboxMake(bool hasx, bool hasz, bool geodetic, int srid, double xmin, double xmax, double ymin, double ymax, double zmin, double zmax, IntPtr s)
            => SafeExecution<IntPtr>(() => Native.StboxMake(hasx, hasz, geodetic, srid, xmin, xmax, ymin, ymax, zmin, zmax, s));

        public static IntPtr GeoToStbox(IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.GeoToStbox(gs));

        public static IntPtr SpatialsetToStbox(IntPtr s)
            => SafeExecution<IntPtr>(() => Native.SpatialsetToStbox(s));

        public static IntPtr StboxToBox3d(IntPtr bbox)
            => SafeExecution<IntPtr>(() => Native.StboxToBox3d(bbox));

        public static IntPtr StboxToGbox(IntPtr bbox)
            => SafeExecution<IntPtr>(() => Native.StboxToGbox(bbox));

        public static IntPtr StboxToGeo(IntPtr bbox)
            => SafeExecution<IntPtr>(() => Native.StboxToGeo(bbox));

        public static IntPtr StboxToGeom(IntPtr bbox)
            => SafeExecution<IntPtr>(() => Native.StboxToGeom(bbox));

        public static IntPtr StboxToGeog(IntPtr bbox)
            => SafeExecution<IntPtr>(() => Native.StboxToGeog(bbox));

        public static IntPtr StboxToTstzspan(IntPtr bbox)
            => SafeExecution<IntPtr>(() => Native.StboxToTstzspan(bbox));

        public static IntPtr TimestamptzToStbox(long t)
            => SafeExecution<IntPtr>(() => Native.TimestamptzToStbox(t));

        public static IntPtr TstzsetToStbox(IntPtr s)
            => SafeExecution<IntPtr>(() => Native.TstzsetToStbox(s));

        public static IntPtr TstzspanToStbox(IntPtr s)
            => SafeExecution<IntPtr>(() => Native.TstzspanToStbox(s));

        public static IntPtr TstzspansetToStbox(IntPtr ss)
            => SafeExecution<IntPtr>(() => Native.TstzspansetToStbox(ss));

        public static double StboxArea(IntPtr bbox, bool spheroid)
            => SafeExecution<double>(() => Native.StboxArea(bbox, spheroid));

        public static uint StboxHash(IntPtr bbox)
            => SafeExecution<uint>(() => Native.StboxHash(bbox));

        public static ulong StboxHashExtended(IntPtr bbox, ulong seed)
            => SafeExecution<ulong>(() => Native.StboxHashExtended(bbox, seed));

        public static bool StboxHast(IntPtr bbox)
            => SafeExecution<bool>(() => Native.StboxHast(bbox));

        public static bool StboxHasx(IntPtr bbox)
            => SafeExecution<bool>(() => Native.StboxHasx(bbox));

        public static bool StboxHasz(IntPtr bbox)
            => SafeExecution<bool>(() => Native.StboxHasz(bbox));

        public static bool StboxIsgeodetic(IntPtr bbox)
            => SafeExecution<bool>(() => Native.StboxIsgeodetic(bbox));

        public static double StboxPerimeter(IntPtr bbox, bool spheroid)
            => SafeExecution<double>(() => Native.StboxPerimeter(bbox, spheroid));

        public static bool StboxTmax(IntPtr bbox, IntPtr result)
            => SafeExecution<bool>(() => Native.StboxTmax(bbox, result));

        public static bool StboxTmaxInc(IntPtr bbox, IntPtr result)
            => SafeExecution<bool>(() => Native.StboxTmaxInc(bbox, result));

        public static bool StboxTmin(IntPtr bbox, IntPtr result)
            => SafeExecution<bool>(() => Native.StboxTmin(bbox, result));

        public static bool StboxTminInc(IntPtr bbox, IntPtr result)
            => SafeExecution<bool>(() => Native.StboxTminInc(bbox, result));

        public static double StboxVolume(IntPtr bbox)
            => SafeExecution<double>(() => Native.StboxVolume(bbox));

        public static bool StboxXmax(IntPtr bbox, IntPtr result)
            => SafeExecution<bool>(() => Native.StboxXmax(bbox, result));

        public static bool StboxXmin(IntPtr bbox, IntPtr result)
            => SafeExecution<bool>(() => Native.StboxXmin(bbox, result));

        public static bool StboxYmax(IntPtr bbox, IntPtr result)
            => SafeExecution<bool>(() => Native.StboxYmax(bbox, result));

        public static bool StboxYmin(IntPtr bbox, IntPtr result)
            => SafeExecution<bool>(() => Native.StboxYmin(bbox, result));

        public static bool StboxZmax(IntPtr bbox, IntPtr result)
            => SafeExecution<bool>(() => Native.StboxZmax(bbox, result));

        public static bool StboxZmin(IntPtr bbox, IntPtr result)
            => SafeExecution<bool>(() => Native.StboxZmin(bbox, result));

        public static IntPtr StboxExpandSpace(IntPtr bbox, double d)
            => SafeExecution<IntPtr>(() => Native.StboxExpandSpace(bbox, d));

        public static IntPtr StboxExpandTime(IntPtr bbox, IntPtr interv)
            => SafeExecution<IntPtr>(() => Native.StboxExpandTime(bbox, interv));

        public static IntPtr StboxGetSpace(IntPtr bbox)
            => SafeExecution<IntPtr>(() => Native.StboxGetSpace(bbox));

        public static IntPtr[] StboxQuadSplit(IntPtr bbox)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.StboxQuadSplit(bbox, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr StboxRound(IntPtr bbox, int maxdd)
            => SafeExecution<IntPtr>(() => Native.StboxRound(bbox, maxdd));

        public static IntPtr StboxScaleTime(IntPtr bbox, IntPtr duration)
            => SafeExecution<IntPtr>(() => Native.StboxScaleTime(bbox, duration));

        public static IntPtr StboxShiftScaleTime(IntPtr bbox, IntPtr shift, IntPtr duration)
            => SafeExecution<IntPtr>(() => Native.StboxShiftScaleTime(bbox, shift, duration));

        public static IntPtr StboxShiftTime(IntPtr bbox, IntPtr shift)
            => SafeExecution<IntPtr>(() => Native.StboxShiftTime(bbox, shift));

        public static IntPtr[] StboxarrRound(IntPtr boxarr, int count, int maxdd)
        {
            IntPtr _p = SafeExecution<IntPtr>(() => Native.StboxarrRound(boxarr, count, maxdd));
            int _n = count;
            IntPtr[] _out = new IntPtr[_n];
            for (int _i = 0; _i < _n; _i++)
            { _out[_i] = IntPtr.Add(_p, _i * 80); }
            return _out;
        }

        public static IntPtr StboxSetSrid(IntPtr bbox, int srid)
            => SafeExecution<IntPtr>(() => Native.StboxSetSrid(bbox, srid));

        public static int StboxSrid(IntPtr bbox)
            => SafeExecution<int>(() => Native.StboxSrid(bbox));

        public static IntPtr StboxTransform(IntPtr bbox, int srid)
            => SafeExecution<IntPtr>(() => Native.StboxTransform(bbox, srid));

        public static IntPtr StboxTransformPipeline(IntPtr bbox, string pipelinestr, int srid, bool is_forward)
            => SafeExecution<IntPtr>(() => Native.StboxTransformPipeline(bbox, pipelinestr, srid, is_forward));

        public static bool AdjacentStboxStbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.AdjacentStboxStbox(box1, box2));

        public static bool ContainedStboxStbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.ContainedStboxStbox(box1, box2));

        public static bool ContainsStboxStbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.ContainsStboxStbox(box1, box2));

        public static bool OverlapsStboxStbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.OverlapsStboxStbox(box1, box2));

        public static bool SameStboxStbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.SameStboxStbox(box1, box2));

        public static bool AboveStboxStbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.AboveStboxStbox(box1, box2));

        public static bool AfterStboxStbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.AfterStboxStbox(box1, box2));

        public static bool BackStboxStbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.BackStboxStbox(box1, box2));

        public static bool BeforeStboxStbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.BeforeStboxStbox(box1, box2));

        public static bool BelowStboxStbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.BelowStboxStbox(box1, box2));

        public static bool FrontStboxStbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.FrontStboxStbox(box1, box2));

        public static bool LeftStboxStbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.LeftStboxStbox(box1, box2));

        public static bool OveraboveStboxStbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.OveraboveStboxStbox(box1, box2));

        public static bool OverafterStboxStbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.OverafterStboxStbox(box1, box2));

        public static bool OverbackStboxStbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.OverbackStboxStbox(box1, box2));

        public static bool OverbeforeStboxStbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.OverbeforeStboxStbox(box1, box2));

        public static bool OverbelowStboxStbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.OverbelowStboxStbox(box1, box2));

        public static bool OverfrontStboxStbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.OverfrontStboxStbox(box1, box2));

        public static bool OverleftStboxStbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.OverleftStboxStbox(box1, box2));

        public static bool OverrightStboxStbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.OverrightStboxStbox(box1, box2));

        public static bool RightStboxStbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.RightStboxStbox(box1, box2));

        public static bool AdjacentStboxTstzspan(IntPtr bbox, IntPtr s)
            => SafeExecution<bool>(() => Native.AdjacentStboxTstzspan(bbox, s));

        public static bool AdjacentTstzspanStbox(IntPtr s, IntPtr bbox)
            => SafeExecution<bool>(() => Native.AdjacentTstzspanStbox(s, bbox));

        public static bool ContainedStboxTstzspan(IntPtr bbox, IntPtr s)
            => SafeExecution<bool>(() => Native.ContainedStboxTstzspan(bbox, s));

        public static bool ContainedTstzspanStbox(IntPtr s, IntPtr bbox)
            => SafeExecution<bool>(() => Native.ContainedTstzspanStbox(s, bbox));

        public static bool ContainsStboxTstzspan(IntPtr bbox, IntPtr s)
            => SafeExecution<bool>(() => Native.ContainsStboxTstzspan(bbox, s));

        public static bool ContainsTstzspanStbox(IntPtr s, IntPtr bbox)
            => SafeExecution<bool>(() => Native.ContainsTstzspanStbox(s, bbox));

        public static bool OverlapsStboxTstzspan(IntPtr bbox, IntPtr s)
            => SafeExecution<bool>(() => Native.OverlapsStboxTstzspan(bbox, s));

        public static bool OverlapsTstzspanStbox(IntPtr s, IntPtr bbox)
            => SafeExecution<bool>(() => Native.OverlapsTstzspanStbox(s, bbox));

        public static bool SameStboxTstzspan(IntPtr bbox, IntPtr s)
            => SafeExecution<bool>(() => Native.SameStboxTstzspan(bbox, s));

        public static bool SameTstzspanStbox(IntPtr s, IntPtr bbox)
            => SafeExecution<bool>(() => Native.SameTstzspanStbox(s, bbox));

        public static bool AfterStboxTstzspan(IntPtr bbox, IntPtr s)
            => SafeExecution<bool>(() => Native.AfterStboxTstzspan(bbox, s));

        public static bool AfterTstzspanStbox(IntPtr s, IntPtr bbox)
            => SafeExecution<bool>(() => Native.AfterTstzspanStbox(s, bbox));

        public static bool BeforeStboxTstzspan(IntPtr bbox, IntPtr s)
            => SafeExecution<bool>(() => Native.BeforeStboxTstzspan(bbox, s));

        public static bool BeforeTstzspanStbox(IntPtr s, IntPtr bbox)
            => SafeExecution<bool>(() => Native.BeforeTstzspanStbox(s, bbox));

        public static bool OverafterStboxTstzspan(IntPtr bbox, IntPtr s)
            => SafeExecution<bool>(() => Native.OverafterStboxTstzspan(bbox, s));

        public static bool OverafterTstzspanStbox(IntPtr s, IntPtr bbox)
            => SafeExecution<bool>(() => Native.OverafterTstzspanStbox(s, bbox));

        public static bool OverbeforeStboxTstzspan(IntPtr bbox, IntPtr s)
            => SafeExecution<bool>(() => Native.OverbeforeStboxTstzspan(bbox, s));

        public static bool OverbeforeTstzspanStbox(IntPtr s, IntPtr bbox)
            => SafeExecution<bool>(() => Native.OverbeforeTstzspanStbox(s, bbox));

        public static bool AdjacentStboxTstzspanset(IntPtr bbox, IntPtr ss)
            => SafeExecution<bool>(() => Native.AdjacentStboxTstzspanset(bbox, ss));

        public static bool AdjacentTstzspansetStbox(IntPtr ss, IntPtr bbox)
            => SafeExecution<bool>(() => Native.AdjacentTstzspansetStbox(ss, bbox));

        public static bool ContainedStboxTstzspanset(IntPtr bbox, IntPtr ss)
            => SafeExecution<bool>(() => Native.ContainedStboxTstzspanset(bbox, ss));

        public static bool ContainedTstzspansetStbox(IntPtr ss, IntPtr bbox)
            => SafeExecution<bool>(() => Native.ContainedTstzspansetStbox(ss, bbox));

        public static bool ContainsStboxTstzspanset(IntPtr bbox, IntPtr ss)
            => SafeExecution<bool>(() => Native.ContainsStboxTstzspanset(bbox, ss));

        public static bool ContainsTstzspansetStbox(IntPtr ss, IntPtr bbox)
            => SafeExecution<bool>(() => Native.ContainsTstzspansetStbox(ss, bbox));

        public static bool OverlapsStboxTstzspanset(IntPtr bbox, IntPtr ss)
            => SafeExecution<bool>(() => Native.OverlapsStboxTstzspanset(bbox, ss));

        public static bool OverlapsTstzspansetStbox(IntPtr ss, IntPtr bbox)
            => SafeExecution<bool>(() => Native.OverlapsTstzspansetStbox(ss, bbox));

        public static bool SameStboxTstzspanset(IntPtr bbox, IntPtr ss)
            => SafeExecution<bool>(() => Native.SameStboxTstzspanset(bbox, ss));

        public static bool SameTstzspansetStbox(IntPtr ss, IntPtr bbox)
            => SafeExecution<bool>(() => Native.SameTstzspansetStbox(ss, bbox));

        public static bool AfterStboxTstzspanset(IntPtr bbox, IntPtr ss)
            => SafeExecution<bool>(() => Native.AfterStboxTstzspanset(bbox, ss));

        public static bool AfterTstzspansetStbox(IntPtr ss, IntPtr bbox)
            => SafeExecution<bool>(() => Native.AfterTstzspansetStbox(ss, bbox));

        public static bool BeforeStboxTstzspanset(IntPtr bbox, IntPtr ss)
            => SafeExecution<bool>(() => Native.BeforeStboxTstzspanset(bbox, ss));

        public static bool BeforeTstzspansetStbox(IntPtr ss, IntPtr bbox)
            => SafeExecution<bool>(() => Native.BeforeTstzspansetStbox(ss, bbox));

        public static bool OverafterStboxTstzspanset(IntPtr bbox, IntPtr ss)
            => SafeExecution<bool>(() => Native.OverafterStboxTstzspanset(bbox, ss));

        public static bool OverafterTstzspansetStbox(IntPtr ss, IntPtr bbox)
            => SafeExecution<bool>(() => Native.OverafterTstzspansetStbox(ss, bbox));

        public static bool OverbeforeStboxTstzspanset(IntPtr bbox, IntPtr ss)
            => SafeExecution<bool>(() => Native.OverbeforeStboxTstzspanset(bbox, ss));

        public static bool OverbeforeTstzspansetStbox(IntPtr ss, IntPtr bbox)
            => SafeExecution<bool>(() => Native.OverbeforeTstzspansetStbox(ss, bbox));

        public static IntPtr UnionStboxStbox(IntPtr box1, IntPtr box2, bool strict)
            => SafeExecution<IntPtr>(() => Native.UnionStboxStbox(box1, box2, strict));

        public static IntPtr IntersectionStboxStbox(IntPtr box1, IntPtr box2)
            => SafeExecution<IntPtr>(() => Native.IntersectionStboxStbox(box1, box2));

        public static int StboxCmp(IntPtr box1, IntPtr box2)
            => SafeExecution<int>(() => Native.StboxCmp(box1, box2));

        public static bool StboxEq(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.StboxEq(box1, box2));

        public static bool StboxGe(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.StboxGe(box1, box2));

        public static bool StboxGt(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.StboxGt(box1, box2));

        public static bool StboxLe(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.StboxLe(box1, box2));

        public static bool StboxLt(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.StboxLt(box1, box2));

        public static bool StboxNe(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.StboxNe(box1, box2));

        public static IntPtr StboxSortkey(IntPtr bbox, IntPtr size)
            => SafeExecution<IntPtr>(() => Native.StboxSortkey(bbox, size));

        public static IntPtr TgeogpointFromMfjson(string str)
            => SafeExecution<IntPtr>(() => Native.TgeogpointFromMfjson(str));

        public static IntPtr TgeogpointIn(string str)
            => SafeExecution<IntPtr>(() => Native.TgeogpointIn(str));

        public static IntPtr TgeographyFromMfjson(string mfjson)
            => SafeExecution<IntPtr>(() => Native.TgeographyFromMfjson(mfjson));

        public static IntPtr TgeographyIn(string str)
            => SafeExecution<IntPtr>(() => Native.TgeographyIn(str));

        public static IntPtr TgeometryFromMfjson(string str)
            => SafeExecution<IntPtr>(() => Native.TgeometryFromMfjson(str));

        public static IntPtr TgeometryIn(string str)
            => SafeExecution<IntPtr>(() => Native.TgeometryIn(str));

        public static IntPtr TgeompointFromMfjson(string str)
            => SafeExecution<IntPtr>(() => Native.TgeompointFromMfjson(str));

        public static IntPtr TgeompointIn(string str)
            => SafeExecution<IntPtr>(() => Native.TgeompointIn(str));

        public static IntPtr TspatialAsEwkb(IntPtr temp, byte variant, IntPtr size_out)
            => SafeExecution<IntPtr>(() => Native.TspatialAsEwkb(temp, variant, size_out));

        public static string TspatialAsEwkt(IntPtr temp, int maxdd)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.TspatialAsEwkt(temp, maxdd, out _size));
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

        public static string TspatialAsHexewkb(IntPtr temp, byte variant)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.TspatialAsHexewkb(temp, variant, out _size));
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

        public static string TspatialAsText(IntPtr temp, int maxdd)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.TspatialAsText(temp, maxdd, out _size));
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

        public static byte[] TspatialarrAsEwkt(IntPtr temparr, int count, int maxdd)
        {
            IntPtr _p = SafeExecution<IntPtr>(() => Native.TspatialarrAsEwkt(temparr, count, maxdd));
            int _n = count;
            byte[] _out = new byte[_n];
            Marshal.Copy(_p, _out, 0, _n);
            return _out;
        }

        public static byte[] TspatialarrAsText(IntPtr temparr, int count, int maxdd)
        {
            IntPtr _p = SafeExecution<IntPtr>(() => Native.TspatialarrAsText(temparr, count, maxdd));
            int _n = count;
            byte[] _out = new byte[_n];
            Marshal.Copy(_p, _out, 0, _n);
            return _out;
        }

        public static IntPtr TgeoFromBaseTemp(IntPtr gs, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TgeoFromBaseTemp(gs, temp));

        public static IntPtr TgeoinstMake(IntPtr gs, long t)
            => SafeExecution<IntPtr>(() => Native.TgeoinstMake(gs, t));

        public static IntPtr TgeoseqFromBaseTstzset(IntPtr gs, IntPtr s)
            => SafeExecution<IntPtr>(() => Native.TgeoseqFromBaseTstzset(gs, s));

        public static IntPtr TgeoseqFromBaseTstzspan(IntPtr gs, IntPtr s, int interp)
            => SafeExecution<IntPtr>(() => Native.TgeoseqFromBaseTstzspan(gs, s, interp));

        public static IntPtr TgeoseqsetFromBaseTstzspanset(IntPtr gs, IntPtr ss, int interp)
            => SafeExecution<IntPtr>(() => Native.TgeoseqsetFromBaseTstzspanset(gs, ss, interp));

        public static IntPtr TpointFromBaseTemp(IntPtr gs, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TpointFromBaseTemp(gs, temp));

        public static IntPtr TpointinstMake(IntPtr gs, long t)
            => SafeExecution<IntPtr>(() => Native.TpointinstMake(gs, t));

        public static IntPtr TpointseqFromBaseTstzset(IntPtr gs, IntPtr s)
            => SafeExecution<IntPtr>(() => Native.TpointseqFromBaseTstzset(gs, s));

        public static IntPtr TpointseqFromBaseTstzspan(IntPtr gs, IntPtr s, int interp)
            => SafeExecution<IntPtr>(() => Native.TpointseqFromBaseTstzspan(gs, s, interp));

        public static IntPtr TpointseqMakeCoords(IntPtr xcoords, IntPtr ycoords, IntPtr zcoords, IntPtr times, int count, int srid, bool geodetic, bool lower_inc, bool upper_inc, int interp, bool normalize)
            => SafeExecution<IntPtr>(() => Native.TpointseqMakeCoords(xcoords, ycoords, zcoords, times, count, srid, geodetic, lower_inc, upper_inc, interp, normalize));

        public static IntPtr TpointseqsetFromBaseTstzspanset(IntPtr gs, IntPtr ss, int interp)
            => SafeExecution<IntPtr>(() => Native.TpointseqsetFromBaseTstzspanset(gs, ss, interp));

        public static IntPtr Box3dToStbox(IntPtr bbox)
            => SafeExecution<IntPtr>(() => Native.Box3dToStbox(bbox));

        public static IntPtr GboxToStbox(IntPtr bbox)
            => SafeExecution<IntPtr>(() => Native.GboxToStbox(bbox));

        public static IntPtr GeomeasToTpoint(IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.GeomeasToTpoint(gs));

        public static IntPtr TgeogpointToTgeography(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TgeogpointToTgeography(temp));

        public static IntPtr TgeographyToTgeogpoint(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TgeographyToTgeogpoint(temp));

        public static IntPtr TgeographyToTgeometry(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TgeographyToTgeometry(temp));

        public static IntPtr TgeometryToTgeography(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TgeometryToTgeography(temp));

        public static IntPtr TgeogpointToTgeompoint(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TgeogpointToTgeompoint(temp));

        public static IntPtr TgeompointToTgeogpoint(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TgeompointToTgeogpoint(temp));

        public static IntPtr TgeometryToTgeompoint(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TgeometryToTgeompoint(temp));

        public static IntPtr TgeompointToTgeometry(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TgeompointToTgeometry(temp));

        public static (IntPtr, long[])? TpointAsMvtgeom(IntPtr temp, IntPtr bounds, int extent, int buffer, bool clip_geom, bool syncdist)
        {
            IntPtr _out_timesarr = Marshal.AllocHGlobal(IntPtr.Size);
            IntPtr _count_count = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _value = SafeExecution<IntPtr>(() => Native.TpointAsMvtgeom(temp, bounds, extent, buffer, clip_geom, syncdist, _out_timesarr, _count_count));
                if (_value == IntPtr.Zero)
                {
                    return null;
                }

                int _n = Marshal.ReadInt32(_count_count);
                IntPtr __out_timesarr_arr = Marshal.ReadIntPtr(_out_timesarr);
                long[] __out_timesarr_out = new long[_n];
                Marshal.Copy(__out_timesarr_arr, __out_timesarr_out, 0, _n);
                return (_value, __out_timesarr_out);
            }
            finally
            {
            Marshal.FreeHGlobal(_out_timesarr);
            Marshal.FreeHGlobal(_count_count);
            }
        }

        public static bool TpointTfloatToGeomeas(IntPtr tpoint, IntPtr measure, bool segmentize, IntPtr result)
            => SafeExecution<bool>(() => Native.TpointTfloatToGeomeas(tpoint, measure, segmentize, result));

        public static IntPtr TgeoToGeomeas(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TgeoToGeomeas(temp));

        public static IntPtr TpointToGeomeas(IntPtr tpoint, bool segmentize)
            => SafeExecution<IntPtr>(() => Native.TpointToGeomeas(tpoint, segmentize));

        public static IntPtr TspatialToStbox(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TspatialToStbox(temp));

        public static bool BearingPointPoint(IntPtr gs1, IntPtr gs2, IntPtr result)
            => SafeExecution<bool>(() => Native.BearingPointPoint(gs1, gs2, result));

        public static IntPtr BearingPointTpoint(IntPtr gs, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.BearingPointTpoint(gs, temp));

        public static IntPtr BearingTpointPoint(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.BearingTpointPoint(temp, gs));

        public static IntPtr BearingTpointTpoint(IntPtr temp1, IntPtr temp2)
            => SafeExecution<IntPtr>(() => Native.BearingTpointTpoint(temp1, temp2));

        public static IntPtr TgeoCentroid(IntPtr temp, bool spheroid)
            => SafeExecution<IntPtr>(() => Native.TgeoCentroid(temp, spheroid));

        public static IntPtr TgeoConvexHull(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TgeoConvexHull(temp));

        public static IntPtr TgeoEndValue(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TgeoEndValue(temp));

        public static double TgeoSpaceTimeVolume(IntPtr temp, bool spheroid)
            => SafeExecution<double>(() => Native.TgeoSpaceTimeVolume(temp, spheroid));

        public static IntPtr TgeoStartValue(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TgeoStartValue(temp));

        public static IntPtr TgeoTraversedArea(IntPtr temp, bool unary_union)
            => SafeExecution<IntPtr>(() => Native.TgeoTraversedArea(temp, unary_union));

        public static IntPtr TgeoValue(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TgeoValue(temp));

        public static bool TgeoValueAtTimestamptz(IntPtr temp, long t, bool strict, IntPtr result)
            => SafeExecution<bool>(() => Native.TgeoValueAtTimestamptz(temp, t, strict, result));

        public static bool TgeoValueN(IntPtr temp, int n, IntPtr result)
            => SafeExecution<bool>(() => Native.TgeoValueN(temp, n, result));

        public static IntPtr[] TgeoValues(IntPtr temp)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TgeoValues(temp, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = Marshal.ReadIntPtr(_p, _i * IntPtr.Size); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static (IntPtr[], IntPtr[]) TgeoUnnest(IntPtr temp)
        {
            IntPtr _out_values = Marshal.AllocHGlobal(IntPtr.Size);
            IntPtr _count_count = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _resultPtr = SafeExecution<IntPtr>(() => Native.TgeoUnnest(temp, _out_values, _count_count));
                int _n = Marshal.ReadInt32(_count_count);
                IntPtr[] _resultArr = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _resultArr[_i] = Marshal.ReadIntPtr(_resultPtr, _i * IntPtr.Size); }
                IntPtr __out_values_arr = Marshal.ReadIntPtr(_out_values);
                IntPtr[] __out_values_out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { __out_values_out[_i] = Marshal.ReadIntPtr(__out_values_arr, _i * IntPtr.Size); }
                return (_resultArr, __out_values_out);
            }
            finally
            {
            Marshal.FreeHGlobal(_out_values);
            Marshal.FreeHGlobal(_count_count);
            }
        }

        public static IntPtr TpointAngularDifference(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TpointAngularDifference(temp));

        public static IntPtr TpointAzimuth(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TpointAzimuth(temp));

        public static IntPtr TpointCumulativeLength(IntPtr temp, bool spheroid)
            => SafeExecution<IntPtr>(() => Native.TpointCumulativeLength(temp, spheroid));

        public static bool TpointDirection(IntPtr temp, IntPtr result)
            => SafeExecution<bool>(() => Native.TpointDirection(temp, result));

        public static IntPtr TpointGetX(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TpointGetX(temp));

        public static IntPtr TpointGetY(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TpointGetY(temp));

        public static IntPtr TpointGetZ(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TpointGetZ(temp));

        public static (double[], double[], double[], long[]) TpointCoords(IntPtr temp)
        {
            IntPtr _out_ycoords = Marshal.AllocHGlobal(IntPtr.Size);
            IntPtr _out_zcoords = Marshal.AllocHGlobal(IntPtr.Size);
            IntPtr _out_times = Marshal.AllocHGlobal(IntPtr.Size);
            IntPtr _count_count = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _resultPtr = SafeExecution<IntPtr>(() => Native.TpointCoords(temp, _out_ycoords, _out_zcoords, _out_times, _count_count));
                int _n = Marshal.ReadInt32(_count_count);
                double[] _resultArr = new double[_n];
                Marshal.Copy(_resultPtr, _resultArr, 0, _n);
                IntPtr __out_ycoords_arr = Marshal.ReadIntPtr(_out_ycoords);
                double[] __out_ycoords_out = new double[_n];
                Marshal.Copy(__out_ycoords_arr, __out_ycoords_out, 0, _n);
                IntPtr __out_zcoords_arr = Marshal.ReadIntPtr(_out_zcoords);
                double[] __out_zcoords_out = new double[_n];
                Marshal.Copy(__out_zcoords_arr, __out_zcoords_out, 0, _n);
                IntPtr __out_times_arr = Marshal.ReadIntPtr(_out_times);
                long[] __out_times_out = new long[_n];
                Marshal.Copy(__out_times_arr, __out_times_out, 0, _n);
                return (_resultArr, __out_ycoords_out, __out_zcoords_out, __out_times_out);
            }
            finally
            {
            Marshal.FreeHGlobal(_out_ycoords);
            Marshal.FreeHGlobal(_out_zcoords);
            Marshal.FreeHGlobal(_out_times);
            Marshal.FreeHGlobal(_count_count);
            }
        }

        public static bool TpointIsSimple(IntPtr temp)
            => SafeExecution<bool>(() => Native.TpointIsSimple(temp));

        public static double TpointLength(IntPtr temp, bool spheroid)
            => SafeExecution<double>(() => Native.TpointLength(temp, spheroid));

        public static IntPtr TpointSpeed(IntPtr temp, bool spheroid)
            => SafeExecution<IntPtr>(() => Native.TpointSpeed(temp, spheroid));

        public static IntPtr TpointTrajectory(IntPtr temp, bool unary_union)
            => SafeExecution<IntPtr>(() => Native.TpointTrajectory(temp, unary_union));

        public static IntPtr TpointTwcentroid(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TpointTwcentroid(temp));

        public static IntPtr TgeoAffine(IntPtr temp, double a, double b, double c, double d, double e, double f, double g, double h, double i, double xoff, double yoff, double zoff)
            => SafeExecution<IntPtr>(() => Native.TgeoAffine(temp, a, b, c, d, e, f, g, h, i, xoff, yoff, zoff));

        public static IntPtr TgeoForce2d(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TgeoForce2d(temp));

        public static IntPtr TgeoForce3d(IntPtr temp, double zvalue)
            => SafeExecution<IntPtr>(() => Native.TgeoForce3d(temp, zvalue));

        public static IntPtr TgeoRotate(IntPtr temp, double angle, double x0, double y0)
            => SafeExecution<IntPtr>(() => Native.TgeoRotate(temp, angle, x0, y0));

        public static IntPtr TgeoRotateOrigin(IntPtr temp, double angle, IntPtr origin)
            => SafeExecution<IntPtr>(() => Native.TgeoRotateOrigin(temp, angle, origin));

        public static IntPtr TgeoRotateX(IntPtr temp, double angle)
            => SafeExecution<IntPtr>(() => Native.TgeoRotateX(temp, angle));

        public static IntPtr TgeoRotateY(IntPtr temp, double angle)
            => SafeExecution<IntPtr>(() => Native.TgeoRotateY(temp, angle));

        public static IntPtr TgeoRotateZ(IntPtr temp, double angle)
            => SafeExecution<IntPtr>(() => Native.TgeoRotateZ(temp, angle));

        public static IntPtr TgeoScale(IntPtr temp, double xfactor, double yfactor, double zfactor)
            => SafeExecution<IntPtr>(() => Native.TgeoScale(temp, xfactor, yfactor, zfactor));

        public static IntPtr TgeoScaleGeo(IntPtr temp, IntPtr scale)
            => SafeExecution<IntPtr>(() => Native.TgeoScaleGeo(temp, scale));

        public static IntPtr TgeoScaleGeoOrigin(IntPtr temp, IntPtr scale, IntPtr sorigin)
            => SafeExecution<IntPtr>(() => Native.TgeoScaleGeoOrigin(temp, scale, sorigin));

        public static IntPtr TgeoTranslate(IntPtr temp, double deltax, double deltay, double deltaz)
            => SafeExecution<IntPtr>(() => Native.TgeoTranslate(temp, deltax, deltay, deltaz));

        public static IntPtr TgeoTransscale(IntPtr temp, double deltax, double deltay, double xfactor, double yfactor)
            => SafeExecution<IntPtr>(() => Native.TgeoTransscale(temp, deltax, deltay, xfactor, yfactor));

        public static IntPtr[] TpointMakeSimple(IntPtr temp)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TpointMakeSimple(temp, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = Marshal.ReadIntPtr(_p, _i * IntPtr.Size); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static int TspatialSrid(IntPtr temp)
            => SafeExecution<int>(() => Native.TspatialSrid(temp));

        public static IntPtr TspatialSetSrid(IntPtr temp, int srid)
            => SafeExecution<IntPtr>(() => Native.TspatialSetSrid(temp, srid));

        public static IntPtr TspatialTransform(IntPtr temp, int srid)
            => SafeExecution<IntPtr>(() => Native.TspatialTransform(temp, srid));

        public static IntPtr TspatialTransformPipeline(IntPtr temp, string pipelinestr, int srid, bool is_forward)
            => SafeExecution<IntPtr>(() => Native.TspatialTransformPipeline(temp, pipelinestr, srid, is_forward));

        public static IntPtr TgeoAtGeom(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TgeoAtGeom(temp, gs));

        public static IntPtr TgeoAtStbox(IntPtr temp, IntPtr bbox, bool border_inc)
            => SafeExecution<IntPtr>(() => Native.TgeoAtStbox(temp, bbox, border_inc));

        public static IntPtr TgeoAtValue(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TgeoAtValue(temp, gs));

        public static IntPtr TgeoMinusGeom(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TgeoMinusGeom(temp, gs));

        public static IntPtr TgeoMinusStbox(IntPtr temp, IntPtr bbox, bool border_inc)
            => SafeExecution<IntPtr>(() => Native.TgeoMinusStbox(temp, bbox, border_inc));

        public static IntPtr TgeoMinusValue(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TgeoMinusValue(temp, gs));

        public static IntPtr TpointAtElevation(IntPtr temp, IntPtr s)
            => SafeExecution<IntPtr>(() => Native.TpointAtElevation(temp, s));

        public static IntPtr TpointMinusElevation(IntPtr temp, IntPtr s)
            => SafeExecution<IntPtr>(() => Native.TpointMinusElevation(temp, s));

        public static int AlwaysEqGeoTgeo(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.AlwaysEqGeoTgeo(gs, temp));

        public static int AlwaysEqTgeoGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.AlwaysEqTgeoGeo(temp, gs));

        public static int AlwaysEqTgeoTgeo(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.AlwaysEqTgeoTgeo(temp1, temp2));

        public static int AlwaysNeGeoTgeo(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.AlwaysNeGeoTgeo(gs, temp));

        public static int AlwaysNeTgeoGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.AlwaysNeTgeoGeo(temp, gs));

        public static int AlwaysNeTgeoTgeo(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.AlwaysNeTgeoTgeo(temp1, temp2));

        public static int AlwaysOverlapsStboxTgeo(IntPtr bbox, IntPtr temp)
            => SafeExecution<int>(() => Native.AlwaysOverlapsStboxTgeo(bbox, temp));

        public static int AlwaysOverlapsTgeoStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<int>(() => Native.AlwaysOverlapsTgeoStbox(temp, bbox));

        public static int AlwaysOverlapsTgeoTgeo(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.AlwaysOverlapsTgeoTgeo(temp1, temp2));

        public static int EverEqGeoTgeo(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.EverEqGeoTgeo(gs, temp));

        public static int EverEqTgeoGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.EverEqTgeoGeo(temp, gs));

        public static int EverEqTgeoTgeo(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.EverEqTgeoTgeo(temp1, temp2));

        public static int EverNeGeoTgeo(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.EverNeGeoTgeo(gs, temp));

        public static int EverNeTgeoGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.EverNeTgeoGeo(temp, gs));

        public static int EverNeTgeoTgeo(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.EverNeTgeoTgeo(temp1, temp2));

        public static int EverOverlapsStboxTgeo(IntPtr bbox, IntPtr temp)
            => SafeExecution<int>(() => Native.EverOverlapsStboxTgeo(bbox, temp));

        public static int EverOverlapsTgeoStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<int>(() => Native.EverOverlapsTgeoStbox(temp, bbox));

        public static int EverOverlapsTgeoTgeo(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.EverOverlapsTgeoTgeo(temp1, temp2));

        public static IntPtr TeqGeoTgeo(IntPtr gs, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TeqGeoTgeo(gs, temp));

        public static IntPtr TeqTgeoGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TeqTgeoGeo(temp, gs));

        public static IntPtr TneGeoTgeo(IntPtr gs, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TneGeoTgeo(gs, temp));

        public static IntPtr TneTgeoGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TneTgeoGeo(temp, gs));

        public static IntPtr[] TgeoStboxes(IntPtr temp)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TgeoStboxes(temp, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] TgeoSpaceBoxes(IntPtr temp, double xsize, double ysize, double zsize, IntPtr sorigin, bool bitmatrix, bool border_inc)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TgeoSpaceBoxes(temp, xsize, ysize, zsize, sorigin, bitmatrix, border_inc, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] TgeoTimeBoxes(IntPtr temp, IntPtr duration, long torigin, bool bitmatrix, bool border_inc, IntPtr zone)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TgeoTimeBoxes(temp, duration, torigin, bitmatrix, border_inc, zone, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] TgeoSpaceTimeBoxes(IntPtr temp, double xsize, double ysize, double zsize, IntPtr duration, IntPtr sorigin, long torigin, bool bitmatrix, bool border_inc, IntPtr zone)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TgeoSpaceTimeBoxes(temp, xsize, ysize, zsize, duration, sorigin, torigin, bitmatrix, border_inc, zone, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] TgeoMergeEachNStboxes(IntPtr temp, int elem_count)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TgeoMergeEachNStboxes(temp, elem_count, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] TgeoMergeNStboxes(IntPtr temp, int box_count)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TgeoMergeNStboxes(temp, box_count, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] TgeoMergeQueryStboxes(IntPtr temp, IntPtr query)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TgeoMergeQueryStboxes(temp, query, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] TgeoSplitEachNStboxes(IntPtr temp, int elem_count)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TgeoSplitEachNStboxes(temp, elem_count, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] TgeoSplitNStboxes(IntPtr temp, int box_count)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TgeoSplitNStboxes(temp, box_count, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static bool AdjacentStboxTspatial(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.AdjacentStboxTspatial(bbox, temp));

        public static bool AdjacentTspatialStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.AdjacentTspatialStbox(temp, bbox));

        public static bool AdjacentTspatialTspatial(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.AdjacentTspatialTspatial(temp1, temp2));

        public static bool ContainedStboxTspatial(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.ContainedStboxTspatial(bbox, temp));

        public static bool ContainedTspatialStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.ContainedTspatialStbox(temp, bbox));

        public static bool ContainedTspatialTspatial(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.ContainedTspatialTspatial(temp1, temp2));

        public static bool ContainsStboxTspatial(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.ContainsStboxTspatial(bbox, temp));

        public static bool ContainsTspatialStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.ContainsTspatialStbox(temp, bbox));

        public static bool ContainsTspatialTspatial(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.ContainsTspatialTspatial(temp1, temp2));

        public static bool OverlapsStboxTspatial(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.OverlapsStboxTspatial(bbox, temp));

        public static bool OverlapsTspatialStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.OverlapsTspatialStbox(temp, bbox));

        public static bool OverlapsTspatialTspatial(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.OverlapsTspatialTspatial(temp1, temp2));

        public static bool SameStboxTspatial(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.SameStboxTspatial(bbox, temp));

        public static bool SameTspatialStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.SameTspatialStbox(temp, bbox));

        public static bool SameTspatialTspatial(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.SameTspatialTspatial(temp1, temp2));

        public static bool AboveStboxTspatial(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.AboveStboxTspatial(bbox, temp));

        public static bool AboveTspatialStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.AboveTspatialStbox(temp, bbox));

        public static bool AboveTspatialTspatial(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.AboveTspatialTspatial(temp1, temp2));

        public static bool AfterStboxTspatial(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.AfterStboxTspatial(bbox, temp));

        public static bool AfterTspatialStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.AfterTspatialStbox(temp, bbox));

        public static bool AfterTspatialTspatial(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.AfterTspatialTspatial(temp1, temp2));

        public static bool BackStboxTspatial(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.BackStboxTspatial(bbox, temp));

        public static bool BackTspatialStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.BackTspatialStbox(temp, bbox));

        public static bool BackTspatialTspatial(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.BackTspatialTspatial(temp1, temp2));

        public static bool BeforeStboxTspatial(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.BeforeStboxTspatial(bbox, temp));

        public static bool BeforeTspatialStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.BeforeTspatialStbox(temp, bbox));

        public static bool BeforeTspatialTspatial(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.BeforeTspatialTspatial(temp1, temp2));

        public static bool BelowStboxTspatial(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.BelowStboxTspatial(bbox, temp));

        public static bool BelowTspatialStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.BelowTspatialStbox(temp, bbox));

        public static bool BelowTspatialTspatial(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.BelowTspatialTspatial(temp1, temp2));

        public static bool FrontStboxTspatial(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.FrontStboxTspatial(bbox, temp));

        public static bool FrontTspatialStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.FrontTspatialStbox(temp, bbox));

        public static bool FrontTspatialTspatial(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.FrontTspatialTspatial(temp1, temp2));

        public static bool LeftStboxTspatial(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.LeftStboxTspatial(bbox, temp));

        public static bool LeftTspatialStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.LeftTspatialStbox(temp, bbox));

        public static bool LeftTspatialTspatial(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.LeftTspatialTspatial(temp1, temp2));

        public static bool OveraboveStboxTspatial(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.OveraboveStboxTspatial(bbox, temp));

        public static bool OveraboveTspatialStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.OveraboveTspatialStbox(temp, bbox));

        public static bool OveraboveTspatialTspatial(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.OveraboveTspatialTspatial(temp1, temp2));

        public static bool OverafterStboxTspatial(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.OverafterStboxTspatial(bbox, temp));

        public static bool OverafterTspatialStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.OverafterTspatialStbox(temp, bbox));

        public static bool OverafterTspatialTspatial(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.OverafterTspatialTspatial(temp1, temp2));

        public static bool OverbackStboxTspatial(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.OverbackStboxTspatial(bbox, temp));

        public static bool OverbackTspatialStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.OverbackTspatialStbox(temp, bbox));

        public static bool OverbackTspatialTspatial(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.OverbackTspatialTspatial(temp1, temp2));

        public static bool OverbeforeStboxTspatial(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.OverbeforeStboxTspatial(bbox, temp));

        public static bool OverbeforeTspatialStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.OverbeforeTspatialStbox(temp, bbox));

        public static bool OverbeforeTspatialTspatial(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.OverbeforeTspatialTspatial(temp1, temp2));

        public static bool OverbelowStboxTspatial(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.OverbelowStboxTspatial(bbox, temp));

        public static bool OverbelowTspatialStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.OverbelowTspatialStbox(temp, bbox));

        public static bool OverbelowTspatialTspatial(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.OverbelowTspatialTspatial(temp1, temp2));

        public static bool OverfrontStboxTspatial(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.OverfrontStboxTspatial(bbox, temp));

        public static bool OverfrontTspatialStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.OverfrontTspatialStbox(temp, bbox));

        public static bool OverfrontTspatialTspatial(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.OverfrontTspatialTspatial(temp1, temp2));

        public static bool OverleftStboxTspatial(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.OverleftStboxTspatial(bbox, temp));

        public static bool OverleftTspatialStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.OverleftTspatialStbox(temp, bbox));

        public static bool OverleftTspatialTspatial(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.OverleftTspatialTspatial(temp1, temp2));

        public static bool OverrightStboxTspatial(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.OverrightStboxTspatial(bbox, temp));

        public static bool OverrightTspatialStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.OverrightTspatialStbox(temp, bbox));

        public static bool OverrightTspatialTspatial(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.OverrightTspatialTspatial(temp1, temp2));

        public static bool RightStboxTspatial(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.RightStboxTspatial(bbox, temp));

        public static bool RightTspatialStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.RightTspatialStbox(temp, bbox));

        public static bool RightTspatialTspatial(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.RightTspatialTspatial(temp1, temp2));

        public static int AcontainsGeoTgeo(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.AcontainsGeoTgeo(gs, temp));

        public static int AcontainsTgeoGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.AcontainsTgeoGeo(temp, gs));

        public static int AcontainsTgeoTgeo(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.AcontainsTgeoTgeo(temp1, temp2));

        public static int AcoversGeoTgeo(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.AcoversGeoTgeo(gs, temp));

        public static int AcoversTgeoGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.AcoversTgeoGeo(temp, gs));

        public static int AcoversTgeoTgeo(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.AcoversTgeoTgeo(temp1, temp2));

        public static int AdisjointGeoTgeo(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.AdisjointGeoTgeo(gs, temp));

        public static int AdisjointTgeoGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.AdisjointTgeoGeo(temp, gs));

        public static int AdisjointTgeoTgeo(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.AdisjointTgeoTgeo(temp1, temp2));

        public static int AdwithinGeoTgeo(IntPtr gs, IntPtr temp, double dist, bool spheroid)
            => SafeExecution<int>(() => Native.AdwithinGeoTgeo(gs, temp, dist, spheroid));

        public static int AdwithinTgeoGeo(IntPtr temp, IntPtr gs, double dist, bool spheroid)
            => SafeExecution<int>(() => Native.AdwithinTgeoGeo(temp, gs, dist, spheroid));

        public static int AdwithinTgeoTgeo(IntPtr temp1, IntPtr temp2, double dist, bool spheroid)
            => SafeExecution<int>(() => Native.AdwithinTgeoTgeo(temp1, temp2, dist, spheroid));

        public static int AintersectsGeoTgeo(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.AintersectsGeoTgeo(gs, temp));

        public static int AintersectsTgeoGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.AintersectsTgeoGeo(temp, gs));

        public static int AintersectsTgeoTgeo(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.AintersectsTgeoTgeo(temp1, temp2));

        public static int AtouchesGeoTgeo(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.AtouchesGeoTgeo(gs, temp));

        public static int AtouchesTgeoGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.AtouchesTgeoGeo(temp, gs));

        public static int AtouchesTgeoTgeo(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.AtouchesTgeoTgeo(temp1, temp2));

        public static int AtouchesTpointGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.AtouchesTpointGeo(temp, gs));

        public static int AtouchesGeoTpoint(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.AtouchesGeoTpoint(gs, temp));

        public static int EcontainsGeoTgeo(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.EcontainsGeoTgeo(gs, temp));

        public static int EcontainsTgeoGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.EcontainsTgeoGeo(temp, gs));

        public static int EcontainsTgeoTgeo(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.EcontainsTgeoTgeo(temp1, temp2));

        public static int EcoversGeoTgeo(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.EcoversGeoTgeo(gs, temp));

        public static int EcoversTgeoGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.EcoversTgeoGeo(temp, gs));

        public static int EcoversTgeoTgeo(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.EcoversTgeoTgeo(temp1, temp2));

        public static int EdisjointGeoTgeo(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.EdisjointGeoTgeo(gs, temp));

        public static int EdisjointTgeoGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.EdisjointTgeoGeo(temp, gs));

        public static int EdisjointTgeoTgeo(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.EdisjointTgeoTgeo(temp1, temp2));

        public static int EdwithinGeoTgeo(IntPtr gs, IntPtr temp, double dist, bool spheroid)
            => SafeExecution<int>(() => Native.EdwithinGeoTgeo(gs, temp, dist, spheroid));

        public static int EdwithinTgeoGeo(IntPtr temp, IntPtr gs, double dist, bool spheroid)
            => SafeExecution<int>(() => Native.EdwithinTgeoGeo(temp, gs, dist, spheroid));

        public static int EdwithinTgeoTgeo(IntPtr temp1, IntPtr temp2, double dist, bool spheroid)
            => SafeExecution<int>(() => Native.EdwithinTgeoTgeo(temp1, temp2, dist, spheroid));

        public static int EintersectsGeoTgeo(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.EintersectsGeoTgeo(gs, temp));

        public static int EintersectsTgeoGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.EintersectsTgeoGeo(temp, gs));

        public static int EintersectsTgeoTgeo(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.EintersectsTgeoTgeo(temp1, temp2));

        public static int EtouchesGeoTgeo(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.EtouchesGeoTgeo(gs, temp));

        public static int EtouchesTgeoGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.EtouchesTgeoGeo(temp, gs));

        public static int EtouchesTgeoTgeo(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.EtouchesTgeoTgeo(temp1, temp2));

        public static int EtouchesTpointGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.EtouchesTpointGeo(temp, gs));

        public static int EtouchesGeoTpoint(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.EtouchesGeoTpoint(gs, temp));

        public static IntPtr TcontainsGeoTgeo(IntPtr gs, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TcontainsGeoTgeo(gs, temp));

        public static IntPtr TcontainsTgeoGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TcontainsTgeoGeo(temp, gs));

        public static IntPtr TcontainsTgeoTgeo(IntPtr temp1, IntPtr temp2)
            => SafeExecution<IntPtr>(() => Native.TcontainsTgeoTgeo(temp1, temp2));

        public static IntPtr TcoversGeoTgeo(IntPtr gs, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TcoversGeoTgeo(gs, temp));

        public static IntPtr TcoversTgeoGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TcoversTgeoGeo(temp, gs));

        public static IntPtr TcoversTgeoTgeo(IntPtr temp1, IntPtr temp2)
            => SafeExecution<IntPtr>(() => Native.TcoversTgeoTgeo(temp1, temp2));

        public static IntPtr TdisjointGeoTgeo(IntPtr gs, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TdisjointGeoTgeo(gs, temp));

        public static IntPtr TdisjointTgeoGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TdisjointTgeoGeo(temp, gs));

        public static IntPtr TdisjointTgeoTgeo(IntPtr temp1, IntPtr temp2)
            => SafeExecution<IntPtr>(() => Native.TdisjointTgeoTgeo(temp1, temp2));

        public static IntPtr TdwithinGeoTgeo(IntPtr gs, IntPtr temp, double dist, bool spheroid)
            => SafeExecution<IntPtr>(() => Native.TdwithinGeoTgeo(gs, temp, dist, spheroid));

        public static IntPtr TdwithinTgeoGeo(IntPtr temp, IntPtr gs, double dist, bool spheroid)
            => SafeExecution<IntPtr>(() => Native.TdwithinTgeoGeo(temp, gs, dist, spheroid));

        public static IntPtr TdwithinTgeoTgeo(IntPtr temp1, IntPtr temp2, double dist, bool spheroid)
            => SafeExecution<IntPtr>(() => Native.TdwithinTgeoTgeo(temp1, temp2, dist, spheroid));

        public static IntPtr TintersectsGeoTgeo(IntPtr gs, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TintersectsGeoTgeo(gs, temp));

        public static IntPtr TintersectsTgeoGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TintersectsTgeoGeo(temp, gs));

        public static IntPtr TintersectsTgeoTgeo(IntPtr temp1, IntPtr temp2)
            => SafeExecution<IntPtr>(() => Native.TintersectsTgeoTgeo(temp1, temp2));

        public static IntPtr TtouchesGeoTgeo(IntPtr gs, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TtouchesGeoTgeo(gs, temp));

        public static IntPtr TtouchesTgeoGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TtouchesTgeoGeo(temp, gs));

        public static IntPtr TtouchesTgeoTgeo(IntPtr temp1, IntPtr temp2)
            => SafeExecution<IntPtr>(() => Native.TtouchesTgeoTgeo(temp1, temp2));

        public static int[] EdwithinTgeoarrTgeoarr(IntPtr arr1, int count1, IntPtr arr2, int count2, double dist, bool spheroid)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.EdwithinTgeoarrTgeoarr(arr1, count1, arr2, count2, dist, spheroid, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                int[] _out = new int[_n];
                Marshal.Copy(_p, _out, 0, _n);
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static int[] AdwithinTgeoarrTgeoarr(IntPtr arr1, int count1, IntPtr arr2, int count2, double dist, bool spheroid)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.AdwithinTgeoarrTgeoarr(arr1, count1, arr2, count2, dist, spheroid, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                int[] _out = new int[_n];
                Marshal.Copy(_p, _out, 0, _n);
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static int[] EintersectsTgeoarrTgeoarr(IntPtr arr1, int count1, IntPtr arr2, int count2)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.EintersectsTgeoarrTgeoarr(arr1, count1, arr2, count2, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                int[] _out = new int[_n];
                Marshal.Copy(_p, _out, 0, _n);
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static int[] AintersectsTgeoarrTgeoarr(IntPtr arr1, int count1, IntPtr arr2, int count2)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.AintersectsTgeoarrTgeoarr(arr1, count1, arr2, count2, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                int[] _out = new int[_n];
                Marshal.Copy(_p, _out, 0, _n);
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static int[] EtouchesTgeoarrTgeoarr(IntPtr arr1, int count1, IntPtr arr2, int count2)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.EtouchesTgeoarrTgeoarr(arr1, count1, arr2, count2, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                int[] _out = new int[_n];
                Marshal.Copy(_p, _out, 0, _n);
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static int[] AtouchesTgeoarrTgeoarr(IntPtr arr1, int count1, IntPtr arr2, int count2)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.AtouchesTgeoarrTgeoarr(arr1, count1, arr2, count2, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                int[] _out = new int[_n];
                Marshal.Copy(_p, _out, 0, _n);
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static int[] EcontainsTgeoarrTgeoarr(IntPtr arr1, int count1, IntPtr arr2, int count2)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.EcontainsTgeoarrTgeoarr(arr1, count1, arr2, count2, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                int[] _out = new int[_n];
                Marshal.Copy(_p, _out, 0, _n);
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static int[] AcontainsTgeoarrTgeoarr(IntPtr arr1, int count1, IntPtr arr2, int count2)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.AcontainsTgeoarrTgeoarr(arr1, count1, arr2, count2, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                int[] _out = new int[_n];
                Marshal.Copy(_p, _out, 0, _n);
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static int[] EcoversTgeoarrTgeoarr(IntPtr arr1, int count1, IntPtr arr2, int count2)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.EcoversTgeoarrTgeoarr(arr1, count1, arr2, count2, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                int[] _out = new int[_n];
                Marshal.Copy(_p, _out, 0, _n);
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static int[] AcoversTgeoarrTgeoarr(IntPtr arr1, int count1, IntPtr arr2, int count2)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.AcoversTgeoarrTgeoarr(arr1, count1, arr2, count2, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                int[] _out = new int[_n];
                Marshal.Copy(_p, _out, 0, _n);
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static int[] EdisjointTgeoarrTgeoarr(IntPtr arr1, int count1, IntPtr arr2, int count2)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.EdisjointTgeoarrTgeoarr(arr1, count1, arr2, count2, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                int[] _out = new int[_n];
                Marshal.Copy(_p, _out, 0, _n);
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static int[] AdisjointTgeoarrTgeoarr(IntPtr arr1, int count1, IntPtr arr2, int count2)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.AdisjointTgeoarrTgeoarr(arr1, count1, arr2, count2, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                int[] _out = new int[_n];
                Marshal.Copy(_p, _out, 0, _n);
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static (int[], IntPtr[]) TdwithinTgeoarrTgeoarr(IntPtr arr1, int count1, IntPtr arr2, int count2, double dist, bool spheroid)
        {
            IntPtr _count_count = Marshal.AllocHGlobal(sizeof(int));
            IntPtr _out_periods = Marshal.AllocHGlobal(IntPtr.Size);
            try
            {
                IntPtr _resultPtr = SafeExecution<IntPtr>(() => Native.TdwithinTgeoarrTgeoarr(arr1, count1, arr2, count2, dist, spheroid, _count_count, _out_periods));
                int _n = Marshal.ReadInt32(_count_count);
                int[] _resultArr = new int[_n];
                Marshal.Copy(_resultPtr, _resultArr, 0, _n);
                IntPtr __out_periods_arr = Marshal.ReadIntPtr(_out_periods);
                IntPtr[] __out_periods_out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { __out_periods_out[_i] = Marshal.ReadIntPtr(__out_periods_arr, _i * IntPtr.Size); }
                return (_resultArr, __out_periods_out);
            }
            finally
            {
            Marshal.FreeHGlobal(_count_count);
            Marshal.FreeHGlobal(_out_periods);
            }
        }

        public static (int[], IntPtr[]) TintersectsTgeoarrTgeoarr(IntPtr arr1, int count1, IntPtr arr2, int count2)
        {
            IntPtr _count_count = Marshal.AllocHGlobal(sizeof(int));
            IntPtr _out_periods = Marshal.AllocHGlobal(IntPtr.Size);
            try
            {
                IntPtr _resultPtr = SafeExecution<IntPtr>(() => Native.TintersectsTgeoarrTgeoarr(arr1, count1, arr2, count2, _count_count, _out_periods));
                int _n = Marshal.ReadInt32(_count_count);
                int[] _resultArr = new int[_n];
                Marshal.Copy(_resultPtr, _resultArr, 0, _n);
                IntPtr __out_periods_arr = Marshal.ReadIntPtr(_out_periods);
                IntPtr[] __out_periods_out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { __out_periods_out[_i] = Marshal.ReadIntPtr(__out_periods_arr, _i * IntPtr.Size); }
                return (_resultArr, __out_periods_out);
            }
            finally
            {
            Marshal.FreeHGlobal(_count_count);
            Marshal.FreeHGlobal(_out_periods);
            }
        }

        public static (int[], IntPtr[]) TtouchesTgeoarrTgeoarr(IntPtr arr1, int count1, IntPtr arr2, int count2)
        {
            IntPtr _count_count = Marshal.AllocHGlobal(sizeof(int));
            IntPtr _out_periods = Marshal.AllocHGlobal(IntPtr.Size);
            try
            {
                IntPtr _resultPtr = SafeExecution<IntPtr>(() => Native.TtouchesTgeoarrTgeoarr(arr1, count1, arr2, count2, _count_count, _out_periods));
                int _n = Marshal.ReadInt32(_count_count);
                int[] _resultArr = new int[_n];
                Marshal.Copy(_resultPtr, _resultArr, 0, _n);
                IntPtr __out_periods_arr = Marshal.ReadIntPtr(_out_periods);
                IntPtr[] __out_periods_out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { __out_periods_out[_i] = Marshal.ReadIntPtr(__out_periods_arr, _i * IntPtr.Size); }
                return (_resultArr, __out_periods_out);
            }
            finally
            {
            Marshal.FreeHGlobal(_count_count);
            Marshal.FreeHGlobal(_out_periods);
            }
        }

        public static (int[], IntPtr[]) TcontainsTgeoarrTgeoarr(IntPtr arr1, int count1, IntPtr arr2, int count2)
        {
            IntPtr _count_count = Marshal.AllocHGlobal(sizeof(int));
            IntPtr _out_periods = Marshal.AllocHGlobal(IntPtr.Size);
            try
            {
                IntPtr _resultPtr = SafeExecution<IntPtr>(() => Native.TcontainsTgeoarrTgeoarr(arr1, count1, arr2, count2, _count_count, _out_periods));
                int _n = Marshal.ReadInt32(_count_count);
                int[] _resultArr = new int[_n];
                Marshal.Copy(_resultPtr, _resultArr, 0, _n);
                IntPtr __out_periods_arr = Marshal.ReadIntPtr(_out_periods);
                IntPtr[] __out_periods_out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { __out_periods_out[_i] = Marshal.ReadIntPtr(__out_periods_arr, _i * IntPtr.Size); }
                return (_resultArr, __out_periods_out);
            }
            finally
            {
            Marshal.FreeHGlobal(_count_count);
            Marshal.FreeHGlobal(_out_periods);
            }
        }

        public static (int[], IntPtr[]) TcoversTgeoarrTgeoarr(IntPtr arr1, int count1, IntPtr arr2, int count2)
        {
            IntPtr _count_count = Marshal.AllocHGlobal(sizeof(int));
            IntPtr _out_periods = Marshal.AllocHGlobal(IntPtr.Size);
            try
            {
                IntPtr _resultPtr = SafeExecution<IntPtr>(() => Native.TcoversTgeoarrTgeoarr(arr1, count1, arr2, count2, _count_count, _out_periods));
                int _n = Marshal.ReadInt32(_count_count);
                int[] _resultArr = new int[_n];
                Marshal.Copy(_resultPtr, _resultArr, 0, _n);
                IntPtr __out_periods_arr = Marshal.ReadIntPtr(_out_periods);
                IntPtr[] __out_periods_out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { __out_periods_out[_i] = Marshal.ReadIntPtr(__out_periods_arr, _i * IntPtr.Size); }
                return (_resultArr, __out_periods_out);
            }
            finally
            {
            Marshal.FreeHGlobal(_count_count);
            Marshal.FreeHGlobal(_out_periods);
            }
        }

        public static (int[], IntPtr[]) TdisjointTgeoarrTgeoarr(IntPtr arr1, int count1, IntPtr arr2, int count2)
        {
            IntPtr _count_count = Marshal.AllocHGlobal(sizeof(int));
            IntPtr _out_periods = Marshal.AllocHGlobal(IntPtr.Size);
            try
            {
                IntPtr _resultPtr = SafeExecution<IntPtr>(() => Native.TdisjointTgeoarrTgeoarr(arr1, count1, arr2, count2, _count_count, _out_periods));
                int _n = Marshal.ReadInt32(_count_count);
                int[] _resultArr = new int[_n];
                Marshal.Copy(_resultPtr, _resultArr, 0, _n);
                IntPtr __out_periods_arr = Marshal.ReadIntPtr(_out_periods);
                IntPtr[] __out_periods_out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { __out_periods_out[_i] = Marshal.ReadIntPtr(__out_periods_arr, _i * IntPtr.Size); }
                return (_resultArr, __out_periods_out);
            }
            finally
            {
            Marshal.FreeHGlobal(_count_count);
            Marshal.FreeHGlobal(_out_periods);
            }
        }

        public static IntPtr TdistanceTgeoGeo(IntPtr temp, IntPtr gs, bool spheroid)
            => SafeExecution<IntPtr>(() => Native.TdistanceTgeoGeo(temp, gs, spheroid));

        public static IntPtr TdistanceTgeoTgeo(IntPtr temp1, IntPtr temp2, bool spheroid)
            => SafeExecution<IntPtr>(() => Native.TdistanceTgeoTgeo(temp1, temp2, spheroid));

        public static IntPtr DistanceTstzspanStbox(IntPtr s, IntPtr bbox)
            => SafeExecution<IntPtr>(() => Native.DistanceTstzspanStbox(s, bbox));

        public static IntPtr DistanceTstzspansetStbox(IntPtr ss, IntPtr bbox)
            => SafeExecution<IntPtr>(() => Native.DistanceTstzspansetStbox(ss, bbox));

        public static double NadStboxGeo(IntPtr bbox, IntPtr gs, bool spheroid)
            => SafeExecution<double>(() => Native.NadStboxGeo(bbox, gs, spheroid));

        public static double NadStboxStbox(IntPtr box1, IntPtr box2, bool spheroid)
            => SafeExecution<double>(() => Native.NadStboxStbox(box1, box2, spheroid));

        public static double StboxSpatialDistance(IntPtr box1, IntPtr box2)
            => SafeExecution<double>(() => Native.StboxSpatialDistance(box1, box2));

        public static double NadTgeoGeo(IntPtr temp, IntPtr gs, bool spheroid)
            => SafeExecution<double>(() => Native.NadTgeoGeo(temp, gs, spheroid));

        public static double NadTgeoStbox(IntPtr temp, IntPtr bbox, bool spheroid)
            => SafeExecution<double>(() => Native.NadTgeoStbox(temp, bbox, spheroid));

        public static double NadTgeoTgeo(IntPtr temp1, IntPtr temp2, bool spheroid)
            => SafeExecution<double>(() => Native.NadTgeoTgeo(temp1, temp2, spheroid));

        public static IntPtr NaiTgeoGeo(IntPtr temp, IntPtr gs, bool spheroid)
            => SafeExecution<IntPtr>(() => Native.NaiTgeoGeo(temp, gs, spheroid));

        public static IntPtr NaiTgeoTgeo(IntPtr temp1, IntPtr temp2, bool spheroid)
            => SafeExecution<IntPtr>(() => Native.NaiTgeoTgeo(temp1, temp2, spheroid));

        public static IntPtr ShortestlineTgeoGeo(IntPtr temp, IntPtr gs, bool spheroid)
            => SafeExecution<IntPtr>(() => Native.ShortestlineTgeoGeo(temp, gs, spheroid));

        public static IntPtr ShortestlineTgeoTgeo(IntPtr temp1, IntPtr temp2, bool spheroid)
            => SafeExecution<IntPtr>(() => Native.ShortestlineTgeoTgeo(temp1, temp2, spheroid));

        public static double MindistanceTgeoarrTgeoarr(IntPtr arr1, int count1, IntPtr arr2, int count2, bool spheroid)
            => SafeExecution<double>(() => Native.MindistanceTgeoarrTgeoarr(arr1, count1, arr2, count2, spheroid));

        public static IntPtr TpointTcentroidCombinefn(IntPtr state1, IntPtr state2)
            => SafeExecution<IntPtr>(() => Native.TpointTcentroidCombinefn(state1, state2));

        public static IntPtr TpointTcentroidFinalfn(IntPtr state)
            => SafeExecution<IntPtr>(() => Native.TpointTcentroidFinalfn(state));

        public static IntPtr TpointTcentroidTransfn(IntPtr state, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TpointTcentroidTransfn(state, temp));

        public static IntPtr StboxExtentTransfn(IntPtr state, IntPtr bbox)
            => SafeExecution<IntPtr>(() => Native.StboxExtentTransfn(state, bbox));

        public static IntPtr TspatialExtentTransfn(IntPtr state, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TspatialExtentTransfn(state, temp));

        public static IntPtr GeoStatsDeserialize(IntPtr bytes, ulong size)
            => SafeExecution<IntPtr>(() => Native.GeoStatsDeserialize(bytes, size));

        public static IntPtr GeoStatsFinalfn(IntPtr state)
            => SafeExecution<IntPtr>(() => Native.GeoStatsFinalfn(state));

        public static void GeoStatsFree(IntPtr stats)
            => SafeExecution(() => Native.GeoStatsFree(stats));

        public static (IntPtr[], double[]) GeoStatsHistogram(IntPtr stats)
        {
            IntPtr _out_values = Marshal.AllocHGlobal(IntPtr.Size);
            IntPtr _count_count = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _resultPtr = SafeExecution<IntPtr>(() => Native.GeoStatsHistogram(stats, _out_values, _count_count));
                int _n = Marshal.ReadInt32(_count_count);
                IntPtr[] _resultArr = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _resultArr[_i] = IntPtr.Add(_resultPtr, _i * 80); }
                IntPtr __out_values_arr = Marshal.ReadIntPtr(_out_values);
                double[] __out_values_out = new double[_n];
                Marshal.Copy(__out_values_arr, __out_values_out, 0, _n);
                return (_resultArr, __out_values_out);
            }
            finally
            {
            Marshal.FreeHGlobal(_out_values);
            Marshal.FreeHGlobal(_count_count);
            }
        }

        public static double GeoStatsJoinsel(IntPtr stats1, int oper, IntPtr stats2)
            => SafeExecution<double>(() => Native.GeoStatsJoinsel(stats1, oper, stats2));

        public static IntPtr GeoStatsMake(IntPtr geoarr, int count, int nbins)
            => SafeExecution<IntPtr>(() => Native.GeoStatsMake(geoarr, count, nbins));

        public static double GeoStatsSel(IntPtr stats, int oper, IntPtr bbox)
            => SafeExecution<double>(() => Native.GeoStatsSel(stats, oper, bbox));

        public static IntPtr GeoStatsSerialize(IntPtr stats, IntPtr size_out)
            => SafeExecution<IntPtr>(() => Native.GeoStatsSerialize(stats, size_out));

        public static IntPtr GeoStatsTransfn(IntPtr state, IntPtr gs, int nbins)
            => SafeExecution<IntPtr>(() => Native.GeoStatsTransfn(state, gs, nbins));

        public static IntPtr TspatialStatsDeserialize(IntPtr bytes, ulong size)
            => SafeExecution<IntPtr>(() => Native.TspatialStatsDeserialize(bytes, size));

        public static IntPtr TspatialStatsFinalfn(IntPtr state)
            => SafeExecution<IntPtr>(() => Native.TspatialStatsFinalfn(state));

        public static void TspatialStatsFree(IntPtr stats)
            => SafeExecution(() => Native.TspatialStatsFree(stats));

        public static (IntPtr[], double[]) TspatialStatsHistogram(IntPtr stats)
        {
            IntPtr _out_values = Marshal.AllocHGlobal(IntPtr.Size);
            IntPtr _count_count = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _resultPtr = SafeExecution<IntPtr>(() => Native.TspatialStatsHistogram(stats, _out_values, _count_count));
                int _n = Marshal.ReadInt32(_count_count);
                IntPtr[] _resultArr = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _resultArr[_i] = IntPtr.Add(_resultPtr, _i * 80); }
                IntPtr __out_values_arr = Marshal.ReadIntPtr(_out_values);
                double[] __out_values_out = new double[_n];
                Marshal.Copy(__out_values_arr, __out_values_out, 0, _n);
                return (_resultArr, __out_values_out);
            }
            finally
            {
            Marshal.FreeHGlobal(_out_values);
            Marshal.FreeHGlobal(_count_count);
            }
        }

        public static double TspatialStatsJoinsel(IntPtr space1, IntPtr time1, int oper, IntPtr space2, IntPtr time2)
            => SafeExecution<double>(() => Native.TspatialStatsJoinsel(space1, time1, oper, space2, time2));

        public static IntPtr TspatialStatsMake(IntPtr temparr, int count, int nbins)
            => SafeExecution<IntPtr>(() => Native.TspatialStatsMake(temparr, count, nbins));

        public static double TspatialStatsSel(IntPtr space, IntPtr time, int oper, IntPtr bbox)
            => SafeExecution<double>(() => Native.TspatialStatsSel(space, time, oper, bbox));

        public static IntPtr TspatialStatsSerialize(IntPtr stats, IntPtr size_out)
            => SafeExecution<IntPtr>(() => Native.TspatialStatsSerialize(stats, size_out));

        public static IntPtr TspatialStatsTransfn(IntPtr state, IntPtr temp, int nbins)
            => SafeExecution<IntPtr>(() => Native.TspatialStatsTransfn(state, temp, nbins));

        public static IntPtr StboxGetSpaceTile(IntPtr point, double xsize, double ysize, double zsize, IntPtr sorigin)
            => SafeExecution<IntPtr>(() => Native.StboxGetSpaceTile(point, xsize, ysize, zsize, sorigin));

        public static IntPtr StboxGetSpaceTimeTile(IntPtr point, long t, double xsize, double ysize, double zsize, IntPtr duration, IntPtr sorigin, long torigin, IntPtr zone)
            => SafeExecution<IntPtr>(() => Native.StboxGetSpaceTimeTile(point, t, xsize, ysize, zsize, duration, sorigin, torigin, zone));

        public static IntPtr StboxGetTimeTile(long t, IntPtr duration, long torigin, IntPtr zone)
            => SafeExecution<IntPtr>(() => Native.StboxGetTimeTile(t, duration, torigin, zone));

        public static IntPtr[] StboxSpaceTiles(IntPtr bounds, double xsize, double ysize, double zsize, IntPtr sorigin, bool border_inc)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.StboxSpaceTiles(bounds, xsize, ysize, zsize, sorigin, border_inc, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] StboxSpaceTimeTiles(IntPtr bounds, double xsize, double ysize, double zsize, IntPtr duration, IntPtr sorigin, long torigin, bool border_inc, IntPtr zone)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.StboxSpaceTimeTiles(bounds, xsize, ysize, zsize, duration, sorigin, torigin, border_inc, zone, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] StboxTimeTiles(IntPtr bounds, IntPtr duration, long torigin, bool border_inc, IntPtr zone)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.StboxTimeTiles(bounds, duration, torigin, border_inc, zone, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static (IntPtr[], IntPtr[]) TgeoSpaceSplit(IntPtr temp, double xsize, double ysize, double zsize, IntPtr sorigin, bool bitmatrix, bool border_inc)
        {
            IntPtr _out_space_bins = Marshal.AllocHGlobal(IntPtr.Size);
            IntPtr _count_count = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _resultPtr = SafeExecution<IntPtr>(() => Native.TgeoSpaceSplit(temp, xsize, ysize, zsize, sorigin, bitmatrix, border_inc, _out_space_bins, _count_count));
                int _n = Marshal.ReadInt32(_count_count);
                IntPtr[] _resultArr = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _resultArr[_i] = Marshal.ReadIntPtr(_resultPtr, _i * IntPtr.Size); }
                IntPtr __out_space_bins_arr = Marshal.ReadIntPtr(_out_space_bins);
                IntPtr[] __out_space_bins_out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { __out_space_bins_out[_i] = Marshal.ReadIntPtr(__out_space_bins_arr, _i * IntPtr.Size); }
                return (_resultArr, __out_space_bins_out);
            }
            finally
            {
            Marshal.FreeHGlobal(_out_space_bins);
            Marshal.FreeHGlobal(_count_count);
            }
        }

        public static (IntPtr[], IntPtr[], long[]) TgeoSpaceTimeSplit(IntPtr temp, double xsize, double ysize, double zsize, IntPtr duration, IntPtr sorigin, long torigin, bool bitmatrix, bool border_inc, IntPtr zone)
        {
            IntPtr _out_space_bins = Marshal.AllocHGlobal(IntPtr.Size);
            IntPtr _out_time_bins = Marshal.AllocHGlobal(IntPtr.Size);
            IntPtr _count_count = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _resultPtr = SafeExecution<IntPtr>(() => Native.TgeoSpaceTimeSplit(temp, xsize, ysize, zsize, duration, sorigin, torigin, bitmatrix, border_inc, zone, _out_space_bins, _out_time_bins, _count_count));
                int _n = Marshal.ReadInt32(_count_count);
                IntPtr[] _resultArr = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _resultArr[_i] = Marshal.ReadIntPtr(_resultPtr, _i * IntPtr.Size); }
                IntPtr __out_space_bins_arr = Marshal.ReadIntPtr(_out_space_bins);
                IntPtr[] __out_space_bins_out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { __out_space_bins_out[_i] = Marshal.ReadIntPtr(__out_space_bins_arr, _i * IntPtr.Size); }
                IntPtr __out_time_bins_arr = Marshal.ReadIntPtr(_out_time_bins);
                long[] __out_time_bins_out = new long[_n];
                Marshal.Copy(__out_time_bins_arr, __out_time_bins_out, 0, _n);
                return (_resultArr, __out_space_bins_out, __out_time_bins_out);
            }
            finally
            {
            Marshal.FreeHGlobal(_out_space_bins);
            Marshal.FreeHGlobal(_out_time_bins);
            Marshal.FreeHGlobal(_count_count);
            }
        }

        public static int[] GeoClusterKmeans(IntPtr geoms, uint ngeoms, uint k)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.GeoClusterKmeans(geoms, ngeoms, k, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                int[] _out = new int[_n];
                Marshal.Copy(_p, _out, 0, _n);
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static uint[] GeoClusterDbscan(IntPtr geoms, uint ngeoms, double tolerance, int minpoints)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.GeoClusterDbscan(geoms, ngeoms, tolerance, minpoints, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                uint[] _out = new uint[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = (uint) Marshal.ReadInt32(_p, _i * 4); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] GeoClusterIntersecting(IntPtr geoms, uint ngeoms)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.GeoClusterIntersecting(geoms, ngeoms, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = Marshal.ReadIntPtr(_p, _i * IntPtr.Size); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] GeoClusterWithin(IntPtr geoms, uint ngeoms, double tolerance)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.GeoClusterWithin(geoms, ngeoms, tolerance, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = Marshal.ReadIntPtr(_p, _i * IntPtr.Size); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

    }
}
