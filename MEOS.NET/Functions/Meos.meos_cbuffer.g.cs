#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Structures;

namespace MEOS.NET.Functions
{
    /// <summary>The MEOS functions <c>meos_cbuffer.h</c> declares.</summary>
    public static partial class Meos
    {
        public static IntPtr CbufferAsEwkb(IntPtr cb, byte variant, IntPtr size_out)
            => SafeExecution<IntPtr>(() => Native.CbufferAsEwkb(cb, variant, size_out));

        public static string CbufferAsEwkt(IntPtr cb, int maxdd)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.CbufferAsEwkt(cb, maxdd, out _size));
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

        public static string CbufferAsHexewkb(IntPtr cb, byte variant)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.CbufferAsHexewkb(cb, variant, out _size));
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

        public static string CbufferAsHexwkb(IntPtr cb, byte variant)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.CbufferAsHexwkb(cb, variant, out _size));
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

        public static string CbufferAsText(IntPtr cb, int maxdd)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.CbufferAsText(cb, maxdd, out _size));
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

        public static byte[] CbufferarrAsEwkt(IntPtr cbarr, int count, int maxdd)
        {
            IntPtr _p = SafeExecution<IntPtr>(() => Native.CbufferarrAsEwkt(cbarr, count, maxdd));
            int _n = count;
            byte[] _out = new byte[_n];
            Marshal.Copy(_p, _out, 0, _n);
            return _out;
        }

        public static byte[] CbufferarrAsText(IntPtr cbarr, int count, int maxdd)
        {
            IntPtr _p = SafeExecution<IntPtr>(() => Native.CbufferarrAsText(cbarr, count, maxdd));
            int _n = count;
            byte[] _out = new byte[_n];
            Marshal.Copy(_p, _out, 0, _n);
            return _out;
        }

        public static IntPtr CbufferAsWkb(IntPtr cb, byte variant, IntPtr size_out)
            => SafeExecution<IntPtr>(() => Native.CbufferAsWkb(cb, variant, size_out));

        public static IntPtr CbufferFromHexwkb(string hexwkb)
            => SafeExecution<IntPtr>(() => Native.CbufferFromHexwkb(hexwkb));

        public static IntPtr CbufferFromWkb(IntPtr wkb, ulong size)
            => SafeExecution<IntPtr>(() => Native.CbufferFromWkb(wkb, size));

        public static IntPtr CbufferIn(string str)
            => SafeExecution<IntPtr>(() => Native.CbufferIn(str));

        public static string CbufferOut(IntPtr cb, int maxdd)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.CbufferOut(cb, maxdd, out _size));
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

        public static IntPtr CbufferCopy(IntPtr cb)
            => SafeExecution<IntPtr>(() => Native.CbufferCopy(cb));

        public static IntPtr CbufferMake(IntPtr point, double radius)
            => SafeExecution<IntPtr>(() => Native.CbufferMake(point, radius));

        public static IntPtr CbufferToGeom(IntPtr cb)
            => SafeExecution<IntPtr>(() => Native.CbufferToGeom(cb));

        public static IntPtr CbufferToGeog(IntPtr cb)
            => SafeExecution<IntPtr>(() => Native.CbufferToGeog(cb));

        public static IntPtr CbufferToStbox(IntPtr cb)
            => SafeExecution<IntPtr>(() => Native.CbufferToStbox(cb));

        public static IntPtr CbufferarrToGeom(IntPtr cbarr, int count)
            => SafeExecution<IntPtr>(() => Native.CbufferarrToGeom(cbarr, count));

        public static IntPtr GeomToCbuffer(IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.GeomToCbuffer(gs));

        public static uint CbufferHash(IntPtr cb)
            => SafeExecution<uint>(() => Native.CbufferHash(cb));

        public static ulong CbufferHashExtended(IntPtr cb, ulong seed)
            => SafeExecution<ulong>(() => Native.CbufferHashExtended(cb, seed));

        public static int CbufferMemSize(IntPtr cb)
            => SafeExecution<int>(() => Native.CbufferMemSize(cb));

        public static IntPtr CbufferPoint(IntPtr cb)
            => SafeExecution<IntPtr>(() => Native.CbufferPoint(cb));

        public static double CbufferRadius(IntPtr cb)
            => SafeExecution<double>(() => Native.CbufferRadius(cb));

        public static IntPtr CbufferRound(IntPtr cb, int maxdd)
            => SafeExecution<IntPtr>(() => Native.CbufferRound(cb, maxdd));

        public static IntPtr[] CbufferarrRound(IntPtr cbarr, int count, int maxdd)
        {
            IntPtr _p = SafeExecution<IntPtr>(() => Native.CbufferarrRound(cbarr, count, maxdd));
            int _n = count;
            IntPtr[] _out = new IntPtr[_n];
            for (int _i = 0; _i < _n; _i++)
            { _out[_i] = Marshal.ReadIntPtr(_p, _i * IntPtr.Size); }
            return _out;
        }

        public static IntPtr CbufferSetSrid(IntPtr cb, int srid)
            => SafeExecution<IntPtr>(() => Native.CbufferSetSrid(cb, srid));

        public static int CbufferSrid(IntPtr cb)
            => SafeExecution<int>(() => Native.CbufferSrid(cb));

        public static IntPtr CbufferTransform(IntPtr cb, int srid)
            => SafeExecution<IntPtr>(() => Native.CbufferTransform(cb, srid));

        public static IntPtr CbufferTransformPipeline(IntPtr cb, string pipelinestr, int srid, bool is_forward)
            => SafeExecution<IntPtr>(() => Native.CbufferTransformPipeline(cb, pipelinestr, srid, is_forward));

        public static int ContainsCbufferCbuffer(IntPtr cb1, IntPtr cb2)
            => SafeExecution<int>(() => Native.ContainsCbufferCbuffer(cb1, cb2));

        public static int CoversCbufferCbuffer(IntPtr cb1, IntPtr cb2)
            => SafeExecution<int>(() => Native.CoversCbufferCbuffer(cb1, cb2));

        public static int DisjointCbufferCbuffer(IntPtr cb1, IntPtr cb2)
            => SafeExecution<int>(() => Native.DisjointCbufferCbuffer(cb1, cb2));

        public static int DwithinCbufferCbuffer(IntPtr cb1, IntPtr cb2, double dist)
            => SafeExecution<int>(() => Native.DwithinCbufferCbuffer(cb1, cb2, dist));

        public static int IntersectsCbufferCbuffer(IntPtr cb1, IntPtr cb2)
            => SafeExecution<int>(() => Native.IntersectsCbufferCbuffer(cb1, cb2));

        public static int TouchesCbufferCbuffer(IntPtr cb1, IntPtr cb2)
            => SafeExecution<int>(() => Native.TouchesCbufferCbuffer(cb1, cb2));

        public static IntPtr CbufferTstzspanToStbox(IntPtr cb, IntPtr s)
            => SafeExecution<IntPtr>(() => Native.CbufferTstzspanToStbox(cb, s));

        public static IntPtr CbufferTimestamptzToStbox(IntPtr cb, long t)
            => SafeExecution<IntPtr>(() => Native.CbufferTimestamptzToStbox(cb, t));

        public static double DistanceCbufferCbuffer(IntPtr cb1, IntPtr cb2)
            => SafeExecution<double>(() => Native.DistanceCbufferCbuffer(cb1, cb2));

        public static double DistanceCbufferGeo(IntPtr cb, IntPtr gs)
            => SafeExecution<double>(() => Native.DistanceCbufferGeo(cb, gs));

        public static double DistanceCbufferStbox(IntPtr cb, IntPtr bbox)
            => SafeExecution<double>(() => Native.DistanceCbufferStbox(cb, bbox));

        public static int CbufferCmp(IntPtr cb1, IntPtr cb2)
            => SafeExecution<int>(() => Native.CbufferCmp(cb1, cb2));

        public static bool CbufferEq(IntPtr cb1, IntPtr cb2)
            => SafeExecution<bool>(() => Native.CbufferEq(cb1, cb2));

        public static bool CbufferGe(IntPtr cb1, IntPtr cb2)
            => SafeExecution<bool>(() => Native.CbufferGe(cb1, cb2));

        public static bool CbufferGt(IntPtr cb1, IntPtr cb2)
            => SafeExecution<bool>(() => Native.CbufferGt(cb1, cb2));

        public static bool CbufferLe(IntPtr cb1, IntPtr cb2)
            => SafeExecution<bool>(() => Native.CbufferLe(cb1, cb2));

        public static bool CbufferLt(IntPtr cb1, IntPtr cb2)
            => SafeExecution<bool>(() => Native.CbufferLt(cb1, cb2));

        public static bool CbufferNe(IntPtr cb1, IntPtr cb2)
            => SafeExecution<bool>(() => Native.CbufferNe(cb1, cb2));

        public static IntPtr CbuffersetIn(string str)
            => SafeExecution<IntPtr>(() => Native.CbuffersetIn(str));

        public static IntPtr CbuffersetMake(IntPtr values, int count)
            => SafeExecution<IntPtr>(() => Native.CbuffersetMake(values, count));

        public static IntPtr CbufferToSet(IntPtr cb)
            => SafeExecution<IntPtr>(() => Native.CbufferToSet(cb));

        public static IntPtr CbuffersetEndValue(IntPtr s)
            => SafeExecution<IntPtr>(() => Native.CbuffersetEndValue(s));

        public static IntPtr CbuffersetStartValue(IntPtr s)
            => SafeExecution<IntPtr>(() => Native.CbuffersetStartValue(s));

        public static bool CbuffersetValueN(IntPtr s, int n, IntPtr result)
            => SafeExecution<bool>(() => Native.CbuffersetValueN(s, n, result));

        public static IntPtr[] CbuffersetValues(IntPtr s)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.CbuffersetValues(s, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = Marshal.ReadIntPtr(_p, _i * IntPtr.Size); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr CbufferUnionTransfn(IntPtr state, IntPtr cb)
            => SafeExecution<IntPtr>(() => Native.CbufferUnionTransfn(state, cb));

        public static bool ContainedCbufferSet(IntPtr cb, IntPtr s)
            => SafeExecution<bool>(() => Native.ContainedCbufferSet(cb, s));

        public static bool ContainsSetCbuffer(IntPtr s, IntPtr cb)
            => SafeExecution<bool>(() => Native.ContainsSetCbuffer(s, cb));

        public static IntPtr IntersectionCbufferSet(IntPtr cb, IntPtr s)
            => SafeExecution<IntPtr>(() => Native.IntersectionCbufferSet(cb, s));

        public static IntPtr IntersectionSetCbuffer(IntPtr s, IntPtr cb)
            => SafeExecution<IntPtr>(() => Native.IntersectionSetCbuffer(s, cb));

        public static IntPtr MinusCbufferSet(IntPtr cb, IntPtr s)
            => SafeExecution<IntPtr>(() => Native.MinusCbufferSet(cb, s));

        public static IntPtr MinusSetCbuffer(IntPtr s, IntPtr cb)
            => SafeExecution<IntPtr>(() => Native.MinusSetCbuffer(s, cb));

        public static IntPtr UnionCbufferSet(IntPtr cb, IntPtr s)
            => SafeExecution<IntPtr>(() => Native.UnionCbufferSet(cb, s));

        public static IntPtr UnionSetCbuffer(IntPtr s, IntPtr cb)
            => SafeExecution<IntPtr>(() => Native.UnionSetCbuffer(s, cb));

        public static double DistanceSetCbuffer(IntPtr s, IntPtr cb)
            => SafeExecution<double>(() => Native.DistanceSetCbuffer(s, cb));

        public static double DistanceCbuffersetCbufferset(IntPtr s1, IntPtr s2)
            => SafeExecution<double>(() => Native.DistanceCbuffersetCbufferset(s1, s2));

        public static IntPtr TcbufferIn(string str)
            => SafeExecution<IntPtr>(() => Native.TcbufferIn(str));

        public static IntPtr TcbufferFromMfjson(string mfjson)
            => SafeExecution<IntPtr>(() => Native.TcbufferFromMfjson(mfjson));

        public static IntPtr TcbufferinstMake(IntPtr cb, long t)
            => SafeExecution<IntPtr>(() => Native.TcbufferinstMake(cb, t));

        public static IntPtr TcbufferMake(IntPtr tpoint, IntPtr tfloat)
            => SafeExecution<IntPtr>(() => Native.TcbufferMake(tpoint, tfloat));

        public static IntPtr TcbufferFromBaseTemp(IntPtr cb, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TcbufferFromBaseTemp(cb, temp));

        public static IntPtr TcbufferseqFromBaseTstzset(IntPtr cb, IntPtr s)
            => SafeExecution<IntPtr>(() => Native.TcbufferseqFromBaseTstzset(cb, s));

        public static IntPtr TcbufferseqFromBaseTstzspan(IntPtr cb, IntPtr s, int interp)
            => SafeExecution<IntPtr>(() => Native.TcbufferseqFromBaseTstzspan(cb, s, interp));

        public static IntPtr TcbufferseqsetFromBaseTstzspanset(IntPtr cb, IntPtr ss, int interp)
            => SafeExecution<IntPtr>(() => Native.TcbufferseqsetFromBaseTstzspanset(cb, ss, interp));

        public static IntPtr TcbufferEndValue(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TcbufferEndValue(temp));

        public static IntPtr TcbufferPoints(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TcbufferPoints(temp));

        public static IntPtr TcbufferRadius(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TcbufferRadius(temp));

        public static double TcbufferSpaceTimeVolume(IntPtr temp)
            => SafeExecution<double>(() => Native.TcbufferSpaceTimeVolume(temp));

        public static IntPtr TcbufferTraversedArea(IntPtr temp, bool unary_union)
            => SafeExecution<IntPtr>(() => Native.TcbufferTraversedArea(temp, unary_union));

        public static IntPtr TcbufferConvexHull(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TcbufferConvexHull(temp));

        public static IntPtr TcbufferStartValue(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TcbufferStartValue(temp));

        public static IntPtr TcbufferValue(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TcbufferValue(temp));

        public static bool TcbufferValueAtTimestamptz(IntPtr temp, long t, bool strict, IntPtr value)
            => SafeExecution<bool>(() => Native.TcbufferValueAtTimestamptz(temp, t, strict, value));

        public static bool TcbufferValueN(IntPtr temp, int n, IntPtr result)
            => SafeExecution<bool>(() => Native.TcbufferValueN(temp, n, result));

        public static IntPtr[] TcbufferValues(IntPtr temp)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TcbufferValues(temp, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = Marshal.ReadIntPtr(_p, _i * IntPtr.Size); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static (IntPtr[], IntPtr[]) TcbufferUnnest(IntPtr temp)
        {
            IntPtr _out_values = Marshal.AllocHGlobal(IntPtr.Size);
            IntPtr _count_count = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _resultPtr = SafeExecution<IntPtr>(() => Native.TcbufferUnnest(temp, _out_values, _count_count));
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

        public static IntPtr TcbufferToTfloat(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TcbufferToTfloat(temp));

        public static IntPtr TcbufferToGeomeas(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TcbufferToGeomeas(temp));

        public static IntPtr TcbufferToTgeompoint(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TcbufferToTgeompoint(temp));

        public static IntPtr TcbufferToTgeogpoint(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TcbufferToTgeogpoint(temp));

        public static IntPtr TgeometryToTcbuffer(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TgeometryToTcbuffer(temp));

        public static IntPtr TcbufferExpand(IntPtr temp, double dist)
            => SafeExecution<IntPtr>(() => Native.TcbufferExpand(temp, dist));

        public static IntPtr TcbufferRotate(IntPtr temp, double angle, double x0, double y0)
            => SafeExecution<IntPtr>(() => Native.TcbufferRotate(temp, angle, x0, y0));

        public static IntPtr TcbufferRotateZ(IntPtr temp, double angle)
            => SafeExecution<IntPtr>(() => Native.TcbufferRotateZ(temp, angle));

        public static IntPtr TcbufferTranslate(IntPtr temp, double deltax, double deltay)
            => SafeExecution<IntPtr>(() => Native.TcbufferTranslate(temp, deltax, deltay));

        public static IntPtr TcbufferAtCbuffer(IntPtr temp, IntPtr cb)
            => SafeExecution<IntPtr>(() => Native.TcbufferAtCbuffer(temp, cb));

        public static IntPtr TcbufferAtGeom(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TcbufferAtGeom(temp, gs));

        public static IntPtr TcbufferAtStbox(IntPtr temp, IntPtr bbox, bool border_inc)
            => SafeExecution<IntPtr>(() => Native.TcbufferAtStbox(temp, bbox, border_inc));

        public static IntPtr TcbufferMinusCbuffer(IntPtr temp, IntPtr cb)
            => SafeExecution<IntPtr>(() => Native.TcbufferMinusCbuffer(temp, cb));

        public static IntPtr TcbufferMinusGeom(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TcbufferMinusGeom(temp, gs));

        public static IntPtr TcbufferMinusStbox(IntPtr temp, IntPtr bbox, bool border_inc)
            => SafeExecution<IntPtr>(() => Native.TcbufferMinusStbox(temp, bbox, border_inc));

        public static IntPtr TdistanceTcbufferCbuffer(IntPtr temp, IntPtr cb)
            => SafeExecution<IntPtr>(() => Native.TdistanceTcbufferCbuffer(temp, cb));

        public static IntPtr TdistanceTcbufferGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TdistanceTcbufferGeo(temp, gs));

        public static IntPtr TdistanceTcbufferTcbuffer(IntPtr temp1, IntPtr temp2)
            => SafeExecution<IntPtr>(() => Native.TdistanceTcbufferTcbuffer(temp1, temp2));

        public static double NadTcbufferCbuffer(IntPtr temp, IntPtr cb)
            => SafeExecution<double>(() => Native.NadTcbufferCbuffer(temp, cb));

        public static double NadTcbufferGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<double>(() => Native.NadTcbufferGeo(temp, gs));

        public static double NadTcbufferStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<double>(() => Native.NadTcbufferStbox(temp, bbox));

        public static double NadTcbufferTcbuffer(IntPtr temp1, IntPtr temp2)
            => SafeExecution<double>(() => Native.NadTcbufferTcbuffer(temp1, temp2));

        public static double MindistanceTcbufferTcbuffer(IntPtr temp1, IntPtr temp2, double threshold)
            => SafeExecution<double>(() => Native.MindistanceTcbufferTcbuffer(temp1, temp2, threshold));

        public static double MindistanceTcbufferarrTcbufferarr(IntPtr arr1, int count1, IntPtr arr2, int count2)
            => SafeExecution<double>(() => Native.MindistanceTcbufferarrTcbufferarr(arr1, count1, arr2, count2));

        public static IntPtr NaiTcbufferCbuffer(IntPtr temp, IntPtr cb)
            => SafeExecution<IntPtr>(() => Native.NaiTcbufferCbuffer(temp, cb));

        public static IntPtr NaiTcbufferGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.NaiTcbufferGeo(temp, gs));

        public static IntPtr NaiTcbufferTcbuffer(IntPtr temp1, IntPtr temp2)
            => SafeExecution<IntPtr>(() => Native.NaiTcbufferTcbuffer(temp1, temp2));

        public static IntPtr ShortestlineTcbufferCbuffer(IntPtr temp, IntPtr cb)
            => SafeExecution<IntPtr>(() => Native.ShortestlineTcbufferCbuffer(temp, cb));

        public static IntPtr ShortestlineTcbufferGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.ShortestlineTcbufferGeo(temp, gs));

        public static IntPtr ShortestlineTcbufferTcbuffer(IntPtr temp1, IntPtr temp2)
            => SafeExecution<IntPtr>(() => Native.ShortestlineTcbufferTcbuffer(temp1, temp2));

        public static int AlwaysEqCbufferTcbuffer(IntPtr cb, IntPtr temp)
            => SafeExecution<int>(() => Native.AlwaysEqCbufferTcbuffer(cb, temp));

        public static int AlwaysEqTcbufferCbuffer(IntPtr temp, IntPtr cb)
            => SafeExecution<int>(() => Native.AlwaysEqTcbufferCbuffer(temp, cb));

        public static int AlwaysEqTcbufferTcbuffer(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.AlwaysEqTcbufferTcbuffer(temp1, temp2));

        public static int AlwaysNeCbufferTcbuffer(IntPtr cb, IntPtr temp)
            => SafeExecution<int>(() => Native.AlwaysNeCbufferTcbuffer(cb, temp));

        public static int AlwaysNeTcbufferCbuffer(IntPtr temp, IntPtr cb)
            => SafeExecution<int>(() => Native.AlwaysNeTcbufferCbuffer(temp, cb));

        public static int AlwaysNeTcbufferTcbuffer(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.AlwaysNeTcbufferTcbuffer(temp1, temp2));

        public static int AlwaysOverlapsStboxTcbuffer(IntPtr bbox, IntPtr temp)
            => SafeExecution<int>(() => Native.AlwaysOverlapsStboxTcbuffer(bbox, temp));

        public static int AlwaysOverlapsTcbufferStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<int>(() => Native.AlwaysOverlapsTcbufferStbox(temp, bbox));

        public static int AlwaysOverlapsTcbufferTcbuffer(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.AlwaysOverlapsTcbufferTcbuffer(temp1, temp2));

        public static int EverEqCbufferTcbuffer(IntPtr cb, IntPtr temp)
            => SafeExecution<int>(() => Native.EverEqCbufferTcbuffer(cb, temp));

        public static int EverEqTcbufferCbuffer(IntPtr temp, IntPtr cb)
            => SafeExecution<int>(() => Native.EverEqTcbufferCbuffer(temp, cb));

        public static int EverEqTcbufferTcbuffer(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.EverEqTcbufferTcbuffer(temp1, temp2));

        public static int EverNeCbufferTcbuffer(IntPtr cb, IntPtr temp)
            => SafeExecution<int>(() => Native.EverNeCbufferTcbuffer(cb, temp));

        public static int EverNeTcbufferCbuffer(IntPtr temp, IntPtr cb)
            => SafeExecution<int>(() => Native.EverNeTcbufferCbuffer(temp, cb));

        public static int EverNeTcbufferTcbuffer(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.EverNeTcbufferTcbuffer(temp1, temp2));

        public static int EverOverlapsStboxTcbuffer(IntPtr bbox, IntPtr temp)
            => SafeExecution<int>(() => Native.EverOverlapsStboxTcbuffer(bbox, temp));

        public static int EverOverlapsTcbufferStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<int>(() => Native.EverOverlapsTcbufferStbox(temp, bbox));

        public static int EverOverlapsTcbufferTcbuffer(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.EverOverlapsTcbufferTcbuffer(temp1, temp2));

        public static IntPtr TeqCbufferTcbuffer(IntPtr cb, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TeqCbufferTcbuffer(cb, temp));

        public static IntPtr TeqTcbufferCbuffer(IntPtr temp, IntPtr cb)
            => SafeExecution<IntPtr>(() => Native.TeqTcbufferCbuffer(temp, cb));

        public static IntPtr TneCbufferTcbuffer(IntPtr cb, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TneCbufferTcbuffer(cb, temp));

        public static IntPtr TneTcbufferCbuffer(IntPtr temp, IntPtr cb)
            => SafeExecution<IntPtr>(() => Native.TneTcbufferCbuffer(temp, cb));

        public static int AcontainsCbufferTcbuffer(IntPtr cb, IntPtr temp)
            => SafeExecution<int>(() => Native.AcontainsCbufferTcbuffer(cb, temp));

        public static int AcontainsGeoTcbuffer(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.AcontainsGeoTcbuffer(gs, temp));

        public static int AcontainsTcbufferCbuffer(IntPtr temp, IntPtr cb)
            => SafeExecution<int>(() => Native.AcontainsTcbufferCbuffer(temp, cb));

        public static int AcontainsTcbufferGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.AcontainsTcbufferGeo(temp, gs));

        public static int AcontainsTcbufferTcbuffer(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.AcontainsTcbufferTcbuffer(temp1, temp2));

        public static int AcoversCbufferTcbuffer(IntPtr cb, IntPtr temp)
            => SafeExecution<int>(() => Native.AcoversCbufferTcbuffer(cb, temp));

        public static int AcoversGeoTcbuffer(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.AcoversGeoTcbuffer(gs, temp));

        public static int AcoversTcbufferCbuffer(IntPtr temp, IntPtr cb)
            => SafeExecution<int>(() => Native.AcoversTcbufferCbuffer(temp, cb));

        public static int AcoversTcbufferGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.AcoversTcbufferGeo(temp, gs));

        public static int AcoversTcbufferTcbuffer(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.AcoversTcbufferTcbuffer(temp1, temp2));

        public static int AdisjointCbufferTcbuffer(IntPtr cb, IntPtr temp)
            => SafeExecution<int>(() => Native.AdisjointCbufferTcbuffer(cb, temp));

        public static int AdisjointGeoTcbuffer(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.AdisjointGeoTcbuffer(gs, temp));

        public static int AdisjointTcbufferGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.AdisjointTcbufferGeo(temp, gs));

        public static int AdisjointTcbufferCbuffer(IntPtr temp, IntPtr cb)
            => SafeExecution<int>(() => Native.AdisjointTcbufferCbuffer(temp, cb));

        public static int AdisjointTcbufferTcbuffer(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.AdisjointTcbufferTcbuffer(temp1, temp2));

        public static int AdwithinCbufferTcbuffer(IntPtr cb, IntPtr temp, double dist)
            => SafeExecution<int>(() => Native.AdwithinCbufferTcbuffer(cb, temp, dist));

        public static int AdwithinGeoTcbuffer(IntPtr gs, IntPtr temp, double dist)
            => SafeExecution<int>(() => Native.AdwithinGeoTcbuffer(gs, temp, dist));

        public static int AdwithinTcbufferGeo(IntPtr temp, IntPtr gs, double dist)
            => SafeExecution<int>(() => Native.AdwithinTcbufferGeo(temp, gs, dist));

        public static int AdwithinTcbufferCbuffer(IntPtr temp, IntPtr cb, double dist)
            => SafeExecution<int>(() => Native.AdwithinTcbufferCbuffer(temp, cb, dist));

        public static int AdwithinTcbufferTcbuffer(IntPtr temp1, IntPtr temp2, double dist)
            => SafeExecution<int>(() => Native.AdwithinTcbufferTcbuffer(temp1, temp2, dist));

        public static int AintersectsCbufferTcbuffer(IntPtr cb, IntPtr temp)
            => SafeExecution<int>(() => Native.AintersectsCbufferTcbuffer(cb, temp));

        public static int AintersectsGeoTcbuffer(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.AintersectsGeoTcbuffer(gs, temp));

        public static int AintersectsTcbufferGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.AintersectsTcbufferGeo(temp, gs));

        public static int AintersectsTcbufferCbuffer(IntPtr temp, IntPtr cb)
            => SafeExecution<int>(() => Native.AintersectsTcbufferCbuffer(temp, cb));

        public static int AintersectsTcbufferTcbuffer(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.AintersectsTcbufferTcbuffer(temp1, temp2));

        public static int AtouchesCbufferTcbuffer(IntPtr cb, IntPtr temp)
            => SafeExecution<int>(() => Native.AtouchesCbufferTcbuffer(cb, temp));

        public static int AtouchesGeoTcbuffer(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.AtouchesGeoTcbuffer(gs, temp));

        public static int AtouchesTcbufferGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.AtouchesTcbufferGeo(temp, gs));

        public static int AtouchesTcbufferCbuffer(IntPtr temp, IntPtr cb)
            => SafeExecution<int>(() => Native.AtouchesTcbufferCbuffer(temp, cb));

        public static int AtouchesTcbufferTcbuffer(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.AtouchesTcbufferTcbuffer(temp1, temp2));

        public static int EcontainsCbufferTcbuffer(IntPtr cb, IntPtr temp)
            => SafeExecution<int>(() => Native.EcontainsCbufferTcbuffer(cb, temp));

        public static int EcontainsGeoTcbuffer(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.EcontainsGeoTcbuffer(gs, temp));

        public static int EcontainsTcbufferCbuffer(IntPtr temp, IntPtr cb)
            => SafeExecution<int>(() => Native.EcontainsTcbufferCbuffer(temp, cb));

        public static int EcontainsTcbufferGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.EcontainsTcbufferGeo(temp, gs));

        public static int EcontainsTcbufferTcbuffer(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.EcontainsTcbufferTcbuffer(temp1, temp2));

        public static int EcoversCbufferTcbuffer(IntPtr cb, IntPtr temp)
            => SafeExecution<int>(() => Native.EcoversCbufferTcbuffer(cb, temp));

        public static int EcoversGeoTcbuffer(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.EcoversGeoTcbuffer(gs, temp));

        public static int EcoversTcbufferCbuffer(IntPtr temp, IntPtr cb)
            => SafeExecution<int>(() => Native.EcoversTcbufferCbuffer(temp, cb));

        public static int EcoversTcbufferGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.EcoversTcbufferGeo(temp, gs));

        public static int EcoversTcbufferTcbuffer(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.EcoversTcbufferTcbuffer(temp1, temp2));

        public static int EdisjointCbufferTcbuffer(IntPtr cb, IntPtr temp)
            => SafeExecution<int>(() => Native.EdisjointCbufferTcbuffer(cb, temp));

        public static int EdisjointGeoTcbuffer(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.EdisjointGeoTcbuffer(gs, temp));

        public static int EdisjointTcbufferGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.EdisjointTcbufferGeo(temp, gs));

        public static int EdisjointTcbufferCbuffer(IntPtr temp, IntPtr cb)
            => SafeExecution<int>(() => Native.EdisjointTcbufferCbuffer(temp, cb));

        public static int EdisjointTcbufferTcbuffer(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.EdisjointTcbufferTcbuffer(temp1, temp2));

        public static int EdwithinCbufferTcbuffer(IntPtr cb, IntPtr temp, double dist)
            => SafeExecution<int>(() => Native.EdwithinCbufferTcbuffer(cb, temp, dist));

        public static int EdwithinGeoTcbuffer(IntPtr gs, IntPtr temp, double dist)
            => SafeExecution<int>(() => Native.EdwithinGeoTcbuffer(gs, temp, dist));

        public static int EdwithinTcbufferGeo(IntPtr temp, IntPtr gs, double dist)
            => SafeExecution<int>(() => Native.EdwithinTcbufferGeo(temp, gs, dist));

        public static int EdwithinTcbufferCbuffer(IntPtr temp, IntPtr cb, double dist)
            => SafeExecution<int>(() => Native.EdwithinTcbufferCbuffer(temp, cb, dist));

        public static int EdwithinTcbufferTcbuffer(IntPtr temp1, IntPtr temp2, double dist)
            => SafeExecution<int>(() => Native.EdwithinTcbufferTcbuffer(temp1, temp2, dist));

        public static int EintersectsCbufferTcbuffer(IntPtr cb, IntPtr temp)
            => SafeExecution<int>(() => Native.EintersectsCbufferTcbuffer(cb, temp));

        public static int EintersectsGeoTcbuffer(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.EintersectsGeoTcbuffer(gs, temp));

        public static int EintersectsTcbufferGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.EintersectsTcbufferGeo(temp, gs));

        public static int EintersectsTcbufferCbuffer(IntPtr temp, IntPtr cb)
            => SafeExecution<int>(() => Native.EintersectsTcbufferCbuffer(temp, cb));

        public static int EintersectsTcbufferTcbuffer(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.EintersectsTcbufferTcbuffer(temp1, temp2));

        public static int EtouchesCbufferTcbuffer(IntPtr cb, IntPtr temp)
            => SafeExecution<int>(() => Native.EtouchesCbufferTcbuffer(cb, temp));

        public static int EtouchesGeoTcbuffer(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.EtouchesGeoTcbuffer(gs, temp));

        public static int EtouchesTcbufferGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.EtouchesTcbufferGeo(temp, gs));

        public static int EtouchesTcbufferCbuffer(IntPtr temp, IntPtr cb)
            => SafeExecution<int>(() => Native.EtouchesTcbufferCbuffer(temp, cb));

        public static int EtouchesTcbufferTcbuffer(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.EtouchesTcbufferTcbuffer(temp1, temp2));

        public static IntPtr TcontainsCbufferTcbuffer(IntPtr cb, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TcontainsCbufferTcbuffer(cb, temp));

        public static IntPtr TcontainsGeoTcbuffer(IntPtr gs, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TcontainsGeoTcbuffer(gs, temp));

        public static IntPtr TcontainsTcbufferGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TcontainsTcbufferGeo(temp, gs));

        public static IntPtr TcontainsTcbufferCbuffer(IntPtr temp, IntPtr cb)
            => SafeExecution<IntPtr>(() => Native.TcontainsTcbufferCbuffer(temp, cb));

        public static IntPtr TcontainsTcbufferTcbuffer(IntPtr temp1, IntPtr temp2)
            => SafeExecution<IntPtr>(() => Native.TcontainsTcbufferTcbuffer(temp1, temp2));

        public static IntPtr TcoversCbufferTcbuffer(IntPtr cb, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TcoversCbufferTcbuffer(cb, temp));

        public static IntPtr TcoversGeoTcbuffer(IntPtr gs, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TcoversGeoTcbuffer(gs, temp));

        public static IntPtr TcoversTcbufferGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TcoversTcbufferGeo(temp, gs));

        public static IntPtr TcoversTcbufferCbuffer(IntPtr temp, IntPtr cb)
            => SafeExecution<IntPtr>(() => Native.TcoversTcbufferCbuffer(temp, cb));

        public static IntPtr TcoversTcbufferTcbuffer(IntPtr temp1, IntPtr temp2)
            => SafeExecution<IntPtr>(() => Native.TcoversTcbufferTcbuffer(temp1, temp2));

        public static IntPtr TdwithinCbufferTcbuffer(IntPtr cb, IntPtr temp, double dist)
            => SafeExecution<IntPtr>(() => Native.TdwithinCbufferTcbuffer(cb, temp, dist));

        public static IntPtr TdwithinGeoTcbuffer(IntPtr gs, IntPtr temp, double dist)
            => SafeExecution<IntPtr>(() => Native.TdwithinGeoTcbuffer(gs, temp, dist));

        public static IntPtr TdwithinTcbufferGeo(IntPtr temp, IntPtr gs, double dist)
            => SafeExecution<IntPtr>(() => Native.TdwithinTcbufferGeo(temp, gs, dist));

        public static IntPtr TdwithinTcbufferCbuffer(IntPtr temp, IntPtr cb, double dist)
            => SafeExecution<IntPtr>(() => Native.TdwithinTcbufferCbuffer(temp, cb, dist));

        public static IntPtr TdwithinTcbufferTcbuffer(IntPtr temp1, IntPtr temp2, double dist)
            => SafeExecution<IntPtr>(() => Native.TdwithinTcbufferTcbuffer(temp1, temp2, dist));

        public static IntPtr TdisjointCbufferTcbuffer(IntPtr cb, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TdisjointCbufferTcbuffer(cb, temp));

        public static IntPtr TdisjointGeoTcbuffer(IntPtr gs, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TdisjointGeoTcbuffer(gs, temp));

        public static IntPtr TdisjointTcbufferGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TdisjointTcbufferGeo(temp, gs));

        public static IntPtr TdisjointTcbufferCbuffer(IntPtr temp, IntPtr cb)
            => SafeExecution<IntPtr>(() => Native.TdisjointTcbufferCbuffer(temp, cb));

        public static IntPtr TdisjointTcbufferTcbuffer(IntPtr temp1, IntPtr temp2)
            => SafeExecution<IntPtr>(() => Native.TdisjointTcbufferTcbuffer(temp1, temp2));

        public static IntPtr TintersectsCbufferTcbuffer(IntPtr cb, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TintersectsCbufferTcbuffer(cb, temp));

        public static IntPtr TintersectsGeoTcbuffer(IntPtr gs, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TintersectsGeoTcbuffer(gs, temp));

        public static IntPtr TintersectsTcbufferGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TintersectsTcbufferGeo(temp, gs));

        public static IntPtr TintersectsTcbufferCbuffer(IntPtr temp, IntPtr cb)
            => SafeExecution<IntPtr>(() => Native.TintersectsTcbufferCbuffer(temp, cb));

        public static IntPtr TintersectsTcbufferTcbuffer(IntPtr temp1, IntPtr temp2)
            => SafeExecution<IntPtr>(() => Native.TintersectsTcbufferTcbuffer(temp1, temp2));

        public static IntPtr TtouchesGeoTcbuffer(IntPtr gs, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TtouchesGeoTcbuffer(gs, temp));

        public static IntPtr TtouchesTcbufferGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TtouchesTcbufferGeo(temp, gs));

        public static IntPtr TtouchesCbufferTcbuffer(IntPtr cb, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TtouchesCbufferTcbuffer(cb, temp));

        public static IntPtr TtouchesTcbufferCbuffer(IntPtr temp, IntPtr cb)
            => SafeExecution<IntPtr>(() => Native.TtouchesTcbufferCbuffer(temp, cb));

        public static IntPtr TtouchesTcbufferTcbuffer(IntPtr temp1, IntPtr temp2)
            => SafeExecution<IntPtr>(() => Native.TtouchesTcbufferTcbuffer(temp1, temp2));

    }
}
