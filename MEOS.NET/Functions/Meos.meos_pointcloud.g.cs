#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Structures;

namespace MEOS.NET.Functions
{
    /// <summary>The MEOS functions <c>meos_pointcloud.h</c> declares.</summary>
    public static partial class Meos
    {
        public static IntPtr PcpointHexIn(string str)
            => SafeExecution<IntPtr>(() => Native.PcpointHexIn(str));

        public static string PcpointHexOut(IntPtr pt, int maxdd)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.PcpointHexOut(pt, maxdd, out _size));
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

        public static string PcpointAsHexwkb(IntPtr pt, byte variant)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.PcpointAsHexwkb(pt, variant, out _size));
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

        public static IntPtr PcpointAsWkb(IntPtr pt, byte variant, IntPtr size_out)
            => SafeExecution<IntPtr>(() => Native.PcpointAsWkb(pt, variant, size_out));

        public static IntPtr PcpointFromHexwkb(string hexwkb)
            => SafeExecution<IntPtr>(() => Native.PcpointFromHexwkb(hexwkb));

        public static IntPtr PcpointFromWkb(IntPtr wkb, ulong size)
            => SafeExecution<IntPtr>(() => Native.PcpointFromWkb(wkb, size));

        public static IntPtr PcpointMake(uint pcid, IntPtr values, int count)
            => SafeExecution<IntPtr>(() => Native.PcpointMake(pcid, values, count));

        public static IntPtr PcpointCopy(IntPtr pt)
            => SafeExecution<IntPtr>(() => Native.PcpointCopy(pt));

        public static uint PcpointGetPcid(IntPtr pt)
            => SafeExecution<uint>(() => Native.PcpointGetPcid(pt));

        public static int PcpointSrid(IntPtr pt)
            => SafeExecution<int>(() => Native.PcpointSrid(pt));

        public static uint PcpointHash(IntPtr pt)
            => SafeExecution<uint>(() => Native.PcpointHash(pt));

        public static ulong PcpointHashExtended(IntPtr pt, ulong seed)
            => SafeExecution<ulong>(() => Native.PcpointHashExtended(pt, seed));

        public static int PcpointMemSize(IntPtr pt)
            => SafeExecution<int>(() => Native.PcpointMemSize(pt));

        public static bool PcpointGetX(IntPtr pt, IntPtr output)
            => SafeExecution<bool>(() => Native.PcpointGetX(pt, output));

        public static bool PcpointGetY(IntPtr pt, IntPtr output)
            => SafeExecution<bool>(() => Native.PcpointGetY(pt, output));

        public static bool PcpointGetZ(IntPtr pt, IntPtr output)
            => SafeExecution<bool>(() => Native.PcpointGetZ(pt, output));

        public static bool PcpointGetDim(IntPtr pt, string name, IntPtr output)
            => SafeExecution<bool>(() => Native.PcpointGetDim(pt, name, output));

        public static IntPtr PcpointToTpcbox(IntPtr pt)
            => SafeExecution<IntPtr>(() => Native.PcpointToTpcbox(pt));

        public static IntPtr PcpointTransform(IntPtr pt, uint pcid)
            => SafeExecution<IntPtr>(() => Native.PcpointTransform(pt, pcid));

        public static IntPtr MeosPcSchema(uint pcid)
            => SafeExecution<IntPtr>(() => Native.MeosPcSchema(pcid));

        public static void MeosPcSchemaRegister(uint pcid, IntPtr schema)
            => SafeExecution(() => Native.MeosPcSchemaRegister(pcid, schema));

        public static IntPtr MeosPcSchemaFromDims(uint pcid, int srid, string compression, IntPtr dims, int ndims)
            => SafeExecution<IntPtr>(() => Native.MeosPcSchemaFromDims(pcid, srid, compression, dims, ndims));

        public static bool MeosPcSchemaRegisterDims(uint pcid, int srid, string compression, IntPtr dims, int ndims)
            => SafeExecution<bool>(() => Native.MeosPcSchemaRegisterDims(pcid, srid, compression, dims, ndims));

        public static void MeosPcSchemaRegisterXml(uint pcid, IntPtr schema, string xml_text)
            => SafeExecution(() => Native.MeosPcSchemaRegisterXml(pcid, schema, xml_text));

        public static string? MeosPcSchemaXml(uint pcid)
            => Marshal.PtrToStringUTF8(SafeExecution<IntPtr>(() => Native.MeosPcSchemaXml(pcid)));

        public static void MeosPcSchemaClear()
            => SafeExecution(() => Native.MeosPcSchemaClear());

        public static int MeosPcSchemaSrid(uint pcid)
            => SafeExecution<int>(() => Native.MeosPcSchemaSrid(pcid));

        public static string? MeosPcSchemaCompression(uint pcid)
            => Marshal.PtrToStringUTF8(SafeExecution<IntPtr>(() => Native.MeosPcSchemaCompression(pcid)));

        public static int MeosPcSchemaNdims(uint pcid)
            => SafeExecution<int>(() => Native.MeosPcSchemaNdims(pcid));

        public static void MeosSetPointcloudSchemasXml(string path)
            => SafeExecution(() => Native.MeosSetPointcloudSchemasXml(path));

        public static void MeosInitializePointcloud()
            => SafeExecution(() => Native.MeosInitializePointcloud());

        public static IntPtr RtreeCreateTpcbox()
            => SafeExecution<IntPtr>(() => Native.RtreeCreateTpcbox());

        public static IntPtr SptreeCreateTpcbox(int kind)
            => SafeExecution<IntPtr>(() => Native.SptreeCreateTpcbox(kind));

        public static bool RtreeInsertTpcbox(IntPtr rtree, IntPtr bbox, long id)
            => SafeExecution<bool>(() => Native.RtreeInsertTpcbox(rtree, bbox, id));

        public static bool RtreeLoadTpcbox(IntPtr rtree, IntPtr boxes, IntPtr ids, int count)
            => SafeExecution<bool>(() => Native.RtreeLoadTpcbox(rtree, boxes, ids, count));

        public static int RtreeSearchTpcbox(IntPtr rtree, int op, IntPtr query, IntPtr result)
            => SafeExecution<int>(() => Native.RtreeSearchTpcbox(rtree, op, query, result));

        public static IntPtr RtreeNnCursorOpenTpcbox(IntPtr rtree, IntPtr query)
            => SafeExecution<IntPtr>(() => Native.RtreeNnCursorOpenTpcbox(rtree, query));

        public static bool SptreeInsertTpcbox(IntPtr sptree, IntPtr bbox, long id)
            => SafeExecution<bool>(() => Native.SptreeInsertTpcbox(sptree, bbox, id));

        public static bool SptreeLoadTpcbox(IntPtr sptree, IntPtr boxes, IntPtr ids, int count)
            => SafeExecution<bool>(() => Native.SptreeLoadTpcbox(sptree, boxes, ids, count));

        public static int SptreeSearchTpcbox(IntPtr sptree, int op, IntPtr query, IntPtr result)
            => SafeExecution<int>(() => Native.SptreeSearchTpcbox(sptree, op, query, result));

        public static IntPtr SptreeNnCursorOpenTpcbox(IntPtr sptree, IntPtr query)
            => SafeExecution<IntPtr>(() => Native.SptreeNnCursorOpenTpcbox(sptree, query));

        public static int PcpointCmp(IntPtr pt1, IntPtr pt2)
            => SafeExecution<int>(() => Native.PcpointCmp(pt1, pt2));

        public static bool PcpointEq(IntPtr pt1, IntPtr pt2)
            => SafeExecution<bool>(() => Native.PcpointEq(pt1, pt2));

        public static bool PcpointNe(IntPtr pt1, IntPtr pt2)
            => SafeExecution<bool>(() => Native.PcpointNe(pt1, pt2));

        public static bool PcpointLt(IntPtr pt1, IntPtr pt2)
            => SafeExecution<bool>(() => Native.PcpointLt(pt1, pt2));

        public static bool PcpointLe(IntPtr pt1, IntPtr pt2)
            => SafeExecution<bool>(() => Native.PcpointLe(pt1, pt2));

        public static bool PcpointGt(IntPtr pt1, IntPtr pt2)
            => SafeExecution<bool>(() => Native.PcpointGt(pt1, pt2));

        public static bool PcpointGe(IntPtr pt1, IntPtr pt2)
            => SafeExecution<bool>(() => Native.PcpointGe(pt1, pt2));

        public static IntPtr PcpatchHexIn(string str)
            => SafeExecution<IntPtr>(() => Native.PcpatchHexIn(str));

        public static string PcpatchHexOut(IntPtr pa, int maxdd)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.PcpatchHexOut(pa, maxdd, out _size));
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

        public static string PcpatchAsHexwkb(IntPtr pa, byte variant)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.PcpatchAsHexwkb(pa, variant, out _size));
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

        public static IntPtr PcpatchAsWkb(IntPtr pa, byte variant, IntPtr size_out)
            => SafeExecution<IntPtr>(() => Native.PcpatchAsWkb(pa, variant, size_out));

        public static IntPtr PcpatchFromHexwkb(string hexwkb)
            => SafeExecution<IntPtr>(() => Native.PcpatchFromHexwkb(hexwkb));

        public static IntPtr PcpatchFromWkb(IntPtr wkb, ulong size)
            => SafeExecution<IntPtr>(() => Native.PcpatchFromWkb(wkb, size));

        public static IntPtr PcpatchMake(IntPtr points, int count)
            => SafeExecution<IntPtr>(() => Native.PcpatchMake(points, count));

        public static IntPtr PcpatchMakeCoords(uint pcid, IntPtr values, int count)
            => SafeExecution<IntPtr>(() => Native.PcpatchMakeCoords(pcid, values, count));

        public static IntPtr PcpatchCopy(IntPtr pa)
            => SafeExecution<IntPtr>(() => Native.PcpatchCopy(pa));

        public static uint PcpatchGetPcid(IntPtr pa)
            => SafeExecution<uint>(() => Native.PcpatchGetPcid(pa));

        public static int PcpatchSrid(IntPtr pa)
            => SafeExecution<int>(() => Native.PcpatchSrid(pa));

        public static uint PcpatchNumPoints(IntPtr pa)
            => SafeExecution<uint>(() => Native.PcpatchNumPoints(pa));

        public static IntPtr PcpatchPointN(IntPtr pa, int n)
            => SafeExecution<IntPtr>(() => Native.PcpatchPointN(pa, n));

        public static IntPtr[] PcpatchPoints(IntPtr pa)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.PcpatchPoints(pa, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = Marshal.ReadIntPtr(_p, _i * IntPtr.Size); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static uint PcpatchHash(IntPtr pa)
            => SafeExecution<uint>(() => Native.PcpatchHash(pa));

        public static ulong PcpatchHashExtended(IntPtr pa, ulong seed)
            => SafeExecution<ulong>(() => Native.PcpatchHashExtended(pa, seed));

        public static int PcpatchMemSize(IntPtr pa)
            => SafeExecution<int>(() => Native.PcpatchMemSize(pa));

        public static IntPtr PcpatchToGeom(IntPtr pa)
            => SafeExecution<IntPtr>(() => Native.PcpatchToGeom(pa));

        public static IntPtr PcpatchToGeog(IntPtr pa)
            => SafeExecution<IntPtr>(() => Native.PcpatchToGeog(pa));

        public static IntPtr PcpatchTransform(IntPtr pa, uint pcid)
            => SafeExecution<IntPtr>(() => Native.PcpatchTransform(pa, pcid));

        public static int PcpatchCmp(IntPtr pa1, IntPtr pa2)
            => SafeExecution<int>(() => Native.PcpatchCmp(pa1, pa2));

        public static bool PcpatchEq(IntPtr pa1, IntPtr pa2)
            => SafeExecution<bool>(() => Native.PcpatchEq(pa1, pa2));

        public static bool PcpatchNe(IntPtr pa1, IntPtr pa2)
            => SafeExecution<bool>(() => Native.PcpatchNe(pa1, pa2));

        public static bool PcpatchLt(IntPtr pa1, IntPtr pa2)
            => SafeExecution<bool>(() => Native.PcpatchLt(pa1, pa2));

        public static bool PcpatchLe(IntPtr pa1, IntPtr pa2)
            => SafeExecution<bool>(() => Native.PcpatchLe(pa1, pa2));

        public static bool PcpatchGt(IntPtr pa1, IntPtr pa2)
            => SafeExecution<bool>(() => Native.PcpatchGt(pa1, pa2));

        public static bool PcpatchGe(IntPtr pa1, IntPtr pa2)
            => SafeExecution<bool>(() => Native.PcpatchGe(pa1, pa2));

        public static IntPtr PcpointsetIn(string str)
            => SafeExecution<IntPtr>(() => Native.PcpointsetIn(str));

        public static IntPtr PcpointsetMake(IntPtr values, int count)
            => SafeExecution<IntPtr>(() => Native.PcpointsetMake(values, count));

        public static IntPtr PcpointToSet(IntPtr pt)
            => SafeExecution<IntPtr>(() => Native.PcpointToSet(pt));

        public static IntPtr PcpointsetStartValue(IntPtr s)
            => SafeExecution<IntPtr>(() => Native.PcpointsetStartValue(s));

        public static IntPtr PcpointsetEndValue(IntPtr s)
            => SafeExecution<IntPtr>(() => Native.PcpointsetEndValue(s));

        public static bool PcpointsetValueN(IntPtr s, int n, IntPtr result)
            => SafeExecution<bool>(() => Native.PcpointsetValueN(s, n, result));

        public static IntPtr[] PcpointsetValues(IntPtr s)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.PcpointsetValues(s, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = Marshal.ReadIntPtr(_p, _i * IntPtr.Size); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static bool ContainsSetPcpoint(IntPtr s, IntPtr pt)
            => SafeExecution<bool>(() => Native.ContainsSetPcpoint(s, pt));

        public static bool ContainedPcpointSet(IntPtr pt, IntPtr s)
            => SafeExecution<bool>(() => Native.ContainedPcpointSet(pt, s));

        public static IntPtr IntersectionPcpointSet(IntPtr pt, IntPtr s)
            => SafeExecution<IntPtr>(() => Native.IntersectionPcpointSet(pt, s));

        public static IntPtr IntersectionSetPcpoint(IntPtr s, IntPtr pt)
            => SafeExecution<IntPtr>(() => Native.IntersectionSetPcpoint(s, pt));

        public static IntPtr MinusPcpointSet(IntPtr pt, IntPtr s)
            => SafeExecution<IntPtr>(() => Native.MinusPcpointSet(pt, s));

        public static IntPtr MinusSetPcpoint(IntPtr s, IntPtr pt)
            => SafeExecution<IntPtr>(() => Native.MinusSetPcpoint(s, pt));

        public static IntPtr UnionPcpointSet(IntPtr pt, IntPtr s)
            => SafeExecution<IntPtr>(() => Native.UnionPcpointSet(pt, s));

        public static IntPtr UnionSetPcpoint(IntPtr s, IntPtr pt)
            => SafeExecution<IntPtr>(() => Native.UnionSetPcpoint(s, pt));

        public static IntPtr PcpointUnionTransfn(IntPtr state, IntPtr pt)
            => SafeExecution<IntPtr>(() => Native.PcpointUnionTransfn(state, pt));

        public static IntPtr PcpatchsetIn(string str)
            => SafeExecution<IntPtr>(() => Native.PcpatchsetIn(str));

        public static IntPtr PcpatchsetMake(IntPtr values, int count)
            => SafeExecution<IntPtr>(() => Native.PcpatchsetMake(values, count));

        public static IntPtr PcpatchToSet(IntPtr pa)
            => SafeExecution<IntPtr>(() => Native.PcpatchToSet(pa));

        public static IntPtr PcpatchsetStartValue(IntPtr s)
            => SafeExecution<IntPtr>(() => Native.PcpatchsetStartValue(s));

        public static IntPtr PcpatchsetEndValue(IntPtr s)
            => SafeExecution<IntPtr>(() => Native.PcpatchsetEndValue(s));

        public static bool PcpatchsetValueN(IntPtr s, int n, IntPtr result)
            => SafeExecution<bool>(() => Native.PcpatchsetValueN(s, n, result));

        public static IntPtr[] PcpatchsetValues(IntPtr s)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.PcpatchsetValues(s, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = Marshal.ReadIntPtr(_p, _i * IntPtr.Size); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static bool ContainsSetPcpatch(IntPtr s, IntPtr pa)
            => SafeExecution<bool>(() => Native.ContainsSetPcpatch(s, pa));

        public static bool ContainedPcpatchSet(IntPtr pa, IntPtr s)
            => SafeExecution<bool>(() => Native.ContainedPcpatchSet(pa, s));

        public static IntPtr IntersectionPcpatchSet(IntPtr pa, IntPtr s)
            => SafeExecution<IntPtr>(() => Native.IntersectionPcpatchSet(pa, s));

        public static IntPtr IntersectionSetPcpatch(IntPtr s, IntPtr pa)
            => SafeExecution<IntPtr>(() => Native.IntersectionSetPcpatch(s, pa));

        public static IntPtr MinusPcpatchSet(IntPtr pa, IntPtr s)
            => SafeExecution<IntPtr>(() => Native.MinusPcpatchSet(pa, s));

        public static IntPtr MinusSetPcpatch(IntPtr s, IntPtr pa)
            => SafeExecution<IntPtr>(() => Native.MinusSetPcpatch(s, pa));

        public static IntPtr UnionPcpatchSet(IntPtr pa, IntPtr s)
            => SafeExecution<IntPtr>(() => Native.UnionPcpatchSet(pa, s));

        public static IntPtr UnionSetPcpatch(IntPtr s, IntPtr pa)
            => SafeExecution<IntPtr>(() => Native.UnionSetPcpatch(s, pa));

        public static IntPtr PcpatchUnionTransfn(IntPtr state, IntPtr pa)
            => SafeExecution<IntPtr>(() => Native.PcpatchUnionTransfn(state, pa));

        public static IntPtr PointcloudsetTransform(IntPtr s, uint pcid)
            => SafeExecution<IntPtr>(() => Native.PointcloudsetTransform(s, pcid));

        public static IntPtr TpcboxAsEwkb(IntPtr bbox, byte variant, IntPtr size_out)
            => SafeExecution<IntPtr>(() => Native.TpcboxAsEwkb(bbox, variant, size_out));

        public static string TpcboxAsHexewkb(IntPtr bbox, byte variant)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.TpcboxAsHexewkb(bbox, variant, out _size));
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

        public static string TpcboxAsHexwkb(IntPtr bbox, byte variant)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.TpcboxAsHexwkb(bbox, variant, out _size));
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

        public static IntPtr TpcboxAsWkb(IntPtr bbox, byte variant, IntPtr size_out)
            => SafeExecution<IntPtr>(() => Native.TpcboxAsWkb(bbox, variant, size_out));

        public static IntPtr TpcboxFromHexwkb(string hexwkb)
            => SafeExecution<IntPtr>(() => Native.TpcboxFromHexwkb(hexwkb));

        public static IntPtr TpcboxFromWkb(IntPtr wkb, ulong size)
            => SafeExecution<IntPtr>(() => Native.TpcboxFromWkb(wkb, size));

        public static string TpcboxAsText(IntPtr bbox, int maxdd)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.TpcboxAsText(bbox, maxdd, out _size));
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

        public static IntPtr TpcboxIn(string str)
            => SafeExecution<IntPtr>(() => Native.TpcboxIn(str));

        public static string TpcboxOut(IntPtr bbox, int maxdd)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.TpcboxOut(bbox, maxdd, out _size));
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

        public static IntPtr TpcboxMake(bool hasx, bool hasz, bool geodetic, uint pcid, double xmin, double xmax, double ymin, double ymax, double zmin, double zmax, IntPtr period)
            => SafeExecution<IntPtr>(() => Native.TpcboxMake(hasx, hasz, geodetic, pcid, xmin, xmax, ymin, ymax, zmin, zmax, period));

        public static IntPtr TpcboxCopy(IntPtr bbox)
            => SafeExecution<IntPtr>(() => Native.TpcboxCopy(bbox));

        public static IntPtr PcpatchToTpcbox(IntPtr pa)
            => SafeExecution<IntPtr>(() => Native.PcpatchToTpcbox(pa));

        public static IntPtr TpointcloudToTpcbox(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TpointcloudToTpcbox(temp));

        public static IntPtr TpointcloudTransform(IntPtr temp, uint pcid)
            => SafeExecution<IntPtr>(() => Native.TpointcloudTransform(temp, pcid));

        public static IntPtr[] TpointcloudTpcboxes(IntPtr temp)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TpointcloudTpcboxes(temp, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 88); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] TpointcloudSplitNTpcboxes(IntPtr temp, int box_count)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TpointcloudSplitNTpcboxes(temp, box_count, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 88); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] TpointcloudSplitEachNTpcboxes(IntPtr temp, int elem_count)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TpointcloudSplitEachNTpcboxes(temp, elem_count, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 88); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] TpointcloudMergeNTpcboxes(IntPtr temp, int box_count)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TpointcloudMergeNTpcboxes(temp, box_count, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 88); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] TpointcloudMergeQueryTpcboxes(IntPtr temp, IntPtr query)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TpointcloudMergeQueryTpcboxes(temp, query, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 88); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] TpointcloudMergeEachNTpcboxes(IntPtr temp, int elem_count)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TpointcloudMergeEachNTpcboxes(temp, elem_count, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 88); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static bool TpcboxHasx(IntPtr bbox)
            => SafeExecution<bool>(() => Native.TpcboxHasx(bbox));

        public static bool TpcboxHasz(IntPtr bbox)
            => SafeExecution<bool>(() => Native.TpcboxHasz(bbox));

        public static bool TpcboxHast(IntPtr bbox)
            => SafeExecution<bool>(() => Native.TpcboxHast(bbox));

        public static bool TpcboxGeodetic(IntPtr bbox)
            => SafeExecution<bool>(() => Native.TpcboxGeodetic(bbox));

        public static bool TpcboxXmin(IntPtr bbox, IntPtr result)
            => SafeExecution<bool>(() => Native.TpcboxXmin(bbox, result));

        public static bool TpcboxXmax(IntPtr bbox, IntPtr result)
            => SafeExecution<bool>(() => Native.TpcboxXmax(bbox, result));

        public static bool TpcboxYmin(IntPtr bbox, IntPtr result)
            => SafeExecution<bool>(() => Native.TpcboxYmin(bbox, result));

        public static bool TpcboxYmax(IntPtr bbox, IntPtr result)
            => SafeExecution<bool>(() => Native.TpcboxYmax(bbox, result));

        public static bool TpcboxZmin(IntPtr bbox, IntPtr result)
            => SafeExecution<bool>(() => Native.TpcboxZmin(bbox, result));

        public static bool TpcboxZmax(IntPtr bbox, IntPtr result)
            => SafeExecution<bool>(() => Native.TpcboxZmax(bbox, result));

        public static bool TpcboxTmin(IntPtr bbox, IntPtr result)
            => SafeExecution<bool>(() => Native.TpcboxTmin(bbox, result));

        public static bool TpcboxTminInc(IntPtr bbox, IntPtr result)
            => SafeExecution<bool>(() => Native.TpcboxTminInc(bbox, result));

        public static bool TpcboxTmax(IntPtr bbox, IntPtr result)
            => SafeExecution<bool>(() => Native.TpcboxTmax(bbox, result));

        public static bool TpcboxTmaxInc(IntPtr bbox, IntPtr result)
            => SafeExecution<bool>(() => Native.TpcboxTmaxInc(bbox, result));

        public static int TpcboxSrid(IntPtr bbox)
            => SafeExecution<int>(() => Native.TpcboxSrid(bbox));

        public static uint TpcboxPcid(IntPtr bbox)
            => SafeExecution<uint>(() => Native.TpcboxPcid(bbox));

        public static IntPtr TpcboxToStbox(IntPtr bbox)
            => SafeExecution<IntPtr>(() => Native.TpcboxToStbox(bbox));

        public static IntPtr TpcboxRound(IntPtr bbox, int maxdd)
            => SafeExecution<IntPtr>(() => Native.TpcboxRound(bbox, maxdd));

        public static IntPtr TpcboxTransform(IntPtr bbox, uint pcid)
            => SafeExecution<IntPtr>(() => Native.TpcboxTransform(bbox, pcid));

        public static IntPtr UnionTpcboxTpcbox(IntPtr box1, IntPtr box2, bool strict)
            => SafeExecution<IntPtr>(() => Native.UnionTpcboxTpcbox(box1, box2, strict));

        public static bool InterTpcboxTpcbox(IntPtr box1, IntPtr box2, IntPtr result)
            => SafeExecution<bool>(() => Native.InterTpcboxTpcbox(box1, box2, result));

        public static IntPtr IntersectionTpcboxTpcbox(IntPtr box1, IntPtr box2)
            => SafeExecution<IntPtr>(() => Native.IntersectionTpcboxTpcbox(box1, box2));

        public static bool ContainsTpcboxTpcbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.ContainsTpcboxTpcbox(box1, box2));

        public static bool ContainedTpcboxTpcbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.ContainedTpcboxTpcbox(box1, box2));

        public static bool OverlapsTpcboxTpcbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.OverlapsTpcboxTpcbox(box1, box2));

        public static bool SameTpcboxTpcbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.SameTpcboxTpcbox(box1, box2));

        public static bool AdjacentTpcboxTpcbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.AdjacentTpcboxTpcbox(box1, box2));

        public static int TpcboxCmp(IntPtr box1, IntPtr box2)
            => SafeExecution<int>(() => Native.TpcboxCmp(box1, box2));

        public static bool TpcboxEq(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.TpcboxEq(box1, box2));

        public static bool TpcboxNe(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.TpcboxNe(box1, box2));

        public static IntPtr TpcboxSortkey(IntPtr bbox, IntPtr size)
            => SafeExecution<IntPtr>(() => Native.TpcboxSortkey(bbox, size));

        public static bool TpcboxLt(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.TpcboxLt(box1, box2));

        public static bool TpcboxLe(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.TpcboxLe(box1, box2));

        public static bool TpcboxGt(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.TpcboxGt(box1, box2));

        public static bool TpcboxGe(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.TpcboxGe(box1, box2));

        public static bool LeftTpcboxTpcbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.LeftTpcboxTpcbox(box1, box2));

        public static bool OverleftTpcboxTpcbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.OverleftTpcboxTpcbox(box1, box2));

        public static bool RightTpcboxTpcbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.RightTpcboxTpcbox(box1, box2));

        public static bool OverrightTpcboxTpcbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.OverrightTpcboxTpcbox(box1, box2));

        public static bool BelowTpcboxTpcbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.BelowTpcboxTpcbox(box1, box2));

        public static bool OverbelowTpcboxTpcbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.OverbelowTpcboxTpcbox(box1, box2));

        public static bool AboveTpcboxTpcbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.AboveTpcboxTpcbox(box1, box2));

        public static bool OveraboveTpcboxTpcbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.OveraboveTpcboxTpcbox(box1, box2));

        public static bool FrontTpcboxTpcbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.FrontTpcboxTpcbox(box1, box2));

        public static bool OverfrontTpcboxTpcbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.OverfrontTpcboxTpcbox(box1, box2));

        public static bool BackTpcboxTpcbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.BackTpcboxTpcbox(box1, box2));

        public static bool OverbackTpcboxTpcbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.OverbackTpcboxTpcbox(box1, box2));

        public static bool BeforeTpcboxTpcbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.BeforeTpcboxTpcbox(box1, box2));

        public static bool OverbeforeTpcboxTpcbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.OverbeforeTpcboxTpcbox(box1, box2));

        public static bool AfterTpcboxTpcbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.AfterTpcboxTpcbox(box1, box2));

        public static bool OverafterTpcboxTpcbox(IntPtr box1, IntPtr box2)
            => SafeExecution<bool>(() => Native.OverafterTpcboxTpcbox(box1, box2));

        public static IntPtr TpcpointIn(string str)
            => SafeExecution<IntPtr>(() => Native.TpcpointIn(str));

        public static IntPtr TpcpointFromMfjson(string mfjson)
            => SafeExecution<IntPtr>(() => Native.TpcpointFromMfjson(mfjson));

        public static IntPtr TpcpatchIn(string str)
            => SafeExecution<IntPtr>(() => Native.TpcpatchIn(str));

        public static IntPtr TpcpatchFromMfjson(string mfjson)
            => SafeExecution<IntPtr>(() => Native.TpcpatchFromMfjson(mfjson));

        public static IntPtr TpcpointinstIn(string str)
            => SafeExecution<IntPtr>(() => Native.TpcpointinstIn(str));

        public static IntPtr TpcpointseqIn(string str, int interp)
            => SafeExecution<IntPtr>(() => Native.TpcpointseqIn(str, interp));

        public static IntPtr TpcpointseqsetIn(string str)
            => SafeExecution<IntPtr>(() => Native.TpcpointseqsetIn(str));

        public static IntPtr TpcpatchinstIn(string str)
            => SafeExecution<IntPtr>(() => Native.TpcpatchinstIn(str));

        public static IntPtr TpcpatchseqIn(string str, int interp)
            => SafeExecution<IntPtr>(() => Native.TpcpatchseqIn(str, interp));

        public static IntPtr TpcpatchseqsetIn(string str)
            => SafeExecution<IntPtr>(() => Native.TpcpatchseqsetIn(str));

        public static IntPtr TpcpointToTgeompoint(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TpcpointToTgeompoint(temp));

        public static IntPtr TpcpointToTgeogpoint(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TpcpointToTgeogpoint(temp));

        public static IntPtr TpcpatchToTgeometry(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TpcpatchToTgeometry(temp));

        public static IntPtr TpcpatchToTgeography(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TpcpatchToTgeography(temp));

        public static IntPtr TpcpointinstMake(IntPtr pt, long t)
            => SafeExecution<IntPtr>(() => Native.TpcpointinstMake(pt, t));

        public static IntPtr TpcpointseqFromBaseTstzset(IntPtr pt, IntPtr s)
            => SafeExecution<IntPtr>(() => Native.TpcpointseqFromBaseTstzset(pt, s));

        public static IntPtr TpcpointseqFromBaseTstzspan(IntPtr pt, IntPtr sp, int interp)
            => SafeExecution<IntPtr>(() => Native.TpcpointseqFromBaseTstzspan(pt, sp, interp));

        public static IntPtr TpcpointseqsetFromBaseTstzspanset(IntPtr pt, IntPtr ss, int interp)
            => SafeExecution<IntPtr>(() => Native.TpcpointseqsetFromBaseTstzspanset(pt, ss, interp));

        public static IntPtr TpcpointFromBaseTemp(IntPtr pt, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TpcpointFromBaseTemp(pt, temp));

        public static IntPtr TpcpointStartValue(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TpcpointStartValue(temp));

        public static IntPtr TpcpointEndValue(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TpcpointEndValue(temp));

        public static IntPtr TpcpointValue(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TpcpointValue(temp));

        public static IntPtr TpcpointGetX(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TpcpointGetX(temp));

        public static IntPtr TpcpointGetY(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TpcpointGetY(temp));

        public static IntPtr TpcpointGetZ(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TpcpointGetZ(temp));

        public static IntPtr TpcpointGetDim(IntPtr temp, string name)
            => SafeExecution<IntPtr>(() => Native.TpcpointGetDim(temp, name));

        public static bool TpcpointValueN(IntPtr temp, int n, IntPtr result)
            => SafeExecution<bool>(() => Native.TpcpointValueN(temp, n, result));

        public static IntPtr[] TpcpointValues(IntPtr temp)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TpcpointValues(temp, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = Marshal.ReadIntPtr(_p, _i * IntPtr.Size); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static (IntPtr[], IntPtr[]) TpcpointUnnest(IntPtr temp)
        {
            IntPtr _out_values = Marshal.AllocHGlobal(IntPtr.Size);
            IntPtr _count_count = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _resultPtr = SafeExecution<IntPtr>(() => Native.TpcpointUnnest(temp, _out_values, _count_count));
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

        public static bool TpcpointValueAtTimestamptz(IntPtr temp, long t, bool strict, IntPtr value)
            => SafeExecution<bool>(() => Native.TpcpointValueAtTimestamptz(temp, t, strict, value));

        public static IntPtr TpcpointAtValue(IntPtr temp, IntPtr pt)
            => SafeExecution<IntPtr>(() => Native.TpcpointAtValue(temp, pt));

        public static IntPtr TpcpointMinusValue(IntPtr temp, IntPtr pt)
            => SafeExecution<IntPtr>(() => Native.TpcpointMinusValue(temp, pt));

        public static IntPtr TpcpointAtTpcbox(IntPtr temp, IntPtr bbox, bool border_inc)
            => SafeExecution<IntPtr>(() => Native.TpcpointAtTpcbox(temp, bbox, border_inc));

        public static IntPtr TpcpointMinusTpcbox(IntPtr temp, IntPtr bbox, bool border_inc)
            => SafeExecution<IntPtr>(() => Native.TpcpointMinusTpcbox(temp, bbox, border_inc));

        public static uint TpcpointPcid(IntPtr temp)
            => SafeExecution<uint>(() => Native.TpcpointPcid(temp));

        public static IntPtr TpcpatchinstMake(IntPtr pa, long t)
            => SafeExecution<IntPtr>(() => Native.TpcpatchinstMake(pa, t));

        public static IntPtr TpcpatchseqFromBaseTstzset(IntPtr pa, IntPtr s)
            => SafeExecution<IntPtr>(() => Native.TpcpatchseqFromBaseTstzset(pa, s));

        public static IntPtr TpcpatchseqFromBaseTstzspan(IntPtr pa, IntPtr sp)
            => SafeExecution<IntPtr>(() => Native.TpcpatchseqFromBaseTstzspan(pa, sp));

        public static IntPtr TpcpatchseqsetFromBaseTstzspanset(IntPtr pa, IntPtr ss)
            => SafeExecution<IntPtr>(() => Native.TpcpatchseqsetFromBaseTstzspanset(pa, ss));

        public static IntPtr TpcpatchFromBaseTemp(IntPtr pa, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TpcpatchFromBaseTemp(pa, temp));

        public static IntPtr TpcpatchStartValue(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TpcpatchStartValue(temp));

        public static IntPtr TpcpatchEndValue(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TpcpatchEndValue(temp));

        public static IntPtr TpcpatchValue(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TpcpatchValue(temp));

        public static bool TpcpatchValueN(IntPtr temp, int n, IntPtr result)
            => SafeExecution<bool>(() => Native.TpcpatchValueN(temp, n, result));

        public static IntPtr[] TpcpatchValues(IntPtr temp)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TpcpatchValues(temp, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = Marshal.ReadIntPtr(_p, _i * IntPtr.Size); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static (IntPtr[], IntPtr[]) TpcpatchUnnest(IntPtr temp)
        {
            IntPtr _out_values = Marshal.AllocHGlobal(IntPtr.Size);
            IntPtr _count_count = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _resultPtr = SafeExecution<IntPtr>(() => Native.TpcpatchUnnest(temp, _out_values, _count_count));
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

        public static bool TpcpatchValueAtTimestamptz(IntPtr temp, long t, bool strict, IntPtr value)
            => SafeExecution<bool>(() => Native.TpcpatchValueAtTimestamptz(temp, t, strict, value));

        public static IntPtr TpcpatchAtValue(IntPtr temp, IntPtr pa)
            => SafeExecution<IntPtr>(() => Native.TpcpatchAtValue(temp, pa));

        public static IntPtr TpcpatchMinusValue(IntPtr temp, IntPtr pa)
            => SafeExecution<IntPtr>(() => Native.TpcpatchMinusValue(temp, pa));

        public static IntPtr TpcpatchAtTpcbox(IntPtr temp, IntPtr bbox, bool border_inc)
            => SafeExecution<IntPtr>(() => Native.TpcpatchAtTpcbox(temp, bbox, border_inc));

        public static IntPtr TpcpatchMinusTpcbox(IntPtr temp, IntPtr bbox, bool border_inc)
            => SafeExecution<IntPtr>(() => Native.TpcpatchMinusTpcbox(temp, bbox, border_inc));

        public static IntPtr TpcpatchAtTpcboxFine(IntPtr temp, IntPtr bbox, bool border_inc)
            => SafeExecution<IntPtr>(() => Native.TpcpatchAtTpcboxFine(temp, bbox, border_inc));

        public static IntPtr TpcpatchMinusTpcboxFine(IntPtr temp, IntPtr bbox, bool border_inc)
            => SafeExecution<IntPtr>(() => Native.TpcpatchMinusTpcboxFine(temp, bbox, border_inc));

        public static IntPtr TpcpatchAtGeometry(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TpcpatchAtGeometry(temp, gs));

        public static IntPtr TpcpatchMinusGeometry(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TpcpatchMinusGeometry(temp, gs));

        public static uint TpcpatchPcid(IntPtr temp)
            => SafeExecution<uint>(() => Native.TpcpatchPcid(temp));

        public static uint TpcpatchStartNumPoints(IntPtr temp)
            => SafeExecution<uint>(() => Native.TpcpatchStartNumPoints(temp));

        public static uint TpcpatchEndNumPoints(IntPtr temp)
            => SafeExecution<uint>(() => Native.TpcpatchEndNumPoints(temp));

        public static long TpcpatchNumPoints(IntPtr temp)
            => SafeExecution<long>(() => Native.TpcpatchNumPoints(temp));

        public static (IntPtr[], long[]) TpcpatchPoints(IntPtr temp)
        {
            IntPtr _out_times = Marshal.AllocHGlobal(IntPtr.Size);
            IntPtr _count_count = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _resultPtr = SafeExecution<IntPtr>(() => Native.TpcpatchPoints(temp, _out_times, _count_count));
                int _n = Marshal.ReadInt32(_count_count);
                IntPtr[] _resultArr = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _resultArr[_i] = Marshal.ReadIntPtr(_resultPtr, _i * IntPtr.Size); }
                IntPtr __out_times_arr = Marshal.ReadIntPtr(_out_times);
                long[] __out_times_out = new long[_n];
                Marshal.Copy(__out_times_arr, __out_times_out, 0, _n);
                return (_resultArr, __out_times_out);
            }
            finally
            {
            Marshal.FreeHGlobal(_out_times);
            Marshal.FreeHGlobal(_count_count);
            }
        }

        public static IntPtr TpcpatchSwath(IntPtr temp, IntPtr maxt)
            => SafeExecution<IntPtr>(() => Native.TpcpatchSwath(temp, maxt));

        public static int EverEqPcpointTpcpoint(IntPtr pt, IntPtr temp)
            => SafeExecution<int>(() => Native.EverEqPcpointTpcpoint(pt, temp));

        public static int EverEqTpcpointPcpoint(IntPtr temp, IntPtr pt)
            => SafeExecution<int>(() => Native.EverEqTpcpointPcpoint(temp, pt));

        public static int EverEqTpcpointTpcpoint(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.EverEqTpcpointTpcpoint(temp1, temp2));

        public static int EverNePcpointTpcpoint(IntPtr pt, IntPtr temp)
            => SafeExecution<int>(() => Native.EverNePcpointTpcpoint(pt, temp));

        public static int EverNeTpcpointPcpoint(IntPtr temp, IntPtr pt)
            => SafeExecution<int>(() => Native.EverNeTpcpointPcpoint(temp, pt));

        public static int EverNeTpcpointTpcpoint(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.EverNeTpcpointTpcpoint(temp1, temp2));

        public static int AlwaysEqPcpointTpcpoint(IntPtr pt, IntPtr temp)
            => SafeExecution<int>(() => Native.AlwaysEqPcpointTpcpoint(pt, temp));

        public static int AlwaysEqTpcpointPcpoint(IntPtr temp, IntPtr pt)
            => SafeExecution<int>(() => Native.AlwaysEqTpcpointPcpoint(temp, pt));

        public static int AlwaysEqTpcpointTpcpoint(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.AlwaysEqTpcpointTpcpoint(temp1, temp2));

        public static int AlwaysNePcpointTpcpoint(IntPtr pt, IntPtr temp)
            => SafeExecution<int>(() => Native.AlwaysNePcpointTpcpoint(pt, temp));

        public static int AlwaysNeTpcpointPcpoint(IntPtr temp, IntPtr pt)
            => SafeExecution<int>(() => Native.AlwaysNeTpcpointPcpoint(temp, pt));

        public static int AlwaysNeTpcpointTpcpoint(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.AlwaysNeTpcpointTpcpoint(temp1, temp2));

        public static int EverOverlapsTpcboxTpcpoint(IntPtr bbox, IntPtr temp)
            => SafeExecution<int>(() => Native.EverOverlapsTpcboxTpcpoint(bbox, temp));

        public static int EverOverlapsTpcpointTpcbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<int>(() => Native.EverOverlapsTpcpointTpcbox(temp, bbox));

        public static int AlwaysOverlapsTpcboxTpcpoint(IntPtr bbox, IntPtr temp)
            => SafeExecution<int>(() => Native.AlwaysOverlapsTpcboxTpcpoint(bbox, temp));

        public static int AlwaysOverlapsTpcpointTpcbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<int>(() => Native.AlwaysOverlapsTpcpointTpcbox(temp, bbox));

        public static int EverEqPcpatchTpcpatch(IntPtr pa, IntPtr temp)
            => SafeExecution<int>(() => Native.EverEqPcpatchTpcpatch(pa, temp));

        public static int EverEqTpcpatchPcpatch(IntPtr temp, IntPtr pa)
            => SafeExecution<int>(() => Native.EverEqTpcpatchPcpatch(temp, pa));

        public static int EverEqTpcpatchTpcpatch(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.EverEqTpcpatchTpcpatch(temp1, temp2));

        public static int EverNePcpatchTpcpatch(IntPtr pa, IntPtr temp)
            => SafeExecution<int>(() => Native.EverNePcpatchTpcpatch(pa, temp));

        public static int EverNeTpcpatchPcpatch(IntPtr temp, IntPtr pa)
            => SafeExecution<int>(() => Native.EverNeTpcpatchPcpatch(temp, pa));

        public static int EverNeTpcpatchTpcpatch(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.EverNeTpcpatchTpcpatch(temp1, temp2));

        public static int AlwaysEqPcpatchTpcpatch(IntPtr pa, IntPtr temp)
            => SafeExecution<int>(() => Native.AlwaysEqPcpatchTpcpatch(pa, temp));

        public static int AlwaysEqTpcpatchPcpatch(IntPtr temp, IntPtr pa)
            => SafeExecution<int>(() => Native.AlwaysEqTpcpatchPcpatch(temp, pa));

        public static int AlwaysEqTpcpatchTpcpatch(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.AlwaysEqTpcpatchTpcpatch(temp1, temp2));

        public static int AlwaysNePcpatchTpcpatch(IntPtr pa, IntPtr temp)
            => SafeExecution<int>(() => Native.AlwaysNePcpatchTpcpatch(pa, temp));

        public static int AlwaysNeTpcpatchPcpatch(IntPtr temp, IntPtr pa)
            => SafeExecution<int>(() => Native.AlwaysNeTpcpatchPcpatch(temp, pa));

        public static int AlwaysNeTpcpatchTpcpatch(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.AlwaysNeTpcpatchTpcpatch(temp1, temp2));

        public static int EverOverlapsTpcboxTpcpatch(IntPtr bbox, IntPtr temp)
            => SafeExecution<int>(() => Native.EverOverlapsTpcboxTpcpatch(bbox, temp));

        public static int EverOverlapsTpcpatchTpcbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<int>(() => Native.EverOverlapsTpcpatchTpcbox(temp, bbox));

        public static int AlwaysOverlapsTpcboxTpcpatch(IntPtr bbox, IntPtr temp)
            => SafeExecution<int>(() => Native.AlwaysOverlapsTpcboxTpcpatch(bbox, temp));

        public static int AlwaysOverlapsTpcpatchTpcbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<int>(() => Native.AlwaysOverlapsTpcpatchTpcbox(temp, bbox));

        public static IntPtr TeqPcpointTpcpoint(IntPtr pt, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TeqPcpointTpcpoint(pt, temp));

        public static IntPtr TeqTpcpointPcpoint(IntPtr temp, IntPtr pt)
            => SafeExecution<IntPtr>(() => Native.TeqTpcpointPcpoint(temp, pt));

        public static IntPtr TnePcpointTpcpoint(IntPtr pt, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TnePcpointTpcpoint(pt, temp));

        public static IntPtr TneTpcpointPcpoint(IntPtr temp, IntPtr pt)
            => SafeExecution<IntPtr>(() => Native.TneTpcpointPcpoint(temp, pt));

        public static IntPtr TeqPcpatchTpcpatch(IntPtr pa, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TeqPcpatchTpcpatch(pa, temp));

        public static IntPtr TeqTpcpatchPcpatch(IntPtr temp, IntPtr pa)
            => SafeExecution<IntPtr>(() => Native.TeqTpcpatchPcpatch(temp, pa));

        public static IntPtr TnePcpatchTpcpatch(IntPtr pa, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TnePcpatchTpcpatch(pa, temp));

        public static IntPtr TneTpcpatchPcpatch(IntPtr temp, IntPtr pa)
            => SafeExecution<IntPtr>(() => Native.TneTpcpatchPcpatch(temp, pa));

        public static bool AdjacentTpcboxTpointcloud(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.AdjacentTpcboxTpointcloud(bbox, temp));

        public static bool AdjacentTpointcloudTpcbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.AdjacentTpointcloudTpcbox(temp, bbox));

        public static bool AdjacentTpointcloudTpointcloud(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.AdjacentTpointcloudTpointcloud(temp1, temp2));

        public static bool ContainedTpcboxTpointcloud(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.ContainedTpcboxTpointcloud(bbox, temp));

        public static bool ContainedTpointcloudTpcbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.ContainedTpointcloudTpcbox(temp, bbox));

        public static bool ContainedTpointcloudTpointcloud(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.ContainedTpointcloudTpointcloud(temp1, temp2));

        public static bool ContainsTpcboxTpointcloud(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.ContainsTpcboxTpointcloud(bbox, temp));

        public static bool ContainsTpointcloudTpcbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.ContainsTpointcloudTpcbox(temp, bbox));

        public static bool ContainsTpointcloudTpointcloud(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.ContainsTpointcloudTpointcloud(temp1, temp2));

        public static bool OverlapsTpcboxTpointcloud(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.OverlapsTpcboxTpointcloud(bbox, temp));

        public static bool OverlapsTpointcloudTpcbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.OverlapsTpointcloudTpcbox(temp, bbox));

        public static bool OverlapsTpointcloudTpointcloud(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.OverlapsTpointcloudTpointcloud(temp1, temp2));

        public static bool SameTpcboxTpointcloud(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.SameTpcboxTpointcloud(bbox, temp));

        public static bool SameTpointcloudTpcbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.SameTpointcloudTpcbox(temp, bbox));

        public static bool SameTpointcloudTpointcloud(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.SameTpointcloudTpointcloud(temp1, temp2));

        public static bool LeftTpcboxTpointcloud(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.LeftTpcboxTpointcloud(bbox, temp));

        public static bool LeftTpointcloudTpcbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.LeftTpointcloudTpcbox(temp, bbox));

        public static bool LeftTpointcloudTpointcloud(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.LeftTpointcloudTpointcloud(temp1, temp2));

        public static bool OverleftTpcboxTpointcloud(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.OverleftTpcboxTpointcloud(bbox, temp));

        public static bool OverleftTpointcloudTpcbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.OverleftTpointcloudTpcbox(temp, bbox));

        public static bool OverleftTpointcloudTpointcloud(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.OverleftTpointcloudTpointcloud(temp1, temp2));

        public static bool RightTpcboxTpointcloud(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.RightTpcboxTpointcloud(bbox, temp));

        public static bool RightTpointcloudTpcbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.RightTpointcloudTpcbox(temp, bbox));

        public static bool RightTpointcloudTpointcloud(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.RightTpointcloudTpointcloud(temp1, temp2));

        public static bool OverrightTpcboxTpointcloud(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.OverrightTpcboxTpointcloud(bbox, temp));

        public static bool OverrightTpointcloudTpcbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.OverrightTpointcloudTpcbox(temp, bbox));

        public static bool OverrightTpointcloudTpointcloud(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.OverrightTpointcloudTpointcloud(temp1, temp2));

        public static bool BelowTpcboxTpointcloud(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.BelowTpcboxTpointcloud(bbox, temp));

        public static bool BelowTpointcloudTpcbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.BelowTpointcloudTpcbox(temp, bbox));

        public static bool BelowTpointcloudTpointcloud(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.BelowTpointcloudTpointcloud(temp1, temp2));

        public static bool OverbelowTpcboxTpointcloud(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.OverbelowTpcboxTpointcloud(bbox, temp));

        public static bool OverbelowTpointcloudTpcbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.OverbelowTpointcloudTpcbox(temp, bbox));

        public static bool OverbelowTpointcloudTpointcloud(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.OverbelowTpointcloudTpointcloud(temp1, temp2));

        public static bool AboveTpcboxTpointcloud(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.AboveTpcboxTpointcloud(bbox, temp));

        public static bool AboveTpointcloudTpcbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.AboveTpointcloudTpcbox(temp, bbox));

        public static bool AboveTpointcloudTpointcloud(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.AboveTpointcloudTpointcloud(temp1, temp2));

        public static bool OveraboveTpcboxTpointcloud(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.OveraboveTpcboxTpointcloud(bbox, temp));

        public static bool OveraboveTpointcloudTpcbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.OveraboveTpointcloudTpcbox(temp, bbox));

        public static bool OveraboveTpointcloudTpointcloud(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.OveraboveTpointcloudTpointcloud(temp1, temp2));

        public static bool FrontTpcboxTpointcloud(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.FrontTpcboxTpointcloud(bbox, temp));

        public static bool FrontTpointcloudTpcbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.FrontTpointcloudTpcbox(temp, bbox));

        public static bool FrontTpointcloudTpointcloud(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.FrontTpointcloudTpointcloud(temp1, temp2));

        public static bool OverfrontTpcboxTpointcloud(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.OverfrontTpcboxTpointcloud(bbox, temp));

        public static bool OverfrontTpointcloudTpcbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.OverfrontTpointcloudTpcbox(temp, bbox));

        public static bool OverfrontTpointcloudTpointcloud(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.OverfrontTpointcloudTpointcloud(temp1, temp2));

        public static bool BackTpcboxTpointcloud(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.BackTpcboxTpointcloud(bbox, temp));

        public static bool BackTpointcloudTpcbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.BackTpointcloudTpcbox(temp, bbox));

        public static bool BackTpointcloudTpointcloud(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.BackTpointcloudTpointcloud(temp1, temp2));

        public static bool OverbackTpcboxTpointcloud(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.OverbackTpcboxTpointcloud(bbox, temp));

        public static bool OverbackTpointcloudTpcbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.OverbackTpointcloudTpcbox(temp, bbox));

        public static bool OverbackTpointcloudTpointcloud(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.OverbackTpointcloudTpointcloud(temp1, temp2));

        public static bool BeforeTpcboxTpointcloud(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.BeforeTpcboxTpointcloud(bbox, temp));

        public static bool BeforeTpointcloudTpcbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.BeforeTpointcloudTpcbox(temp, bbox));

        public static bool BeforeTpointcloudTpointcloud(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.BeforeTpointcloudTpointcloud(temp1, temp2));

        public static bool OverbeforeTpcboxTpointcloud(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.OverbeforeTpcboxTpointcloud(bbox, temp));

        public static bool OverbeforeTpointcloudTpcbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.OverbeforeTpointcloudTpcbox(temp, bbox));

        public static bool OverbeforeTpointcloudTpointcloud(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.OverbeforeTpointcloudTpointcloud(temp1, temp2));

        public static bool AfterTpcboxTpointcloud(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.AfterTpcboxTpointcloud(bbox, temp));

        public static bool AfterTpointcloudTpcbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.AfterTpointcloudTpcbox(temp, bbox));

        public static bool AfterTpointcloudTpointcloud(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.AfterTpointcloudTpointcloud(temp1, temp2));

        public static bool OverafterTpcboxTpointcloud(IntPtr bbox, IntPtr temp)
            => SafeExecution<bool>(() => Native.OverafterTpcboxTpointcloud(bbox, temp));

        public static bool OverafterTpointcloudTpcbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<bool>(() => Native.OverafterTpointcloudTpcbox(temp, bbox));

        public static bool OverafterTpointcloudTpointcloud(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.OverafterTpointcloudTpointcloud(temp1, temp2));

        public static double NadTpcboxTpcbox(IntPtr box1, IntPtr box2)
            => SafeExecution<double>(() => Native.NadTpcboxTpcbox(box1, box2));

        public static double NadTpointcloudTpcbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<double>(() => Native.NadTpointcloudTpcbox(temp, bbox));

        public static double NadTpointcloudTpointcloud(IntPtr temp1, IntPtr temp2)
            => SafeExecution<double>(() => Native.NadTpointcloudTpointcloud(temp1, temp2));

        public static IntPtr TpcExtentTransfn(IntPtr state, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TpcExtentTransfn(state, temp));

        public static IntPtr TpcboxExtentTransfn(IntPtr state, IntPtr bbox)
            => SafeExecution<IntPtr>(() => Native.TpcboxExtentTransfn(state, bbox));

        public static IntPtr TpcpatchTdensityTransfn(IntPtr state, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TpcpatchTdensityTransfn(state, temp));

        public static IntPtr TpcpatchTnumPointsTransfn(IntPtr state, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TpcpatchTnumPointsTransfn(state, temp));

        public static bool EintersectsTpcpointGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<bool>(() => Native.EintersectsTpcpointGeo(temp, gs));

        public static bool EintersectsTpcpatchGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<bool>(() => Native.EintersectsTpcpatchGeo(temp, gs));

        public static double NadTpcpointGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<double>(() => Native.NadTpcpointGeo(temp, gs));

    }
}
