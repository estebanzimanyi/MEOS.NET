#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The TCBuffer class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TCBuffer : TSpatial
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TCBuffer(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int AContains(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.AcontainsTcbufferCbuffer(this.Ptr, cb.Ptr);
        }

        public int AContains(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AcontainsTcbufferGeo(this.Ptr, gs.Ptr);
        }

        public int AContains(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AcontainsTcbufferTcbuffer(this.Ptr, temp2.Ptr);
        }

        public int ACovers(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.AcoversTcbufferCbuffer(this.Ptr, cb.Ptr);
        }

        public int ACovers(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AcoversTcbufferGeo(this.Ptr, gs.Ptr);
        }

        public int ACovers(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AcoversTcbufferTcbuffer(this.Ptr, temp2.Ptr);
        }

        public int ADisjoint(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AdisjointTcbufferGeo(this.Ptr, gs.Ptr);
        }

        public int ADisjoint(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.AdisjointTcbufferCbuffer(this.Ptr, cb.Ptr);
        }

        public int ADisjoint(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdisjointTcbufferTcbuffer(this.Ptr, temp2.Ptr);
        }

        public int ADwithin(Geometry gs, double dist)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AdwithinTcbufferGeo(this.Ptr, gs.Ptr, dist);
        }

        public int ADwithin(CBuffer cb, double dist)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.AdwithinTcbufferCbuffer(this.Ptr, cb.Ptr, dist);
        }

        public int ADwithin(TCBuffer temp2, double dist)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdwithinTcbufferTcbuffer(this.Ptr, temp2.Ptr, dist);
        }

        public int AEqual(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.AlwaysEqTcbufferCbuffer(this.Ptr, cb.Ptr);
        }

        public int AEqual(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTcbufferTcbuffer(this.Ptr, temp2.Ptr);
        }

        public int AIntersects(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AintersectsTcbufferGeo(this.Ptr, gs.Ptr);
        }

        public int AIntersects(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.AintersectsTcbufferCbuffer(this.Ptr, cb.Ptr);
        }

        public int AIntersects(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AintersectsTcbufferTcbuffer(this.Ptr, temp2.Ptr);
        }

        public int ANotEqual(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.AlwaysNeTcbufferCbuffer(this.Ptr, cb.Ptr);
        }

        public int ANotEqual(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTcbufferTcbuffer(this.Ptr, temp2.Ptr);
        }

        public int AOverlaps(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AlwaysOverlapsTcbufferStbox(this.Ptr, bbox.Ptr);
        }

        public int AOverlaps(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysOverlapsTcbufferTcbuffer(this.Ptr, temp2.Ptr);
        }

        public int ATouches(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AtouchesTcbufferGeo(this.Ptr, gs.Ptr);
        }

        public int ATouches(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.AtouchesTcbufferCbuffer(this.Ptr, cb.Ptr);
        }

        public int ATouches(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AtouchesTcbufferTcbuffer(this.Ptr, temp2.Ptr);
        }

        public bool Above(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AboveTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Adjacent(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdjacentTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool After(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AfterTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Temporal? AtGeometry(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TcbufferAtGeom(this.Ptr, gs.Ptr));
        }

        public Temporal? AtStbox(STBox bbox, bool border_inc)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return MEOSFactory.WrapTemporal(Meos.TcbufferAtStbox(this.Ptr, bbox.Ptr, border_inc));
        }

        public Temporal? AtValue(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapTemporal(Meos.TcbufferAtCbuffer(this.Ptr, cb.Ptr));
        }

        public bool Before(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BeforeTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Below(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BelowTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Contained(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainedTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Contains(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainsTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Geo? ConvexHull()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.TcbufferConvexHull(this.Ptr));
        }

        public int EContains(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.EcontainsTcbufferCbuffer(this.Ptr, cb.Ptr);
        }

        public int EContains(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EcontainsTcbufferGeo(this.Ptr, gs.Ptr);
        }

        public int EContains(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EcontainsTcbufferTcbuffer(this.Ptr, temp2.Ptr);
        }

        public int ECovers(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.EcoversTcbufferCbuffer(this.Ptr, cb.Ptr);
        }

        public int ECovers(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EcoversTcbufferGeo(this.Ptr, gs.Ptr);
        }

        public int ECovers(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EcoversTcbufferTcbuffer(this.Ptr, temp2.Ptr);
        }

        public int EDisjoint(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EdisjointTcbufferGeo(this.Ptr, gs.Ptr);
        }

        public int EDisjoint(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.EdisjointTcbufferCbuffer(this.Ptr, cb.Ptr);
        }

        public int EDisjoint(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EdisjointTcbufferTcbuffer(this.Ptr, temp2.Ptr);
        }

        public int EDwithin(Geometry gs, double dist)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EdwithinTcbufferGeo(this.Ptr, gs.Ptr, dist);
        }

        public int EDwithin(CBuffer cb, double dist)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.EdwithinTcbufferCbuffer(this.Ptr, cb.Ptr, dist);
        }

        public int EDwithin(TCBuffer temp2, double dist)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EdwithinTcbufferTcbuffer(this.Ptr, temp2.Ptr, dist);
        }

        public int EEqual(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.EverEqTcbufferCbuffer(this.Ptr, cb.Ptr);
        }

        public int EEqual(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTcbufferTcbuffer(this.Ptr, temp2.Ptr);
        }

        public int EIntersects(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EintersectsTcbufferGeo(this.Ptr, gs.Ptr);
        }

        public int EIntersects(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.EintersectsTcbufferCbuffer(this.Ptr, cb.Ptr);
        }

        public int EIntersects(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EintersectsTcbufferTcbuffer(this.Ptr, temp2.Ptr);
        }

        public int ENotEqual(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.EverNeTcbufferCbuffer(this.Ptr, cb.Ptr);
        }

        public int ENotEqual(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTcbufferTcbuffer(this.Ptr, temp2.Ptr);
        }

        public int EOverlaps(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.EverOverlapsTcbufferStbox(this.Ptr, bbox.Ptr);
        }

        public int EOverlaps(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverOverlapsTcbufferTcbuffer(this.Ptr, temp2.Ptr);
        }

        public int ETouches(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EtouchesTcbufferGeo(this.Ptr, gs.Ptr);
        }

        public int ETouches(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.EtouchesTcbufferCbuffer(this.Ptr, cb.Ptr);
        }

        public int ETouches(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EtouchesTcbufferTcbuffer(this.Ptr, temp2.Ptr);
        }

        public CBuffer? EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapCBuffer(Meos.TcbufferEndValue(this.Ptr));
        }

        public Temporal? Expand(double dist)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TcbufferExpand(this.Ptr, dist));
        }

        public bool Left(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.LeftTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Temporal? Make(Temporal tfloat)
        {
            using var _held = MEOSHold.Of(this, tfloat);

            return MEOSFactory.WrapTemporal(Meos.TcbufferMake(this.Ptr, tfloat.Ptr));
        }

        public double Mindistance(TCBuffer temp2, double threshold)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.MindistanceTcbufferTcbuffer(this.Ptr, temp2.Ptr, threshold);
        }

        public Temporal? MinusGeometry(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TcbufferMinusGeom(this.Ptr, gs.Ptr));
        }

        public Temporal? MinusStbox(STBox bbox, bool border_inc)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return MEOSFactory.WrapTemporal(Meos.TcbufferMinusStbox(this.Ptr, bbox.Ptr, border_inc));
        }

        public Temporal? MinusValue(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapTemporal(Meos.TcbufferMinusCbuffer(this.Ptr, cb.Ptr));
        }

        public double Nad(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.NadTcbufferCbuffer(this.Ptr, cb.Ptr);
        }

        public double Nad(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.NadTcbufferGeo(this.Ptr, gs.Ptr);
        }

        public double Nad(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.NadTcbufferStbox(this.Ptr, bbox.Ptr);
        }

        public double Nad(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.NadTcbufferTcbuffer(this.Ptr, temp2.Ptr);
        }

        public Temporal? Nai(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapTemporal(Meos.NaiTcbufferCbuffer(this.Ptr, cb.Ptr));
        }

        public Temporal? Nai(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.NaiTcbufferGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? Nai(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.NaiTcbufferTcbuffer(this.Ptr, temp2.Ptr));
        }

        public bool Overabove(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OveraboveTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overafter(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverafterTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overbefore(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbeforeTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overbelow(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbelowTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overlaps(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverlapsTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overleft(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverleftTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overright(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverrightTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Set? Points()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.TcbufferPoints(this.Ptr));
        }

        public Set? Radius()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.TcbufferRadius(this.Ptr));
        }

        public bool Right(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.RightTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Temporal? Rotate(double angle, double x0, double y0)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TcbufferRotate(this.Ptr, angle, x0, y0));
        }

        public Temporal? RotateZ(double angle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TcbufferRotateZ(this.Ptr, angle));
        }

        public bool Same(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.SameTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Geo? ShortestLine(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapGeo(Meos.ShortestlineTcbufferCbuffer(this.Ptr, cb.Ptr));
        }

        public Geo? ShortestLine(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapGeo(Meos.ShortestlineTcbufferGeo(this.Ptr, gs.Ptr));
        }

        public Geo? ShortestLine(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapGeo(Meos.ShortestlineTcbufferTcbuffer(this.Ptr, temp2.Ptr));
        }

        public double SpaceTimeVolume()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TcbufferSpaceTimeVolume(this.Ptr);
        }

        public CBuffer? StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapCBuffer(Meos.TcbufferStartValue(this.Ptr));
        }

        public Temporal? TContains(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TcontainsTcbufferGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? TContains(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapTemporal(Meos.TcontainsTcbufferCbuffer(this.Ptr, cb.Ptr));
        }

        public Temporal? TContains(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TcontainsTcbufferTcbuffer(this.Ptr, temp2.Ptr));
        }

        public Temporal? TCovers(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TcoversTcbufferGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? TCovers(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapTemporal(Meos.TcoversTcbufferCbuffer(this.Ptr, cb.Ptr));
        }

        public Temporal? TCovers(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TcoversTcbufferTcbuffer(this.Ptr, temp2.Ptr));
        }

        public Temporal? TDisjoint(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TdisjointTcbufferGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? TDisjoint(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapTemporal(Meos.TdisjointTcbufferCbuffer(this.Ptr, cb.Ptr));
        }

        public Temporal? TDisjoint(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TdisjointTcbufferTcbuffer(this.Ptr, temp2.Ptr));
        }

        public Temporal? TDistance(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTcbufferCbuffer(this.Ptr, cb.Ptr));
        }

        public Temporal? TDistance(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTcbufferGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? TDistance(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTcbufferTcbuffer(this.Ptr, temp2.Ptr));
        }

        public Temporal? TDwithin(Geometry gs, double dist)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TdwithinTcbufferGeo(this.Ptr, gs.Ptr, dist));
        }

        public Temporal? TDwithin(CBuffer cb, double dist)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapTemporal(Meos.TdwithinTcbufferCbuffer(this.Ptr, cb.Ptr, dist));
        }

        public Temporal? TDwithin(TCBuffer temp2, double dist)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TdwithinTcbufferTcbuffer(this.Ptr, temp2.Ptr, dist));
        }

        public Temporal? TEqual(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapTemporal(Meos.TeqTcbufferCbuffer(this.Ptr, cb.Ptr));
        }

        public Temporal? TEqual(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? TIntersects(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TintersectsTcbufferGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? TIntersects(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapTemporal(Meos.TintersectsTcbufferCbuffer(this.Ptr, cb.Ptr));
        }

        public Temporal? TIntersects(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TintersectsTcbufferTcbuffer(this.Ptr, temp2.Ptr));
        }

        public Temporal? TNotEqual(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapTemporal(Meos.TneTcbufferCbuffer(this.Ptr, cb.Ptr));
        }

        public Temporal? TNotEqual(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? TTouches(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TtouchesTcbufferGeo(this.Ptr, gs.Ptr));
        }

        public Temporal? TTouches(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapTemporal(Meos.TtouchesTcbufferCbuffer(this.Ptr, cb.Ptr));
        }

        public Temporal? TTouches(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TtouchesTcbufferTcbuffer(this.Ptr, temp2.Ptr));
        }

        public Geo? ToGeomeas()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.TcbufferToGeomeas(this.Ptr));
        }

        public Temporal? ToTfloat()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TcbufferToTfloat(this.Ptr));
        }

        public Temporal? ToTgeogpoint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TcbufferToTgeogpoint(this.Ptr));
        }

        public Temporal? ToTgeompoint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TcbufferToTgeompoint(this.Ptr));
        }

        public Temporal? Translate(double deltax, double deltay)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TcbufferTranslate(this.Ptr, deltax, deltay));
        }

        public Geo? TraversedArea(bool unary_union)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.TcbufferTraversedArea(this.Ptr, unary_union));
        }

        public (SpanSet?[], CBuffer?[]) Unnest()
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.TcbufferUnnest(this.Ptr);

            return (MEOSFactory.WrapSpanSetArray(_answered.Item1), MEOSFactory.WrapCBufferArray(_answered.Item2));
        }

        public CBuffer? Value()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapCBuffer(Meos.TcbufferValue(this.Ptr));
        }

        public CBuffer? ValueAtTimestamp(DateTime t, bool strict)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _value = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TcbufferValueAtTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t), strict, _value))
                {
                    return null;
                }

                return MEOSFactory.WrapCBuffer(Marshal.ReadIntPtr(_value));
            }
            finally
            {
                Marshal.FreeHGlobal(_value);
            }
        }

        public CBuffer? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TcbufferValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return MEOSFactory.WrapCBuffer(Marshal.ReadIntPtr(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public CBuffer?[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapCBufferArray(Meos.TcbufferValues(this.Ptr));
        }

        public static Temporal? AppendInstantAgg(TCBuffer[] values, string interp, double maxdist, Interval maxt)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _maxt = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(maxt, _maxt, false);
                IntPtr _state = IntPtr.Zero;
                foreach (var _v in values)
                {
                    _state = Meos.TemporalAppTinstTransfn(_state, _v.Ptr, Meos.InterptypeFromString(interp), maxdist, _maxt);
                }

                return MEOSFactory.WrapTemporal(Meos.TemporalAppendFinalfn(_state));
            }
            finally
            {
                Marshal.FreeHGlobal(_maxt);
            }
        }

        public static Temporal? AppendSequenceAgg(TCBuffer[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalAppTseqTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalAppendFinalfn(_state));
        }

        public static Temporal? FromBaseTemp(CBuffer cb, Temporal temp)
        {
            using var _held = MEOSHold.Of(cb, temp);

            return MEOSFactory.WrapTemporal(Meos.TcbufferFromBaseTemp(cb.Ptr, temp.Ptr));
        }

        public static Temporal? FromEWKB(byte[] wkb)
            => Temporal.FromBinary(wkb);

        public static Temporal? FromEWKT(string str)
            => TCBuffer.FromText(str);

        public static Temporal? FromHexEWKB(string hexwkb)
            => Temporal.FromHexWKB(hexwkb);

        public static Temporal? FromMFJSON(string mfjson)
            => MEOSFactory.WrapTemporal(Meos.TcbufferFromMfjson(mfjson));

        public static Temporal? FromText(string str)
            => MEOSFactory.WrapTemporal(Meos.TcbufferIn(str));

        public static Temporal? MergeAgg(TCBuffer[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalMergeTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? TCount(TCBuffer[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalTcountTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static TemporalStats? TemporalStats(TCBuffer[] values, int nbins)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalStatsTransfn(_state, _v.Ptr, nbins);
            }

            return MEOSFactory.WrapTemporalStats(Meos.TemporalStatsFinalfn(_state));
        }

        public static NDStats? TspatialStats(TCBuffer[] values, int nbins)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TspatialStatsTransfn(_state, _v.Ptr, nbins);
            }

            return MEOSFactory.WrapNDStats(Meos.TspatialStatsFinalfn(_state));
        }

        public static Temporal? WCount(TCBuffer[] values, Interval interv)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _interv = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(interv, _interv, false);
                IntPtr _state = IntPtr.Zero;
                foreach (var _v in values)
                {
                    _state = Meos.TemporalWcountTransfn(_state, _v.Ptr, _interv);
                }

                return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
            }
            finally
            {
                Marshal.FreeHGlobal(_interv);
            }
        }

    }
}
