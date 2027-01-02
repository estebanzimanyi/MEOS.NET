#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Structures;

namespace MEOS.NET.Functions
{
    /// <summary>The MEOS functions <c>meos_npoint.h</c> declares.</summary>
    public static partial class Meos
    {
        public static IntPtr NpointAsEwkb(IntPtr np, byte variant, IntPtr size_out)
            => SafeExecution<IntPtr>(() => Native.NpointAsEwkb(np, variant, size_out));

        public static string NpointAsEwkt(IntPtr np, int maxdd)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.NpointAsEwkt(np, maxdd, out _size));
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

        public static string NpointAsHexewkb(IntPtr np, byte variant)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.NpointAsHexewkb(np, variant, out _size));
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

        public static string NpointAsHexwkb(IntPtr np, byte variant)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.NpointAsHexwkb(np, variant, out _size));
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

        public static string NpointAsText(IntPtr np, int maxdd)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.NpointAsText(np, maxdd, out _size));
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

        public static byte[] NpointarrAsEwkt(IntPtr nparr, int count, int maxdd)
        {
            IntPtr _p = SafeExecution<IntPtr>(() => Native.NpointarrAsEwkt(nparr, count, maxdd));
            int _n = count;
            byte[] _out = new byte[_n];
            Marshal.Copy(_p, _out, 0, _n);
            return _out;
        }

        public static byte[] NpointarrAsText(IntPtr nparr, int count, int maxdd)
        {
            IntPtr _p = SafeExecution<IntPtr>(() => Native.NpointarrAsText(nparr, count, maxdd));
            int _n = count;
            byte[] _out = new byte[_n];
            Marshal.Copy(_p, _out, 0, _n);
            return _out;
        }

        public static IntPtr NpointAsWkb(IntPtr np, byte variant, IntPtr size_out)
            => SafeExecution<IntPtr>(() => Native.NpointAsWkb(np, variant, size_out));

        public static IntPtr NpointFromHexwkb(string hexwkb)
            => SafeExecution<IntPtr>(() => Native.NpointFromHexwkb(hexwkb));

        public static IntPtr NpointFromWkb(IntPtr wkb, ulong size)
            => SafeExecution<IntPtr>(() => Native.NpointFromWkb(wkb, size));

        public static IntPtr NpointIn(string str)
            => SafeExecution<IntPtr>(() => Native.NpointIn(str));

        public static string NpointOut(IntPtr np, int maxdd)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.NpointOut(np, maxdd, out _size));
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

        public static string NsegmentAsHexewkb(IntPtr ns, byte variant)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.NsegmentAsHexewkb(ns, variant, out _size));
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

        public static string NsegmentAsHexwkb(IntPtr ns, byte variant)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.NsegmentAsHexwkb(ns, variant, out _size));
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

        public static IntPtr NsegmentAsWkb(IntPtr ns, byte variant, IntPtr size_out)
            => SafeExecution<IntPtr>(() => Native.NsegmentAsWkb(ns, variant, size_out));

        public static IntPtr NsegmentFromHexwkb(string hexwkb)
            => SafeExecution<IntPtr>(() => Native.NsegmentFromHexwkb(hexwkb));

        public static IntPtr NsegmentFromWkb(IntPtr wkb, ulong size)
            => SafeExecution<IntPtr>(() => Native.NsegmentFromWkb(wkb, size));

        public static IntPtr NsegmentIn(string str)
            => SafeExecution<IntPtr>(() => Native.NsegmentIn(str));

        public static string NsegmentOut(IntPtr ns, int maxdd)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.NsegmentOut(ns, maxdd, out _size));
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

        public static IntPtr NsegmentAsEwkb(IntPtr ns, byte variant, IntPtr size_out)
            => SafeExecution<IntPtr>(() => Native.NsegmentAsEwkb(ns, variant, size_out));

        public static string NsegmentAsEwkt(IntPtr ns, int maxdd)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.NsegmentAsEwkt(ns, maxdd, out _size));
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

        public static string NsegmentAsText(IntPtr ns, int maxdd)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.NsegmentAsText(ns, maxdd, out _size));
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

        public static IntPtr NpointCopy(IntPtr np)
            => SafeExecution<IntPtr>(() => Native.NpointCopy(np));

        public static IntPtr NpointMake(long rid, double pos)
            => SafeExecution<IntPtr>(() => Native.NpointMake(rid, pos));

        public static IntPtr NsegmentCopy(IntPtr ns)
            => SafeExecution<IntPtr>(() => Native.NsegmentCopy(ns));

        public static IntPtr NsegmentMake(long rid, double pos1, double pos2)
            => SafeExecution<IntPtr>(() => Native.NsegmentMake(rid, pos1, pos2));

        public static IntPtr GeompointToNpoint(IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.GeompointToNpoint(gs));

        public static IntPtr GeompointToNpointTolerance(IntPtr gs, double tolerance)
            => SafeExecution<IntPtr>(() => Native.GeompointToNpointTolerance(gs, tolerance));

        public static IntPtr GeomToNsegment(IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.GeomToNsegment(gs));

        public static IntPtr NpointToGeompoint(IntPtr np)
            => SafeExecution<IntPtr>(() => Native.NpointToGeompoint(np));

        public static IntPtr NpointToGeog(IntPtr np)
            => SafeExecution<IntPtr>(() => Native.NpointToGeog(np));

        public static IntPtr NpointToNsegment(IntPtr np)
            => SafeExecution<IntPtr>(() => Native.NpointToNsegment(np));

        public static IntPtr NpointToStbox(IntPtr np)
            => SafeExecution<IntPtr>(() => Native.NpointToStbox(np));

        public static IntPtr NsegmentToGeom(IntPtr ns)
            => SafeExecution<IntPtr>(() => Native.NsegmentToGeom(ns));

        public static IntPtr NsegmentToGeog(IntPtr ns)
            => SafeExecution<IntPtr>(() => Native.NsegmentToGeog(ns));

        public static IntPtr NsegmentToStbox(IntPtr ns)
            => SafeExecution<IntPtr>(() => Native.NsegmentToStbox(ns));

        public static uint NpointHash(IntPtr np)
            => SafeExecution<uint>(() => Native.NpointHash(np));

        public static ulong NpointHashExtended(IntPtr np, ulong seed)
            => SafeExecution<ulong>(() => Native.NpointHashExtended(np, seed));

        public static double NpointPosition(IntPtr np)
            => SafeExecution<double>(() => Native.NpointPosition(np));

        public static long NpointRoute(IntPtr np)
            => SafeExecution<long>(() => Native.NpointRoute(np));

        public static double NsegmentEndPosition(IntPtr ns)
            => SafeExecution<double>(() => Native.NsegmentEndPosition(ns));

        public static long NsegmentRoute(IntPtr ns)
            => SafeExecution<long>(() => Native.NsegmentRoute(ns));

        public static double NsegmentStartPosition(IntPtr ns)
            => SafeExecution<double>(() => Native.NsegmentStartPosition(ns));

        public static bool RouteExists(long rid)
            => SafeExecution<bool>(() => Native.RouteExists(rid));

        public static IntPtr RouteGeom(long rid)
            => SafeExecution<IntPtr>(() => Native.RouteGeom(rid));

        public static double RouteLength(long rid)
            => SafeExecution<double>(() => Native.RouteLength(rid));

        public static IntPtr NpointRound(IntPtr np, int maxdd)
            => SafeExecution<IntPtr>(() => Native.NpointRound(np, maxdd));

        public static IntPtr NsegmentRound(IntPtr ns, int maxdd)
            => SafeExecution<IntPtr>(() => Native.NsegmentRound(ns, maxdd));

        public static int GetSridWays()
            => SafeExecution<int>(() => Native.GetSridWays());

        public static int NpointSrid(IntPtr np)
            => SafeExecution<int>(() => Native.NpointSrid(np));

        public static int NsegmentSrid(IntPtr ns)
            => SafeExecution<int>(() => Native.NsegmentSrid(ns));

        public static IntPtr NpointTimestamptzToStbox(IntPtr np, long t)
            => SafeExecution<IntPtr>(() => Native.NpointTimestamptzToStbox(np, t));

        public static IntPtr NpointTstzspanToStbox(IntPtr np, IntPtr s)
            => SafeExecution<IntPtr>(() => Native.NpointTstzspanToStbox(np, s));

        public static int NpointCmp(IntPtr np1, IntPtr np2)
            => SafeExecution<int>(() => Native.NpointCmp(np1, np2));

        public static bool NpointEq(IntPtr np1, IntPtr np2)
            => SafeExecution<bool>(() => Native.NpointEq(np1, np2));

        public static bool NpointGe(IntPtr np1, IntPtr np2)
            => SafeExecution<bool>(() => Native.NpointGe(np1, np2));

        public static bool NpointGt(IntPtr np1, IntPtr np2)
            => SafeExecution<bool>(() => Native.NpointGt(np1, np2));

        public static bool NpointLe(IntPtr np1, IntPtr np2)
            => SafeExecution<bool>(() => Native.NpointLe(np1, np2));

        public static bool NpointLt(IntPtr np1, IntPtr np2)
            => SafeExecution<bool>(() => Native.NpointLt(np1, np2));

        public static bool NpointNe(IntPtr np1, IntPtr np2)
            => SafeExecution<bool>(() => Native.NpointNe(np1, np2));

        public static int NsegmentCmp(IntPtr ns1, IntPtr ns2)
            => SafeExecution<int>(() => Native.NsegmentCmp(ns1, ns2));

        public static bool NsegmentEq(IntPtr ns1, IntPtr ns2)
            => SafeExecution<bool>(() => Native.NsegmentEq(ns1, ns2));

        public static bool NsegmentGe(IntPtr ns1, IntPtr ns2)
            => SafeExecution<bool>(() => Native.NsegmentGe(ns1, ns2));

        public static bool NsegmentGt(IntPtr ns1, IntPtr ns2)
            => SafeExecution<bool>(() => Native.NsegmentGt(ns1, ns2));

        public static uint NsegmentHash(IntPtr ns)
            => SafeExecution<uint>(() => Native.NsegmentHash(ns));

        public static ulong NsegmentHashExtended(IntPtr ns, ulong seed)
            => SafeExecution<ulong>(() => Native.NsegmentHashExtended(ns, seed));

        public static bool NsegmentLe(IntPtr ns1, IntPtr ns2)
            => SafeExecution<bool>(() => Native.NsegmentLe(ns1, ns2));

        public static bool NsegmentLt(IntPtr ns1, IntPtr ns2)
            => SafeExecution<bool>(() => Native.NsegmentLt(ns1, ns2));

        public static bool NsegmentNe(IntPtr ns1, IntPtr ns2)
            => SafeExecution<bool>(() => Native.NsegmentNe(ns1, ns2));

        public static IntPtr NsegmentSortkey(IntPtr ns, IntPtr size)
            => SafeExecution<IntPtr>(() => Native.NsegmentSortkey(ns, size));

        public static IntPtr NpointsetIn(string str)
            => SafeExecution<IntPtr>(() => Native.NpointsetIn(str));

        public static IntPtr NpointsetMake(IntPtr values, int count)
            => SafeExecution<IntPtr>(() => Native.NpointsetMake(values, count));

        public static IntPtr NpointToSet(IntPtr np)
            => SafeExecution<IntPtr>(() => Native.NpointToSet(np));

        public static IntPtr NpointsetEndValue(IntPtr s)
            => SafeExecution<IntPtr>(() => Native.NpointsetEndValue(s));

        public static IntPtr NpointsetRoutes(IntPtr s)
            => SafeExecution<IntPtr>(() => Native.NpointsetRoutes(s));

        public static IntPtr NpointsetStartValue(IntPtr s)
            => SafeExecution<IntPtr>(() => Native.NpointsetStartValue(s));

        public static bool NpointsetValueN(IntPtr s, int n, IntPtr result)
            => SafeExecution<bool>(() => Native.NpointsetValueN(s, n, result));

        public static IntPtr[] NpointsetValues(IntPtr s)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.NpointsetValues(s, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = Marshal.ReadIntPtr(_p, _i * IntPtr.Size); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static bool ContainedNpointSet(IntPtr np, IntPtr s)
            => SafeExecution<bool>(() => Native.ContainedNpointSet(np, s));

        public static bool ContainsSetNpoint(IntPtr s, IntPtr np)
            => SafeExecution<bool>(() => Native.ContainsSetNpoint(s, np));

        public static IntPtr IntersectionNpointSet(IntPtr np, IntPtr s)
            => SafeExecution<IntPtr>(() => Native.IntersectionNpointSet(np, s));

        public static IntPtr IntersectionSetNpoint(IntPtr s, IntPtr np)
            => SafeExecution<IntPtr>(() => Native.IntersectionSetNpoint(s, np));

        public static IntPtr MinusNpointSet(IntPtr np, IntPtr s)
            => SafeExecution<IntPtr>(() => Native.MinusNpointSet(np, s));

        public static IntPtr MinusSetNpoint(IntPtr s, IntPtr np)
            => SafeExecution<IntPtr>(() => Native.MinusSetNpoint(s, np));

        public static IntPtr NpointUnionTransfn(IntPtr state, IntPtr np)
            => SafeExecution<IntPtr>(() => Native.NpointUnionTransfn(state, np));

        public static IntPtr UnionNpointSet(IntPtr np, IntPtr s)
            => SafeExecution<IntPtr>(() => Native.UnionNpointSet(np, s));

        public static IntPtr UnionSetNpoint(IntPtr s, IntPtr np)
            => SafeExecution<IntPtr>(() => Native.UnionSetNpoint(s, np));

        public static double DistanceSetNpoint(IntPtr s, IntPtr np)
            => SafeExecution<double>(() => Native.DistanceSetNpoint(s, np));

        public static double DistanceNpointsetNpointset(IntPtr s1, IntPtr s2)
            => SafeExecution<double>(() => Native.DistanceNpointsetNpointset(s1, s2));

        public static IntPtr TnpointIn(string str)
            => SafeExecution<IntPtr>(() => Native.TnpointIn(str));

        public static IntPtr TnpointFromMfjson(string mfjson)
            => SafeExecution<IntPtr>(() => Native.TnpointFromMfjson(mfjson));

        public static IntPtr TnpointinstMake(IntPtr np, long t)
            => SafeExecution<IntPtr>(() => Native.TnpointinstMake(np, t));

        public static IntPtr TnpointFromBaseTemp(IntPtr np, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TnpointFromBaseTemp(np, temp));

        public static IntPtr TnpointseqFromBaseTstzset(IntPtr np, IntPtr s)
            => SafeExecution<IntPtr>(() => Native.TnpointseqFromBaseTstzset(np, s));

        public static IntPtr TnpointseqFromBaseTstzspan(IntPtr np, IntPtr s, int interp)
            => SafeExecution<IntPtr>(() => Native.TnpointseqFromBaseTstzspan(np, s, interp));

        public static IntPtr TnpointseqsetFromBaseTstzspanset(IntPtr np, IntPtr ss, int interp)
            => SafeExecution<IntPtr>(() => Native.TnpointseqsetFromBaseTstzspanset(np, ss, interp));

        public static IntPtr TgeompointToTnpoint(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TgeompointToTnpoint(temp));

        public static IntPtr TnpointToTgeompoint(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TnpointToTgeompoint(temp));

        public static IntPtr TnpointToTgeogpoint(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TnpointToTgeogpoint(temp));

        public static IntPtr TnpointCumulativeLength(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TnpointCumulativeLength(temp));

        public static IntPtr TnpointEndValue(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TnpointEndValue(temp));

        public static double TnpointLength(IntPtr temp)
            => SafeExecution<double>(() => Native.TnpointLength(temp));

        public static IntPtr[] TnpointPositions(IntPtr temp)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TnpointPositions(temp, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = Marshal.ReadIntPtr(_p, _i * IntPtr.Size); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static long TnpointRoute(IntPtr temp)
            => SafeExecution<long>(() => Native.TnpointRoute(temp));

        public static IntPtr TnpointRoutes(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TnpointRoutes(temp));

        public static IntPtr TnpointSpeed(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TnpointSpeed(temp));

        public static IntPtr TnpointStartValue(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TnpointStartValue(temp));

        public static IntPtr TnpointTrajectory(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TnpointTrajectory(temp));

        public static IntPtr TnpointValue(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TnpointValue(temp));

        public static bool TnpointValueAtTimestamptz(IntPtr temp, long t, bool strict, IntPtr value)
            => SafeExecution<bool>(() => Native.TnpointValueAtTimestamptz(temp, t, strict, value));

        public static bool TnpointValueN(IntPtr temp, int n, IntPtr result)
            => SafeExecution<bool>(() => Native.TnpointValueN(temp, n, result));

        public static IntPtr[] TnpointValues(IntPtr temp)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TnpointValues(temp, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = Marshal.ReadIntPtr(_p, _i * IntPtr.Size); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static (IntPtr[], IntPtr[]) TnpointUnnest(IntPtr temp)
        {
            IntPtr _out_values = Marshal.AllocHGlobal(IntPtr.Size);
            IntPtr _count_count = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _resultPtr = SafeExecution<IntPtr>(() => Native.TnpointUnnest(temp, _out_values, _count_count));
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

        public static IntPtr TnpointTwcentroid(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TnpointTwcentroid(temp));

        public static IntPtr TnpointAtGeom(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TnpointAtGeom(temp, gs));

        public static IntPtr TnpointAtNpoint(IntPtr temp, IntPtr np)
            => SafeExecution<IntPtr>(() => Native.TnpointAtNpoint(temp, np));

        public static IntPtr TnpointAtNpointset(IntPtr temp, IntPtr s)
            => SafeExecution<IntPtr>(() => Native.TnpointAtNpointset(temp, s));

        public static IntPtr TnpointAtStbox(IntPtr temp, IntPtr bbox, bool border_inc)
            => SafeExecution<IntPtr>(() => Native.TnpointAtStbox(temp, bbox, border_inc));

        public static IntPtr TnpointMinusGeom(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TnpointMinusGeom(temp, gs));

        public static IntPtr TnpointMinusNpoint(IntPtr temp, IntPtr np)
            => SafeExecution<IntPtr>(() => Native.TnpointMinusNpoint(temp, np));

        public static IntPtr TnpointMinusNpointset(IntPtr temp, IntPtr s)
            => SafeExecution<IntPtr>(() => Native.TnpointMinusNpointset(temp, s));

        public static IntPtr TnpointMinusStbox(IntPtr temp, IntPtr bbox, bool border_inc)
            => SafeExecution<IntPtr>(() => Native.TnpointMinusStbox(temp, bbox, border_inc));

        public static IntPtr TdistanceTnpointNpoint(IntPtr temp, IntPtr np)
            => SafeExecution<IntPtr>(() => Native.TdistanceTnpointNpoint(temp, np));

        public static IntPtr TdistanceTnpointGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TdistanceTnpointGeo(temp, gs));

        public static IntPtr TdistanceTnpointTnpoint(IntPtr temp1, IntPtr temp2)
            => SafeExecution<IntPtr>(() => Native.TdistanceTnpointTnpoint(temp1, temp2));

        public static double NadTnpointGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<double>(() => Native.NadTnpointGeo(temp, gs));

        public static double NadTnpointNpoint(IntPtr temp, IntPtr np)
            => SafeExecution<double>(() => Native.NadTnpointNpoint(temp, np));

        public static double NadTnpointStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<double>(() => Native.NadTnpointStbox(temp, bbox));

        public static double NadTnpointTnpoint(IntPtr temp1, IntPtr temp2)
            => SafeExecution<double>(() => Native.NadTnpointTnpoint(temp1, temp2));

        public static IntPtr NaiTnpointGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.NaiTnpointGeo(temp, gs));

        public static IntPtr NaiTnpointNpoint(IntPtr temp, IntPtr np)
            => SafeExecution<IntPtr>(() => Native.NaiTnpointNpoint(temp, np));

        public static IntPtr NaiTnpointTnpoint(IntPtr temp1, IntPtr temp2)
            => SafeExecution<IntPtr>(() => Native.NaiTnpointTnpoint(temp1, temp2));

        public static IntPtr ShortestlineTnpointGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.ShortestlineTnpointGeo(temp, gs));

        public static IntPtr ShortestlineTnpointNpoint(IntPtr temp, IntPtr np)
            => SafeExecution<IntPtr>(() => Native.ShortestlineTnpointNpoint(temp, np));

        public static IntPtr ShortestlineTnpointTnpoint(IntPtr temp1, IntPtr temp2)
            => SafeExecution<IntPtr>(() => Native.ShortestlineTnpointTnpoint(temp1, temp2));

        public static IntPtr TnpointTcentroidTransfn(IntPtr state, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TnpointTcentroidTransfn(state, temp));

        public static int AlwaysEqNpointTnpoint(IntPtr np, IntPtr temp)
            => SafeExecution<int>(() => Native.AlwaysEqNpointTnpoint(np, temp));

        public static int AlwaysEqTnpointNpoint(IntPtr temp, IntPtr np)
            => SafeExecution<int>(() => Native.AlwaysEqTnpointNpoint(temp, np));

        public static int AlwaysEqTnpointTnpoint(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.AlwaysEqTnpointTnpoint(temp1, temp2));

        public static int AlwaysNeNpointTnpoint(IntPtr np, IntPtr temp)
            => SafeExecution<int>(() => Native.AlwaysNeNpointTnpoint(np, temp));

        public static int AlwaysNeTnpointNpoint(IntPtr temp, IntPtr np)
            => SafeExecution<int>(() => Native.AlwaysNeTnpointNpoint(temp, np));

        public static int AlwaysNeTnpointTnpoint(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.AlwaysNeTnpointTnpoint(temp1, temp2));

        public static int AlwaysOverlapsStboxTnpoint(IntPtr bbox, IntPtr temp)
            => SafeExecution<int>(() => Native.AlwaysOverlapsStboxTnpoint(bbox, temp));

        public static int AlwaysOverlapsTnpointStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<int>(() => Native.AlwaysOverlapsTnpointStbox(temp, bbox));

        public static int AlwaysOverlapsTnpointTnpoint(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.AlwaysOverlapsTnpointTnpoint(temp1, temp2));

        public static int EverEqNpointTnpoint(IntPtr np, IntPtr temp)
            => SafeExecution<int>(() => Native.EverEqNpointTnpoint(np, temp));

        public static int EverEqTnpointNpoint(IntPtr temp, IntPtr np)
            => SafeExecution<int>(() => Native.EverEqTnpointNpoint(temp, np));

        public static int EverEqTnpointTnpoint(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.EverEqTnpointTnpoint(temp1, temp2));

        public static int EverNeNpointTnpoint(IntPtr np, IntPtr temp)
            => SafeExecution<int>(() => Native.EverNeNpointTnpoint(np, temp));

        public static int EverNeTnpointNpoint(IntPtr temp, IntPtr np)
            => SafeExecution<int>(() => Native.EverNeTnpointNpoint(temp, np));

        public static int EverNeTnpointTnpoint(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.EverNeTnpointTnpoint(temp1, temp2));

        public static int EverOverlapsStboxTnpoint(IntPtr bbox, IntPtr temp)
            => SafeExecution<int>(() => Native.EverOverlapsStboxTnpoint(bbox, temp));

        public static int EverOverlapsTnpointStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<int>(() => Native.EverOverlapsTnpointStbox(temp, bbox));

        public static int EverOverlapsTnpointTnpoint(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.EverOverlapsTnpointTnpoint(temp1, temp2));

        public static IntPtr TeqTnpointNpoint(IntPtr temp, IntPtr np)
            => SafeExecution<IntPtr>(() => Native.TeqTnpointNpoint(temp, np));

        public static IntPtr TneTnpointNpoint(IntPtr temp, IntPtr np)
            => SafeExecution<IntPtr>(() => Native.TneTnpointNpoint(temp, np));

        public static bool ContainedRidBigintTnpoint(long rid, IntPtr temp)
            => SafeExecution<bool>(() => Native.ContainedRidBigintTnpoint(rid, temp));

        public static bool ContainedRidBigintsetTnpoint(IntPtr s, IntPtr temp)
            => SafeExecution<bool>(() => Native.ContainedRidBigintsetTnpoint(s, temp));

        public static bool ContainedRidNpointTnpoint(IntPtr np, IntPtr temp)
            => SafeExecution<bool>(() => Native.ContainedRidNpointTnpoint(np, temp));

        public static bool ContainedRidTnpointBigintset(IntPtr temp, IntPtr s)
            => SafeExecution<bool>(() => Native.ContainedRidTnpointBigintset(temp, s));

        public static bool ContainedRidTnpointTnpoint(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.ContainedRidTnpointTnpoint(temp1, temp2));

        public static bool ContainsRidBigintsetTnpoint(IntPtr s, IntPtr temp)
            => SafeExecution<bool>(() => Native.ContainsRidBigintsetTnpoint(s, temp));

        public static bool ContainsRidTnpointBigint(IntPtr temp, long rid)
            => SafeExecution<bool>(() => Native.ContainsRidTnpointBigint(temp, rid));

        public static bool ContainsRidTnpointBigintset(IntPtr temp, IntPtr s)
            => SafeExecution<bool>(() => Native.ContainsRidTnpointBigintset(temp, s));

        public static bool ContainsRidTnpointNpoint(IntPtr temp, IntPtr np)
            => SafeExecution<bool>(() => Native.ContainsRidTnpointNpoint(temp, np));

        public static bool ContainsRidTnpointTnpoint(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.ContainsRidTnpointTnpoint(temp1, temp2));

        public static bool OverlapsRidBigintsetTnpoint(IntPtr s, IntPtr temp)
            => SafeExecution<bool>(() => Native.OverlapsRidBigintsetTnpoint(s, temp));

        public static bool OverlapsRidTnpointBigintset(IntPtr temp, IntPtr s)
            => SafeExecution<bool>(() => Native.OverlapsRidTnpointBigintset(temp, s));

        public static bool OverlapsRidTnpointTnpoint(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.OverlapsRidTnpointTnpoint(temp1, temp2));

        public static bool SameRidBigintTnpoint(long rid, IntPtr temp)
            => SafeExecution<bool>(() => Native.SameRidBigintTnpoint(rid, temp));

        public static bool SameRidBigintsetTnpoint(IntPtr s, IntPtr temp)
            => SafeExecution<bool>(() => Native.SameRidBigintsetTnpoint(s, temp));

        public static bool SameRidNpointTnpoint(IntPtr np, IntPtr temp)
            => SafeExecution<bool>(() => Native.SameRidNpointTnpoint(np, temp));

        public static bool SameRidTnpointBigint(IntPtr temp, long rid)
            => SafeExecution<bool>(() => Native.SameRidTnpointBigint(temp, rid));

        public static bool SameRidTnpointBigintset(IntPtr temp, IntPtr s)
            => SafeExecution<bool>(() => Native.SameRidTnpointBigintset(temp, s));

        public static bool SameRidTnpointNpoint(IntPtr temp, IntPtr np)
            => SafeExecution<bool>(() => Native.SameRidTnpointNpoint(temp, np));

        public static bool SameRidTnpointTnpoint(IntPtr temp1, IntPtr temp2)
            => SafeExecution<bool>(() => Native.SameRidTnpointTnpoint(temp1, temp2));

    }
}
