#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Structures;

namespace MEOS.NET.Functions
{
    /// <summary>The MEOS functions <c>meos_rgeo.h</c> declares.</summary>
    public static partial class Meos
    {
        public static IntPtr TrgeometryIn(string str)
            => SafeExecution<IntPtr>(() => Native.TrgeometryIn(str));

        public static IntPtr TrgeometryFromMfjson(string mfjson)
            => SafeExecution<IntPtr>(() => Native.TrgeometryFromMfjson(mfjson));

        public static string TrgeometryOut(IntPtr temp, int maxdd)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.TrgeometryOut(temp, maxdd, out _size));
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

        public static string TrgeometryAsText(IntPtr temp, int maxdd)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.TrgeometryAsText(temp, maxdd, out _size));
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

        public static string TrgeometryAsEwkt(IntPtr temp, int maxdd)
        {
            nuint _size = 0;
            IntPtr _p = SafeExecution<IntPtr>(() => Native.TrgeometryAsEwkt(temp, maxdd, out _size));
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

        public static IntPtr TrgeometryinstMake(IntPtr geom, IntPtr pose, long t)
            => SafeExecution<IntPtr>(() => Native.TrgeometryinstMake(geom, pose, t));

        public static IntPtr TrgeometryseqMake(IntPtr geom, IntPtr instants, int count, bool lower_inc, bool upper_inc, int interp, bool normalize)
            => SafeExecution<IntPtr>(() => Native.TrgeometryseqMake(geom, instants, count, lower_inc, upper_inc, interp, normalize));

        public static IntPtr TrgeometryseqsetMake(IntPtr geom, IntPtr sequences, int count, bool normalize)
            => SafeExecution<IntPtr>(() => Native.TrgeometryseqsetMake(geom, sequences, count, normalize));

        public static IntPtr TrgeometryseqsetMakeGaps(IntPtr geom, IntPtr instants, int count, int interp, IntPtr maxt, double maxdist)
            => SafeExecution<IntPtr>(() => Native.TrgeometryseqsetMakeGaps(geom, instants, count, interp, maxt, maxdist));

        public static IntPtr GeometryTposeToTrgeometry(IntPtr gs, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.GeometryTposeToTrgeometry(gs, temp));

        public static IntPtr TrgeometryToTpose(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TrgeometryToTpose(temp));

        public static IntPtr TrgeometryToTgeompoint(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TrgeometryToTgeompoint(temp));

        public static IntPtr TrgeometryToTgeogpoint(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TrgeometryToTgeogpoint(temp));

        public static IntPtr TrgeometryToTgeometry(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TrgeometryToTgeometry(temp));

        public static IntPtr TrgeometryToTgeography(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TrgeometryToTgeography(temp));

        public static IntPtr TrgeometryEndValue(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TrgeometryEndValue(temp));

        public static IntPtr TrgeometryGeom(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TrgeometryGeom(temp));

        public static IntPtr TrgeometryPoints(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TrgeometryPoints(temp));

        public static IntPtr TrgeometryYaw(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TrgeometryYaw(temp));

        public static IntPtr TrgeometryPitch(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TrgeometryPitch(temp));

        public static IntPtr TrgeometryRoll(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TrgeometryRoll(temp));

        public static double TrgeometrySpaceTimeVolume(IntPtr temp)
            => SafeExecution<double>(() => Native.TrgeometrySpaceTimeVolume(temp));

        public static IntPtr TrgeometryStartValue(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TrgeometryStartValue(temp));

        public static IntPtr TrgeometryValue(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TrgeometryValue(temp));

        public static IntPtr[] TrgeometryValues(IntPtr temp)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TrgeometryValues(temp, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = Marshal.ReadIntPtr(_p, _i * IntPtr.Size); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static (IntPtr[], IntPtr[]) TrgeometryUnnest(IntPtr temp)
        {
            IntPtr _out_values = Marshal.AllocHGlobal(IntPtr.Size);
            IntPtr _count_count = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _resultPtr = SafeExecution<IntPtr>(() => Native.TrgeometryUnnest(temp, _out_values, _count_count));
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

        public static bool TrgeometryValueN(IntPtr temp, int n, IntPtr result)
            => SafeExecution<bool>(() => Native.TrgeometryValueN(temp, n, result));

        public static bool TrgeometryValueAtTimestamptz(IntPtr temp, long t, bool strict, IntPtr result)
            => SafeExecution<bool>(() => Native.TrgeometryValueAtTimestamptz(temp, t, strict, result));

        public static IntPtr TrgeometryTraversedArea(IntPtr temp, bool unary_union)
            => SafeExecution<IntPtr>(() => Native.TrgeometryTraversedArea(temp, unary_union));

        public static IntPtr TrgeometryCentroid(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TrgeometryCentroid(temp));

        public static IntPtr TrgeometryConvexHull(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TrgeometryConvexHull(temp));

        public static IntPtr TrgeometryBodyPointTrajectory(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TrgeometryBodyPointTrajectory(temp, gs));

        public static IntPtr[] TrgeometrySpaceBoxes(IntPtr temp, double xsize, double ysize, double zsize, IntPtr sorigin, bool bitmatrix, bool border_inc)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TrgeometrySpaceBoxes(temp, xsize, ysize, zsize, sorigin, bitmatrix, border_inc, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] TrgeometryTimeBoxes(IntPtr temp, IntPtr duration, long torigin, bool bitmatrix, bool border_inc, IntPtr zone)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TrgeometryTimeBoxes(temp, duration, torigin, bitmatrix, border_inc, zone, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] TrgeometrySpaceTimeBoxes(IntPtr temp, double xsize, double ysize, double zsize, IntPtr duration, IntPtr sorigin, long torigin, bool bitmatrix, bool border_inc, IntPtr zone)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TrgeometrySpaceTimeBoxes(temp, xsize, ysize, zsize, duration, sorigin, torigin, bitmatrix, border_inc, zone, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] TrgeometryStboxes(IntPtr temp)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TrgeometryStboxes(temp, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] TrgeometrySplitNStboxes(IntPtr temp, int box_count)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TrgeometrySplitNStboxes(temp, box_count, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] TrgeometryMergeEachNStboxes(IntPtr temp, int elem_count)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TrgeometryMergeEachNStboxes(temp, elem_count, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] TrgeometryMergeNStboxes(IntPtr temp, int box_count)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TrgeometryMergeNStboxes(temp, box_count, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] TrgeometryMergeQueryStboxes(IntPtr temp, IntPtr query)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TrgeometryMergeQueryStboxes(temp, query, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static IntPtr[] TrgeometrySplitEachNStboxes(IntPtr temp, int elem_count)
        {
            IntPtr _cnt = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                IntPtr _p = SafeExecution<IntPtr>(() => Native.TrgeometrySplitEachNStboxes(temp, elem_count, _cnt));
                int _n = Marshal.ReadInt32(_cnt);
                IntPtr[] _out = new IntPtr[_n];
                for (int _i = 0; _i < _n; _i++)
                { _out[_i] = IntPtr.Add(_p, _i * 80); }
                return _out;
            }
            finally { Marshal.FreeHGlobal(_cnt); }
        }

        public static double TrgeometryLength(IntPtr temp)
            => SafeExecution<double>(() => Native.TrgeometryLength(temp));

        public static IntPtr TrgeometryCumulativeLength(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TrgeometryCumulativeLength(temp));

        public static IntPtr TrgeometryAngularSpeed(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TrgeometryAngularSpeed(temp));

        public static IntPtr TrgeometrySpeed(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TrgeometrySpeed(temp));

        public static IntPtr TrgeometryTwcentroid(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TrgeometryTwcentroid(temp));

        public static IntPtr TrgeometryForce2d(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TrgeometryForce2d(temp));

        public static IntPtr TrgeometryRotate(IntPtr temp, double angle, double x0, double y0)
            => SafeExecution<IntPtr>(() => Native.TrgeometryRotate(temp, angle, x0, y0));

        public static IntPtr TrgeometryRotateX(IntPtr temp, double angle)
            => SafeExecution<IntPtr>(() => Native.TrgeometryRotateX(temp, angle));

        public static IntPtr TrgeometryRotateY(IntPtr temp, double angle)
            => SafeExecution<IntPtr>(() => Native.TrgeometryRotateY(temp, angle));

        public static IntPtr TrgeometryRotateZ(IntPtr temp, double angle)
            => SafeExecution<IntPtr>(() => Native.TrgeometryRotateZ(temp, angle));

        public static IntPtr TrgeometryTranslate(IntPtr temp, double deltax, double deltay, double deltaz)
            => SafeExecution<IntPtr>(() => Native.TrgeometryTranslate(temp, deltax, deltay, deltaz));

        public static IntPtr TrgeometryAsTinstant(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TrgeometryAsTinstant(temp));

        public static IntPtr TrgeometryAsTsequence(IntPtr temp, int interp)
            => SafeExecution<IntPtr>(() => Native.TrgeometryAsTsequence(temp, interp));

        public static IntPtr TrgeometryAsTsequenceset(IntPtr temp, int interp)
            => SafeExecution<IntPtr>(() => Native.TrgeometryAsTsequenceset(temp, interp));

        public static IntPtr TrgeometryAtGeom(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TrgeometryAtGeom(temp, gs));

        public static IntPtr TrgeometryMinusGeom(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TrgeometryMinusGeom(temp, gs));

        public static IntPtr TrgeometryAtStbox(IntPtr temp, IntPtr bbox, bool border_inc)
            => SafeExecution<IntPtr>(() => Native.TrgeometryAtStbox(temp, bbox, border_inc));

        public static IntPtr TrgeometryMinusStbox(IntPtr temp, IntPtr bbox, bool border_inc)
            => SafeExecution<IntPtr>(() => Native.TrgeometryMinusStbox(temp, bbox, border_inc));

        public static IntPtr TrgeometryAtValue(IntPtr temp, IntPtr pose)
            => SafeExecution<IntPtr>(() => Native.TrgeometryAtValue(temp, pose));

        public static IntPtr TrgeometryMinusValue(IntPtr temp, IntPtr pose)
            => SafeExecution<IntPtr>(() => Native.TrgeometryMinusValue(temp, pose));

        public static IntPtr TdistanceTrgeometryGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TdistanceTrgeometryGeo(temp, gs));

        public static IntPtr TdistanceTrgeometryTpoint(IntPtr temp1, IntPtr temp2)
            => SafeExecution<IntPtr>(() => Native.TdistanceTrgeometryTpoint(temp1, temp2));

        public static IntPtr TdistanceTrgeometryTrgeometry(IntPtr temp1, IntPtr temp2)
            => SafeExecution<IntPtr>(() => Native.TdistanceTrgeometryTrgeometry(temp1, temp2));

        public static double NadStboxTrgeometry(IntPtr bbox, IntPtr temp)
            => SafeExecution<double>(() => Native.NadStboxTrgeometry(bbox, temp));

        public static double NadTrgeometryGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<double>(() => Native.NadTrgeometryGeo(temp, gs));

        public static double NadTrgeometryStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<double>(() => Native.NadTrgeometryStbox(temp, bbox));

        public static double NadTrgeometryTpoint(IntPtr temp1, IntPtr temp2)
            => SafeExecution<double>(() => Native.NadTrgeometryTpoint(temp1, temp2));

        public static double NadTrgeometryTrgeometry(IntPtr temp1, IntPtr temp2)
            => SafeExecution<double>(() => Native.NadTrgeometryTrgeometry(temp1, temp2));

        public static IntPtr NaiTrgeometryGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.NaiTrgeometryGeo(temp, gs));

        public static IntPtr NaiTrgeometryTpoint(IntPtr temp1, IntPtr temp2)
            => SafeExecution<IntPtr>(() => Native.NaiTrgeometryTpoint(temp1, temp2));

        public static IntPtr NaiTrgeometryTrgeometry(IntPtr temp1, IntPtr temp2)
            => SafeExecution<IntPtr>(() => Native.NaiTrgeometryTrgeometry(temp1, temp2));

        public static IntPtr ShortestlineTrgeometryGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.ShortestlineTrgeometryGeo(temp, gs));

        public static IntPtr ShortestlineTrgeometryTpoint(IntPtr temp1, IntPtr temp2)
            => SafeExecution<IntPtr>(() => Native.ShortestlineTrgeometryTpoint(temp1, temp2));

        public static IntPtr ShortestlineTrgeometryTrgeometry(IntPtr temp1, IntPtr temp2)
            => SafeExecution<IntPtr>(() => Native.ShortestlineTrgeometryTrgeometry(temp1, temp2));

        public static IntPtr TcontainsGeoTrgeometry(IntPtr gs, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TcontainsGeoTrgeometry(gs, temp));

        public static IntPtr TcontainsTrgeometryGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TcontainsTrgeometryGeo(temp, gs));

        public static IntPtr TcontainsTrgeometryTrgeometry(IntPtr temp1, IntPtr temp2)
            => SafeExecution<IntPtr>(() => Native.TcontainsTrgeometryTrgeometry(temp1, temp2));

        public static IntPtr TcoversGeoTrgeometry(IntPtr gs, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TcoversGeoTrgeometry(gs, temp));

        public static IntPtr TcoversTrgeometryGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TcoversTrgeometryGeo(temp, gs));

        public static IntPtr TcoversTrgeometryTrgeometry(IntPtr temp1, IntPtr temp2)
            => SafeExecution<IntPtr>(() => Native.TcoversTrgeometryTrgeometry(temp1, temp2));

        public static IntPtr TdisjointGeoTrgeometry(IntPtr gs, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TdisjointGeoTrgeometry(gs, temp));

        public static IntPtr TdisjointTrgeometryGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TdisjointTrgeometryGeo(temp, gs));

        public static IntPtr TdisjointTrgeometryTrgeometry(IntPtr temp1, IntPtr temp2)
            => SafeExecution<IntPtr>(() => Native.TdisjointTrgeometryTrgeometry(temp1, temp2));

        public static IntPtr TintersectsGeoTrgeometry(IntPtr gs, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TintersectsGeoTrgeometry(gs, temp));

        public static IntPtr TintersectsTrgeometryGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TintersectsTrgeometryGeo(temp, gs));

        public static IntPtr TintersectsTrgeometryTrgeometry(IntPtr temp1, IntPtr temp2)
            => SafeExecution<IntPtr>(() => Native.TintersectsTrgeometryTrgeometry(temp1, temp2));

        public static IntPtr TtouchesGeoTrgeometry(IntPtr gs, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TtouchesGeoTrgeometry(gs, temp));

        public static IntPtr TtouchesTrgeometryGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TtouchesTrgeometryGeo(temp, gs));

        public static IntPtr TtouchesTrgeometryTrgeometry(IntPtr temp1, IntPtr temp2)
            => SafeExecution<IntPtr>(() => Native.TtouchesTrgeometryTrgeometry(temp1, temp2));

        public static IntPtr TdwithinGeoTrgeometry(IntPtr gs, IntPtr temp, double dist)
            => SafeExecution<IntPtr>(() => Native.TdwithinGeoTrgeometry(gs, temp, dist));

        public static IntPtr TdwithinTrgeometryGeo(IntPtr temp, IntPtr gs, double dist)
            => SafeExecution<IntPtr>(() => Native.TdwithinTrgeometryGeo(temp, gs, dist));

        public static IntPtr TdwithinTrgeometryTrgeometry(IntPtr temp1, IntPtr temp2, double dist)
            => SafeExecution<IntPtr>(() => Native.TdwithinTrgeometryTrgeometry(temp1, temp2, dist));

        public static int AlwaysEqGeoTrgeometry(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.AlwaysEqGeoTrgeometry(gs, temp));

        public static int AlwaysEqTrgeometryGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.AlwaysEqTrgeometryGeo(temp, gs));

        public static int AlwaysEqTrgeometryTrgeometry(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.AlwaysEqTrgeometryTrgeometry(temp1, temp2));

        public static int AlwaysNeGeoTrgeometry(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.AlwaysNeGeoTrgeometry(gs, temp));

        public static int AlwaysNeTrgeometryGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.AlwaysNeTrgeometryGeo(temp, gs));

        public static int AlwaysNeTrgeometryTrgeometry(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.AlwaysNeTrgeometryTrgeometry(temp1, temp2));

        public static int AlwaysOverlapsStboxTrgeometry(IntPtr bbox, IntPtr temp)
            => SafeExecution<int>(() => Native.AlwaysOverlapsStboxTrgeometry(bbox, temp));

        public static int AlwaysOverlapsTrgeometryStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<int>(() => Native.AlwaysOverlapsTrgeometryStbox(temp, bbox));

        public static int EverEqGeoTrgeometry(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.EverEqGeoTrgeometry(gs, temp));

        public static int EverEqTrgeometryGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.EverEqTrgeometryGeo(temp, gs));

        public static int EverEqTrgeometryTrgeometry(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.EverEqTrgeometryTrgeometry(temp1, temp2));

        public static int EverNeGeoTrgeometry(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.EverNeGeoTrgeometry(gs, temp));

        public static int EverNeTrgeometryGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.EverNeTrgeometryGeo(temp, gs));

        public static int EverNeTrgeometryTrgeometry(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.EverNeTrgeometryTrgeometry(temp1, temp2));

        public static int EverOverlapsStboxTrgeometry(IntPtr bbox, IntPtr temp)
            => SafeExecution<int>(() => Native.EverOverlapsStboxTrgeometry(bbox, temp));

        public static int EverOverlapsTrgeometryStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<int>(() => Native.EverOverlapsTrgeometryStbox(temp, bbox));

        public static IntPtr TeqGeoTrgeometry(IntPtr gs, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TeqGeoTrgeometry(gs, temp));

        public static IntPtr TeqTrgeometryGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TeqTrgeometryGeo(temp, gs));

        public static IntPtr TneGeoTrgeometry(IntPtr gs, IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TneGeoTrgeometry(gs, temp));

        public static IntPtr TneTrgeometryGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<IntPtr>(() => Native.TneTrgeometryGeo(temp, gs));

        public static int EcontainsGeoTrgeometry(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.EcontainsGeoTrgeometry(gs, temp));

        public static int AcontainsGeoTrgeometry(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.AcontainsGeoTrgeometry(gs, temp));

        public static int EcontainsTrgeometryGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.EcontainsTrgeometryGeo(temp, gs));

        public static int AcontainsTrgeometryGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.AcontainsTrgeometryGeo(temp, gs));

        public static int EcontainsTrgeometryTrgeometry(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.EcontainsTrgeometryTrgeometry(temp1, temp2));

        public static int AcontainsTrgeometryTrgeometry(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.AcontainsTrgeometryTrgeometry(temp1, temp2));

        public static int EcoversGeoTrgeometry(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.EcoversGeoTrgeometry(gs, temp));

        public static int AcoversGeoTrgeometry(IntPtr gs, IntPtr temp)
            => SafeExecution<int>(() => Native.AcoversGeoTrgeometry(gs, temp));

        public static int EcoversTrgeometryGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.EcoversTrgeometryGeo(temp, gs));

        public static int AcoversTrgeometryGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.AcoversTrgeometryGeo(temp, gs));

        public static int EcoversTrgeometryTrgeometry(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.EcoversTrgeometryTrgeometry(temp1, temp2));

        public static int AcoversTrgeometryTrgeometry(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.AcoversTrgeometryTrgeometry(temp1, temp2));

        public static int EdisjointTrgeometryGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.EdisjointTrgeometryGeo(temp, gs));

        public static int AdisjointTrgeometryGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.AdisjointTrgeometryGeo(temp, gs));

        public static int EintersectsTrgeometryGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.EintersectsTrgeometryGeo(temp, gs));

        public static int AintersectsTrgeometryGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.AintersectsTrgeometryGeo(temp, gs));

        public static int EtouchesTrgeometryGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.EtouchesTrgeometryGeo(temp, gs));

        public static int AtouchesTrgeometryGeo(IntPtr temp, IntPtr gs)
            => SafeExecution<int>(() => Native.AtouchesTrgeometryGeo(temp, gs));

        public static int EtouchesTrgeometryTrgeometry(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.EtouchesTrgeometryTrgeometry(temp1, temp2));

        public static int AtouchesTrgeometryTrgeometry(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.AtouchesTrgeometryTrgeometry(temp1, temp2));

        public static int EdwithinTrgeometryGeo(IntPtr temp, IntPtr gs, double dist)
            => SafeExecution<int>(() => Native.EdwithinTrgeometryGeo(temp, gs, dist));

        public static int AdwithinTrgeometryGeo(IntPtr temp, IntPtr gs, double dist)
            => SafeExecution<int>(() => Native.AdwithinTrgeometryGeo(temp, gs, dist));

        public static int EdisjointTrgeometryTrgeometry(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.EdisjointTrgeometryTrgeometry(temp1, temp2));

        public static int AdisjointTrgeometryTrgeometry(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.AdisjointTrgeometryTrgeometry(temp1, temp2));

        public static int EintersectsTrgeometryTrgeometry(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.EintersectsTrgeometryTrgeometry(temp1, temp2));

        public static int AintersectsTrgeometryTrgeometry(IntPtr temp1, IntPtr temp2)
            => SafeExecution<int>(() => Native.AintersectsTrgeometryTrgeometry(temp1, temp2));

        public static int EdwithinTrgeometryTrgeometry(IntPtr temp1, IntPtr temp2, double dist)
            => SafeExecution<int>(() => Native.EdwithinTrgeometryTrgeometry(temp1, temp2, dist));

        public static int AdwithinTrgeometryTrgeometry(IntPtr temp1, IntPtr temp2, double dist)
            => SafeExecution<int>(() => Native.AdwithinTrgeometryTrgeometry(temp1, temp2, dist));

    }
}
