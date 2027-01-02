#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>Temporal types carrying an STBox spatial bounding box.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TSpatial : Temporal
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TSpatial(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public bool Above(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AboveTspatialStbox(this.Ptr, bbox.Ptr);
        }

        public bool Above(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AboveTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Adjacent(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AdjacentTspatialStbox(this.Ptr, bbox.Ptr);
        }

        public bool Adjacent(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdjacentTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool After(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AfterTspatialStbox(this.Ptr, bbox.Ptr);
        }

        public bool After(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AfterTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public byte[]? AsEWKB(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.TspatialAsEwkb(this.Ptr, variant, _size_out);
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

            return Meos.TspatialAsEwkt(this.Ptr, maxdd);
        }

        public string AsHexEWKB(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TspatialAsHexewkb(this.Ptr, variant);
        }

        public new string AsText(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TspatialAsText(this.Ptr, maxdd);
        }

        public bool Back(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.BackTspatialStbox(this.Ptr, bbox.Ptr);
        }

        public bool Back(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BackTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Before(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.BeforeTspatialStbox(this.Ptr, bbox.Ptr);
        }

        public bool Before(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BeforeTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Below(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.BelowTspatialStbox(this.Ptr, bbox.Ptr);
        }

        public bool Below(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BelowTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Contained(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.ContainedTspatialStbox(this.Ptr, bbox.Ptr);
        }

        public bool Contained(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainedTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Contains(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.ContainsTspatialStbox(this.Ptr, bbox.Ptr);
        }

        public bool Contains(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainsTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Front(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.FrontTspatialStbox(this.Ptr, bbox.Ptr);
        }

        public bool Front(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.FrontTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Left(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.LeftTspatialStbox(this.Ptr, bbox.Ptr);
        }

        public bool Left(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.LeftTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overabove(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OveraboveTspatialStbox(this.Ptr, bbox.Ptr);
        }

        public bool Overabove(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OveraboveTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overafter(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverafterTspatialStbox(this.Ptr, bbox.Ptr);
        }

        public bool Overafter(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverafterTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overback(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverbackTspatialStbox(this.Ptr, bbox.Ptr);
        }

        public bool Overback(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbackTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overbefore(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverbeforeTspatialStbox(this.Ptr, bbox.Ptr);
        }

        public bool Overbefore(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbeforeTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overbelow(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverbelowTspatialStbox(this.Ptr, bbox.Ptr);
        }

        public bool Overbelow(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbelowTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overfront(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverfrontTspatialStbox(this.Ptr, bbox.Ptr);
        }

        public bool Overfront(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverfrontTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overlaps(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverlapsTspatialStbox(this.Ptr, bbox.Ptr);
        }

        public bool Overlaps(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverlapsTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overleft(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverleftTspatialStbox(this.Ptr, bbox.Ptr);
        }

        public bool Overleft(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverleftTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Overright(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverrightTspatialStbox(this.Ptr, bbox.Ptr);
        }

        public bool Overright(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverrightTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public bool Right(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.RightTspatialStbox(this.Ptr, bbox.Ptr);
        }

        public bool Right(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.RightTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public int SRID()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TspatialSrid(this.Ptr);
        }

        public bool Same(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.SameTspatialStbox(this.Ptr, bbox.Ptr);
        }

        public bool Same(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.SameTspatialTspatial(this.Ptr, temp2.Ptr);
        }

        public Temporal? SetSRID(int srid)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TspatialSetSrid(this.Ptr, srid));
        }

        public STBox? ToStbox()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBox(Meos.TspatialToStbox(this.Ptr));
        }

        public Temporal? Transform(int srid)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TspatialTransform(this.Ptr, srid));
        }

        public Temporal? TransformPipeline(string pipelinestr, int srid, bool is_forward)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TspatialTransformPipeline(this.Ptr, pipelinestr, srid, is_forward));
        }

        public static byte[] AsEWKTArray(Temporal[] temparr, int maxdd)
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
                return Meos.TspatialarrAsEwkt(_temparr.AddrOfPinnedObject(), temparr.Length, maxdd);
            }
            finally
            {
                _temparr.Free();
            }
        }

        public new static byte[] AsTextArray(Temporal[] temparr, int maxdd)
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
                return Meos.TspatialarrAsText(_temparr.AddrOfPinnedObject(), temparr.Length, maxdd);
            }
            finally
            {
                _temparr.Free();
            }
        }

    }
}
