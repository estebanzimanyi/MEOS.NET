#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>Set of spatial values, the types MEOS's spatialset_type admits: its SRID, its bounding box and its spatial text and binary forms.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class SpatialSet : Set
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal SpatialSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public byte[]? AsEWKB(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.SpatialsetAsEwkb(this.Ptr, variant, _size_out);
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

        public string AsEWKT(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.SpatialsetAsEwkt(this.Ptr, maxdd);
        }

        public string AsHexEWKB(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.SpatialsetAsHexewkb(this.Ptr, variant);
        }

        public new string AsText(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.SpatialsetAsText(this.Ptr, maxdd);
        }

        public int SRID()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.SpatialsetSrid(this.Ptr);
        }

        public Set? SetSRID(int srid)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.SpatialsetSetSrid(this.Ptr, srid));
        }

        public Geo? ToGeog()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.SpatialsetToGeog(this.Ptr));
        }

        public Geo? ToGeom()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.SpatialsetToGeom(this.Ptr));
        }

        public STBox? ToStbox()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBox(Meos.SpatialsetToStbox(this.Ptr));
        }

        public Set? Transform(int srid)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.SpatialsetTransform(this.Ptr, srid));
        }

        public Set? TransformPipeline(string pipelinestr, int srid, bool is_forward)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.SpatialsetTransformPipeline(this.Ptr, pipelinestr, srid, is_forward));
        }

    }
}
