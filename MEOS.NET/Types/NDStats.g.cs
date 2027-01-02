#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The statistics of the space of an array of spatiotemporal values, or of geometries or geographies: the multidimensional histogram of their boxes, whose cells histogram answers. The functions of the two families have the same members, so that those of geometries and geographies carry the suffix Geo: make takes temporal values and makeGeo geometries. MEOS registers it in no enum, so it names no temptype.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class NDStats : Value
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by an owner that releases nothing
        /// where none is given: the catalog states no release of it.</summary>
        internal NDStats(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? MEOSHandle.Unreleased(ptr)) { }

        public void Free()
        {
            using var _held = MEOSHold.Of(this);

            Meos.TspatialStatsFree(this.Ptr);
            MEOSObject.Relinquish(this);
        }

        public void FreeGeo()
        {
            using var _held = MEOSHold.Of(this);

            Meos.GeoStatsFree(this.Ptr);
            MEOSObject.Relinquish(this);
        }

        public (STBox?[], double[]) Histogram()
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.TspatialStatsHistogram(this.Ptr);

            return (MEOSFactory.WrapSTBoxBlock(_answered.Item1), _answered.Item2);
        }

        public (STBox?[], double[]) HistogramGeo()
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.GeoStatsHistogram(this.Ptr);

            return (MEOSFactory.WrapSTBoxBlock(_answered.Item1), _answered.Item2);
        }

        public double Joinsel(TemporalStats time1, string oper, NDStats space2, TemporalStats time2)
        {
            using var _held = MEOSHold.Of([this, time1, space2, time2]);

            return Meos.TspatialStatsJoinsel(this.Ptr, time1.Ptr, Meos.MeosoperFromString(oper), space2.Ptr, time2.Ptr);
        }

        public double JoinselGeo(string oper, NDStats stats2)
        {
            using var _held = MEOSHold.Of(this, stats2);

            return Meos.GeoStatsJoinsel(this.Ptr, Meos.MeosoperFromString(oper), stats2.Ptr);
        }

        public double Sel(TemporalStats time, string oper, STBox bbox)
        {
            using var _held = MEOSHold.Of(this, time, bbox);

            return Meos.TspatialStatsSel(this.Ptr, time.Ptr, Meos.MeosoperFromString(oper), bbox.Ptr);
        }

        public double SelGeo(string oper, STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.GeoStatsSel(this.Ptr, Meos.MeosoperFromString(oper), bbox.Ptr);
        }

        public byte[]? Serialize()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.TspatialStatsSerialize(this.Ptr, _size_out);
                if (_bytes == IntPtr.Zero)
                {
                    return null;
                }

                try
                {
                    byte[] _wkb = new byte[Marshal.ReadInt64(_size_out)];
                    Marshal.Copy(_bytes, _wkb, 0, _wkb.Length);
                    return _wkb;
                }
                finally
                {
                    MEOSHandle.FreeWithC(_bytes);
                }
            }
            finally
            {
                Marshal.FreeHGlobal(_size_out);
            }
        }

        public byte[]? SerializeGeo()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.GeoStatsSerialize(this.Ptr, _size_out);
                if (_bytes == IntPtr.Zero)
                {
                    return null;
                }

                try
                {
                    byte[] _wkb = new byte[Marshal.ReadInt64(_size_out)];
                    Marshal.Copy(_bytes, _wkb, 0, _wkb.Length);
                    return _wkb;
                }
                finally
                {
                    MEOSHandle.FreeWithC(_bytes);
                }
            }
            finally
            {
                Marshal.FreeHGlobal(_size_out);
            }
        }

        public static NDStats? Deserialize(byte[] bytes)
        {
            GCHandle _bytes = GCHandle.Alloc(bytes, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapNDStats(Meos.TspatialStatsDeserialize(_bytes.AddrOfPinnedObject(), (ulong) bytes.Length));
            }
            finally
            {
                _bytes.Free();
            }
        }

        public static NDStats? DeserializeGeo(byte[] bytes)
        {
            GCHandle _bytes = GCHandle.Alloc(bytes, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapNDStats(Meos.GeoStatsDeserialize(_bytes.AddrOfPinnedObject(), (ulong) bytes.Length));
            }
            finally
            {
                _bytes.Free();
            }
        }

        public static NDStats? Make(Temporal[] temparr, int nbins)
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
                return MEOSFactory.WrapNDStats(Meos.TspatialStatsMake(_temparr.AddrOfPinnedObject(), temparr.Length, nbins));
            }
            finally
            {
                _temparr.Free();
            }
        }

        public static NDStats? MakeGeo(Geo[] geoarr, int nbins)
        {
            using var _held = MEOSHold.Of([.. geoarr]);

            IntPtr[] _geoarrValues = new IntPtr[geoarr.Length];
            for (int i = 0; i < geoarr.Length; i++)
            {
                _geoarrValues[i] = geoarr[i].Ptr;
            }

            GCHandle _geoarr = GCHandle.Alloc(_geoarrValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapNDStats(Meos.GeoStatsMake(_geoarr.AddrOfPinnedObject(), geoarr.Length, nbins));
            }
            finally
            {
                _geoarr.Free();
            }
        }

    }
}
