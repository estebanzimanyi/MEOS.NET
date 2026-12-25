#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The Geography class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class Geography : Geo
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal Geography(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public int AContains(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcontainsGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int ACovers(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcoversGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int ADisjoint(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdisjointGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int ADisjoint(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdisjointGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int ADwithin(TGeogPoint temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdwithinGeoTgeo(this.Ptr, temp.Ptr, dist, spheroid);
        }

        public int ADwithin(TGeography temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdwithinGeoTgeo(this.Ptr, temp.Ptr, dist, spheroid);
        }

        public int AEqual(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysEqGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int AEqual(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysEqGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int AIntersects(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AintersectsGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int AIntersects(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AintersectsGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int ANotEqual(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysNeGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int ANotEqual(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysNeGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int ATouches(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AtouchesGeoTpoint(this.Ptr, temp.Ptr);
        }

        public string AsMFJSON(int option, int maxdd, string srs)
            => this.AsGeoJSON(option, maxdd, srs);

        public double? Bearing(Geography gs2)
        {
            using var _held = MEOSHold.Of(this, gs2);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.BearingPointPoint(this.Ptr, gs2.Ptr, _result))
                {
                    return null;
                }

                return Marshal.PtrToStructure<double>(_result);
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public Temporal? Bearing(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.BearingPointTpoint(this.Ptr, temp.Ptr));
        }

        public bool Contained(GeogSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedGeoSet(this.Ptr, s.Ptr);
        }

        public int EContains(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcontainsGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int ECovers(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcoversGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int EDisjoint(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdisjointGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int EDisjoint(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdisjointGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int EDwithin(TGeogPoint temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdwithinGeoTgeo(this.Ptr, temp.Ptr, dist, spheroid);
        }

        public int EDwithin(TGeography temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdwithinGeoTgeo(this.Ptr, temp.Ptr, dist, spheroid);
        }

        public int EDwithin(TH3Index temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdwithinGeoTgeo(this.Ptr, temp.Ptr, dist, spheroid);
        }

        public int EDwithin(TPose temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdwithinGeoTgeo(this.Ptr, temp.Ptr, dist, spheroid);
        }

        public int EDwithin(TPoseChain temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdwithinGeoTgeo(this.Ptr, temp.Ptr, dist, spheroid);
        }

        public int EDwithin(TS2Cell temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdwithinGeoTgeo(this.Ptr, temp.Ptr, dist, spheroid);
        }

        public int EEqual(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverEqGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int EEqual(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverEqGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int EIntersects(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EintersectsGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int EIntersects(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EintersectsGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int EIntersects(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EintersectsGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int EIntersects(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EintersectsGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int EIntersects(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EintersectsGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int EIntersects(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EintersectsGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int ENotEqual(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverNeGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int ENotEqual(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverNeGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int ETouches(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EtouchesGeoTpoint(this.Ptr, temp.Ptr);
        }

        public Set? Intersection(GeogSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.IntersectionGeoSet(this.Ptr, s.Ptr));
        }

        public Set? Minus(GeogSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.MinusGeoSet(this.Ptr, s.Ptr));
        }

        public Temporal? TContains(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcontainsGeoTgeo(this.Ptr, temp.Ptr));
        }

        public Temporal? TCovers(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcoversGeoTgeo(this.Ptr, temp.Ptr));
        }

        public Temporal? TDisjoint(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdisjointGeoTgeo(this.Ptr, temp.Ptr));
        }

        public Temporal? TDisjoint(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdisjointGeoTgeo(this.Ptr, temp.Ptr));
        }

        public Temporal? TDwithin(TGeogPoint temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdwithinGeoTgeo(this.Ptr, temp.Ptr, dist, spheroid));
        }

        public Temporal? TDwithin(TGeography temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdwithinGeoTgeo(this.Ptr, temp.Ptr, dist, spheroid));
        }

        public Temporal? TEqual(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TeqGeoTgeo(this.Ptr, temp.Ptr));
        }

        public Temporal? TEqual(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TeqGeoTgeo(this.Ptr, temp.Ptr));
        }

        public Temporal? TIntersects(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TintersectsGeoTgeo(this.Ptr, temp.Ptr));
        }

        public Temporal? TIntersects(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TintersectsGeoTgeo(this.Ptr, temp.Ptr));
        }

        public Temporal? TNotEqual(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TneGeoTgeo(this.Ptr, temp.Ptr));
        }

        public Temporal? TNotEqual(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TneGeoTgeo(this.Ptr, temp.Ptr));
        }

        public Temporal? TTouches(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TtouchesGeoTgeo(this.Ptr, temp.Ptr));
        }

        public Geo? ToGeom()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeogToGeom(this.Ptr));
        }

        public Set? Union(GeogSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.UnionGeoSet(this.Ptr, s.Ptr));
        }

        public static Geo? ArrayUnion(Geo[] gsarr)
        {
            using var _held = MEOSHold.Of([.. gsarr]);

            IntPtr[] _gsarrValues = new IntPtr[gsarr.Length];
            for (int i = 0; i < gsarr.Length; i++)
            {
                _gsarrValues[i] = gsarr[i].Ptr;
            }

            GCHandle _gsarr = GCHandle.Alloc(_gsarrValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapGeo(Meos.GeogArrayUnion(_gsarr.AddrOfPinnedObject(), gsarr.Length));
            }
            finally
            {
                _gsarr.Free();
            }
        }

        public static Geo? FromBinary(byte[] wkb)
            => Geography.FromEWKB(wkb);

        public static Geo? FromEWKB(byte[] wkb)
        {
            GCHandle _wkb = GCHandle.Alloc(wkb, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapGeo(Meos.GeogFromEwkb(_wkb.AddrOfPinnedObject(), (ulong) wkb.Length));
            }
            finally
            {
                _wkb.Free();
            }
        }

        public static Geo? FromEWKT(string ewkt)
            => MEOSFactory.WrapGeo(Meos.GeogFromEwkt(ewkt));

        public new static Geo? FromGeoJSON(string geojson)
            => MEOSFactory.WrapGeo(Meos.GeogFromGeojson(geojson));

        public static Geo? FromHexEWKB(string hexwkb)
            => MEOSFactory.WrapGeo(Meos.GeogFromHexewkb(hexwkb));

        public static Geo? FromHexWKB(string hexwkb)
            => Geography.FromHexEWKB(hexwkb);

        public static Geo? FromMFJSON(string geojson)
            => Geography.FromGeoJSON(geojson);

    }
}
