#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The Geometry class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class Geometry : Geo
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal Geometry(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public int AContains(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcontainsGeoTcbuffer(this.Ptr, temp.Ptr);
        }

        public int AContains(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcontainsGeoTrgeometry(this.Ptr, temp.Ptr);
        }

        public int AContains(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcontainsGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int AContains(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcontainsGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int ACovers(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcoversGeoTcbuffer(this.Ptr, temp.Ptr);
        }

        public int ACovers(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcoversGeoTrgeometry(this.Ptr, temp.Ptr);
        }

        public int ACovers(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcoversGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int ACovers(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcoversGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int ADisjoint(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdisjointGeoTcbuffer(this.Ptr, temp.Ptr);
        }

        public int ADisjoint(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdisjointGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int ADisjoint(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdisjointGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int ADwithin(TCBuffer temp, double dist)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdwithinGeoTcbuffer(this.Ptr, temp.Ptr, dist);
        }

        public int ADwithin(TGeomPoint temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdwithinGeoTgeo(this.Ptr, temp.Ptr, dist, spheroid);
        }

        public int ADwithin(TGeometry temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdwithinGeoTgeo(this.Ptr, temp.Ptr, dist, spheroid);
        }

        public int AEqual(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysEqGeoTrgeometry(this.Ptr, temp.Ptr);
        }

        public int AEqual(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysEqGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int AEqual(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysEqGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int AIntersects(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AintersectsGeoTcbuffer(this.Ptr, temp.Ptr);
        }

        public int AIntersects(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AintersectsGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int AIntersects(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AintersectsGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int ANotEqual(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysNeGeoTrgeometry(this.Ptr, temp.Ptr);
        }

        public int ANotEqual(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysNeGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int ANotEqual(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysNeGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int ATouches(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AtouchesGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int ATouches(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AtouchesGeoTcbuffer(this.Ptr, temp.Ptr);
        }

        public int ATouches(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AtouchesGeoTpoint(this.Ptr, temp.Ptr);
        }

        public string AsMFJSON(int option, int maxdd, string srs)
            => this.AsGeoJSON(option, maxdd, srs);

        public double? Azimuth(Geo gs2)
        {
            using var _held = MEOSHold.Of(this, gs2);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.GeomAzimuth(this.Ptr, gs2.Ptr, _result))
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

        public double? Bearing(Geometry gs2)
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

        public Temporal? Bearing(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.BearingPointTpoint(this.Ptr, temp.Ptr));
        }

        public Geo? Boundary()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeomBoundary(this.Ptr));
        }

        public Geo? Buffer(double size, string options)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeomBuffer(this.Ptr, size, options));
        }

        public bool Contained(GeomSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedGeoSet(this.Ptr, s.Ptr);
        }

        public Geo? ConvexHull()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeomConvexHull(this.Ptr));
        }

        public Geo? Difference2d(Geo gs2)
        {
            using var _held = MEOSHold.Of(this, gs2);

            return MEOSFactory.WrapGeo(Meos.GeomDifference2d(this.Ptr, gs2.Ptr));
        }

        public int EContains(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcontainsGeoTcbuffer(this.Ptr, temp.Ptr);
        }

        public int EContains(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcontainsGeoTrgeometry(this.Ptr, temp.Ptr);
        }

        public int EContains(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcontainsGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int EContains(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcontainsGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int ECovers(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcoversGeoTcbuffer(this.Ptr, temp.Ptr);
        }

        public int ECovers(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcoversGeoTrgeometry(this.Ptr, temp.Ptr);
        }

        public int ECovers(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcoversGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int ECovers(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcoversGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int EDisjoint(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdisjointGeoTcbuffer(this.Ptr, temp.Ptr);
        }

        public int EDisjoint(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdisjointGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int EDisjoint(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdisjointGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int EDwithin(TCBuffer temp, double dist)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdwithinGeoTcbuffer(this.Ptr, temp.Ptr, dist);
        }

        public int EDwithin(TGeomPoint temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdwithinGeoTgeo(this.Ptr, temp.Ptr, dist, spheroid);
        }

        public int EDwithin(TGeometry temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdwithinGeoTgeo(this.Ptr, temp.Ptr, dist, spheroid);
        }

        public int EDwithin(TNPoint temp, double dist, bool spheroid)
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

        public int EDwithin(TQuadbin temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdwithinGeoTgeo(this.Ptr, temp.Ptr, dist, spheroid);
        }

        public int EEqual(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverEqGeoTrgeometry(this.Ptr, temp.Ptr);
        }

        public int EEqual(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverEqGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int EEqual(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverEqGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int EIntersects(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EintersectsGeoTcbuffer(this.Ptr, temp.Ptr);
        }

        public int EIntersects(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EintersectsGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int EIntersects(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EintersectsGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int EIntersects(TNPoint temp)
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

        public int EIntersects(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EintersectsGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int ENotEqual(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverNeGeoTrgeometry(this.Ptr, temp.Ptr);
        }

        public int ENotEqual(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverNeGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int ENotEqual(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverNeGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int ETouches(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EtouchesGeoTgeo(this.Ptr, temp.Ptr);
        }

        public int ETouches(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EtouchesGeoTcbuffer(this.Ptr, temp.Ptr);
        }

        public int ETouches(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EtouchesGeoTpoint(this.Ptr, temp.Ptr);
        }

        public Set? Intersection(GeomSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.IntersectionGeoSet(this.Ptr, s.Ptr));
        }

        public Geo? Intersection2d(Geo gs2)
        {
            using var _held = MEOSHold.Of(this, gs2);

            return MEOSFactory.WrapGeo(Meos.GeomIntersection2d(this.Ptr, gs2.Ptr));
        }

        public Geo? Intersection2dColl(Geo gs2)
        {
            using var _held = MEOSHold.Of(this, gs2);

            return MEOSFactory.WrapGeo(Meos.GeomIntersection2dColl(this.Ptr, gs2.Ptr));
        }

        public bool IsSimple()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.GeomIsSimple(this.Ptr);
        }

        public (Geo?, double) MinimumBoundingRadius()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _radius = Marshal.AllocHGlobal(8);
            try
            {
                var _answered = Meos.GeomMinimumBoundingRadius(this.Ptr, _radius);

                return (MEOSFactory.WrapGeo(_answered), Marshal.PtrToStructure<double>(_radius));
            }
            finally
            {
                Marshal.FreeHGlobal(_radius);
            }
        }

        public Set? Minus(GeomSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.MinusGeoSet(this.Ptr, s.Ptr));
        }

        public Geo? OrientedEnvelope()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeomOrientedEnvelope(this.Ptr));
        }

        public Geo? Symdifference2d(Geo gs2)
        {
            using var _held = MEOSHold.Of(this, gs2);

            return MEOSFactory.WrapGeo(Meos.GeomSymdifference2d(this.Ptr, gs2.Ptr));
        }

        public Temporal? TContains(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcontainsGeoTcbuffer(this.Ptr, temp.Ptr));
        }

        public Temporal? TContains(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcontainsGeoTgeo(this.Ptr, temp.Ptr));
        }

        public Temporal? TContains(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcontainsGeoTgeo(this.Ptr, temp.Ptr));
        }

        public Temporal? TCovers(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcoversGeoTcbuffer(this.Ptr, temp.Ptr));
        }

        public Temporal? TCovers(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcoversGeoTgeo(this.Ptr, temp.Ptr));
        }

        public Temporal? TCovers(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcoversGeoTgeo(this.Ptr, temp.Ptr));
        }

        public Temporal? TDisjoint(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdisjointGeoTcbuffer(this.Ptr, temp.Ptr));
        }

        public Temporal? TDisjoint(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdisjointGeoTrgeometry(this.Ptr, temp.Ptr));
        }

        public Temporal? TDisjoint(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdisjointGeoTgeo(this.Ptr, temp.Ptr));
        }

        public Temporal? TDisjoint(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdisjointGeoTgeo(this.Ptr, temp.Ptr));
        }

        public Temporal? TDwithin(TCBuffer temp, double dist)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdwithinGeoTcbuffer(this.Ptr, temp.Ptr, dist));
        }

        public Temporal? TDwithin(TRGeometry temp, double dist)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdwithinGeoTrgeometry(this.Ptr, temp.Ptr, dist));
        }

        public Temporal? TDwithin(TGeomPoint temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdwithinGeoTgeo(this.Ptr, temp.Ptr, dist, spheroid));
        }

        public Temporal? TDwithin(TGeometry temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdwithinGeoTgeo(this.Ptr, temp.Ptr, dist, spheroid));
        }

        public Temporal? TEqual(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TeqGeoTrgeometry(this.Ptr, temp.Ptr));
        }

        public Temporal? TEqual(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TeqGeoTgeo(this.Ptr, temp.Ptr));
        }

        public Temporal? TEqual(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TeqGeoTgeo(this.Ptr, temp.Ptr));
        }

        public Temporal? TIntersects(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TintersectsGeoTcbuffer(this.Ptr, temp.Ptr));
        }

        public Temporal? TIntersects(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TintersectsGeoTrgeometry(this.Ptr, temp.Ptr));
        }

        public Temporal? TIntersects(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TintersectsGeoTgeo(this.Ptr, temp.Ptr));
        }

        public Temporal? TIntersects(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TintersectsGeoTgeo(this.Ptr, temp.Ptr));
        }

        public Temporal? TNotEqual(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TneGeoTrgeometry(this.Ptr, temp.Ptr));
        }

        public Temporal? TNotEqual(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TneGeoTgeo(this.Ptr, temp.Ptr));
        }

        public Temporal? TNotEqual(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TneGeoTgeo(this.Ptr, temp.Ptr));
        }

        public Temporal? TTouches(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TtouchesGeoTcbuffer(this.Ptr, temp.Ptr));
        }

        public Temporal? TTouches(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TtouchesGeoTgeo(this.Ptr, temp.Ptr));
        }

        public Temporal? TTouches(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TtouchesGeoTgeo(this.Ptr, temp.Ptr));
        }

        public CBuffer? ToCbuffer()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapCBuffer(Meos.GeomToCbuffer(this.Ptr));
        }

        public Geo? ToGeog()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeomToGeog(this.Ptr));
        }

        public NSegment? ToNsegment()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapNSegment(Meos.GeomToNsegment(this.Ptr));
        }

        public Geo? UnaryUnion()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeomUnaryUnion(this.Ptr));
        }

        public Set? Union(GeomSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.UnionGeoSet(this.Ptr, s.Ptr));
        }

        public Geo? Union2d(Geo gs2)
        {
            using var _held = MEOSHold.Of(this, gs2);

            return MEOSFactory.WrapGeo(Meos.GeomUnion2d(this.Ptr, gs2.Ptr));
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
                return MEOSFactory.WrapGeo(Meos.GeomArrayUnion(_gsarr.AddrOfPinnedObject(), gsarr.Length));
            }
            finally
            {
                _gsarr.Free();
            }
        }

        public static Geo? FromBinary(byte[] wkb, int srid)
            => Geo.FromEWKB(wkb, srid);

        public static Geo? FromCbufferarr(CBuffer[] cbarr)
        {
            using var _held = MEOSHold.Of([.. cbarr]);

            IntPtr[] _cbarrValues = new IntPtr[cbarr.Length];
            for (int i = 0; i < cbarr.Length; i++)
            {
                _cbarrValues[i] = cbarr[i].Ptr;
            }

            GCHandle _cbarr = GCHandle.Alloc(_cbarrValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapGeo(Meos.CbufferarrToGeom(_cbarr.AddrOfPinnedObject(), cbarr.Length));
            }
            finally
            {
                _cbarr.Free();
            }
        }

        public static Geo? FromEWKT(string ewkt)
            => MEOSFactory.WrapGeo(Meos.GeomFromEwkt(ewkt));

        public static Geo? FromHexEWKB(string hexwkb)
            => MEOSFactory.WrapGeo(Meos.GeomFromHexewkb(hexwkb));

        public static Geo? FromHexWKB(string hexwkb)
            => Geometry.FromHexEWKB(hexwkb);

        public static Geo? FromMFJSON(string geojson)
            => Geo.FromGeoJSON(geojson);

    }
}
