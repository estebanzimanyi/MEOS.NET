#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The GeogSet class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class GeogSet : GeoSet
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal GeogSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public bool Contained(GeogSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainedSetSet(this.Ptr, s2.Ptr);
        }

        public bool Contains(GeogSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainsSetSet(this.Ptr, s2.Ptr);
        }

        public bool Contains(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.ContainsSetGeo(this.Ptr, gs.Ptr);
        }

        public double Distance(GeogSet s2, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.DistanceGeosetGeoset(this.Ptr, s2.Ptr, spheroid);
        }

        public double Distance(Geography gs, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.DistanceSetGeo(this.Ptr, gs.Ptr, spheroid);
        }

        public Set? Intersection(GeogSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.IntersectionSetSet(this.Ptr, s2.Ptr));
        }

        public Set? Intersection(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapSet(Meos.IntersectionSetGeo(this.Ptr, gs.Ptr));
        }

        public Set? Minus(GeogSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.MinusSetSet(this.Ptr, s2.Ptr));
        }

        public Set? Minus(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapSet(Meos.MinusSetGeo(this.Ptr, gs.Ptr));
        }

        public bool Overlaps(GeogSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverlapsSetSet(this.Ptr, s2.Ptr);
        }

        public Set? ToGeomset()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.GeogsetToGeomset(this.Ptr));
        }

        public Set? Union(GeogSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.UnionSetSet(this.Ptr, s2.Ptr));
        }

        public Set? Union(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapSet(Meos.UnionSetGeo(this.Ptr, gs.Ptr));
        }

        public static Set? FromEWKB(byte[] wkb)
            => Set.FromBinary(wkb);

        public static Set? FromEWKT(string str)
            => GeogSet.FromText(str);

        public static Set? FromHexEWKB(string hexwkb)
            => Set.FromHexWKB(hexwkb);

        public static Set? FromText(string str)
            => MEOSFactory.WrapSet(Meos.GeogsetIn(str));

    }
}
