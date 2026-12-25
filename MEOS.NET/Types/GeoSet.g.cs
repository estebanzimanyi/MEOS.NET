#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>Set of geometries or geographies, the types MEOS's geoset_type admits.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class GeoSet : SpatialSet
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal GeoSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public bool Contains(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.ContainsSetGeo(this.Ptr, gs.Ptr);
        }

        public double Distance(GeoSet s2, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.DistanceGeosetGeoset(this.Ptr, s2.Ptr, spheroid);
        }

        public double Distance(Geo gs, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.DistanceSetGeo(this.Ptr, gs.Ptr, spheroid);
        }

        public Geo? EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeosetEndValue(this.Ptr));
        }

        public Set? Intersection(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapSet(Meos.IntersectionSetGeo(this.Ptr, gs.Ptr));
        }

        public Set? Minus(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapSet(Meos.MinusSetGeo(this.Ptr, gs.Ptr));
        }

        public Geo? StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeosetStartValue(this.Ptr));
        }

        public Geo? ToGeo()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeosetToGeo(this.Ptr));
        }

        public Set? Union(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapSet(Meos.UnionSetGeo(this.Ptr, gs.Ptr));
        }

        public Geo? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.GeosetValueN(this.Ptr, n, _result))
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

            return MEOSFactory.WrapGeoArray(Meos.GeosetValues(this.Ptr));
        }

        public static Set? Make(Geo[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr[] _valuesValues = new IntPtr[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                _valuesValues[i] = values[i].Ptr;
            }

            GCHandle _values = GCHandle.Alloc(_valuesValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapSet(Meos.GeosetMake(_values.AddrOfPinnedObject(), values.Length));
            }
            finally
            {
                _values.Free();
            }
        }

    }
}
