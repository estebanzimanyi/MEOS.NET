#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>Point-cloud x time box (bbox of TPCPoint and TPCPatch).</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TPCBox : Box
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TPCBox(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int AOverlaps(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsTpcboxTpcpoint(this.Ptr, temp.Ptr);
        }

        public int AOverlaps(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsTpcboxTpcpatch(this.Ptr, temp.Ptr);
        }

        public bool Above(TPCBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.AboveTpcboxTpcbox(this.Ptr, box2.Ptr);
        }

        public bool Above(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AboveTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Above(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AboveTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Above(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AboveTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Adjacent(TPCBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.AdjacentTpcboxTpcbox(this.Ptr, box2.Ptr);
        }

        public bool Adjacent(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Adjacent(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Adjacent(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool After(TPCBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.AfterTpcboxTpcbox(this.Ptr, box2.Ptr);
        }

        public bool After(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool After(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool After(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public byte[]? AsBinary(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.TpcboxAsWkb(this.Ptr, variant, _size_out);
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

        public byte[]? AsEWKB(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.TpcboxAsEwkb(this.Ptr, variant, _size_out);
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

            return Meos.TpcboxOut(this.Ptr, maxdd);
        }

        public string AsHexEWKB(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TpcboxAsHexewkb(this.Ptr, variant);
        }

        public string AsHexWKB(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TpcboxAsHexwkb(this.Ptr, variant);
        }

        public string AsText(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TpcboxAsText(this.Ptr, maxdd);
        }

        public bool Back(TPCBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.BackTpcboxTpcbox(this.Ptr, box2.Ptr);
        }

        public bool Back(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BackTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Back(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BackTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Back(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BackTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Before(TPCBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.BeforeTpcboxTpcbox(this.Ptr, box2.Ptr);
        }

        public bool Before(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Before(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Before(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Below(TPCBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.BelowTpcboxTpcbox(this.Ptr, box2.Ptr);
        }

        public bool Below(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BelowTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Below(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BelowTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Below(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BelowTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public int Cmp(TPCBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.TpcboxCmp(this.Ptr, box2.Ptr);
        }

        public bool Contained(TPCBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.ContainedTpcboxTpcbox(this.Ptr, box2.Ptr);
        }

        public bool Contained(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Contained(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Contained(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Contains(TPCBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.ContainsTpcboxTpcbox(this.Ptr, box2.Ptr);
        }

        public bool Contains(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Contains(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Contains(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public TPCBox? Copy()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTPCBox(Meos.TpcboxCopy(this.Ptr));
        }

        public int EOverlaps(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsTpcboxTpcpoint(this.Ptr, temp.Ptr);
        }

        public int EOverlaps(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsTpcboxTpcpatch(this.Ptr, temp.Ptr);
        }

        public bool Eq(TPCBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.TpcboxEq(this.Ptr, box2.Ptr);
        }

        public bool Front(TPCBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.FrontTpcboxTpcbox(this.Ptr, box2.Ptr);
        }

        public bool Front(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.FrontTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Front(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.FrontTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Front(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.FrontTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Ge(TPCBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.TpcboxGe(this.Ptr, box2.Ptr);
        }

        public bool Geodetic()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TpcboxGeodetic(this.Ptr);
        }

        public bool Gt(TPCBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.TpcboxGt(this.Ptr, box2.Ptr);
        }

        public bool HasT()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TpcboxHast(this.Ptr);
        }

        public bool HasX()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TpcboxHasx(this.Ptr);
        }

        public bool HasZ()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TpcboxHasz(this.Ptr);
        }

        public TPCBox? Intersection(TPCBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return MEOSFactory.WrapTPCBox(Meos.IntersectionTpcboxTpcbox(this.Ptr, box2.Ptr));
        }

        public bool Le(TPCBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.TpcboxLe(this.Ptr, box2.Ptr);
        }

        public bool Left(TPCBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.LeftTpcboxTpcbox(this.Ptr, box2.Ptr);
        }

        public bool Left(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.LeftTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Left(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.LeftTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Left(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.LeftTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Lt(TPCBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.TpcboxLt(this.Ptr, box2.Ptr);
        }

        public double Nad(TPCBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.NadTpcboxTpcbox(this.Ptr, box2.Ptr);
        }

        public bool Ne(TPCBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.TpcboxNe(this.Ptr, box2.Ptr);
        }

        public bool Overabove(TPCBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.OveraboveTpcboxTpcbox(this.Ptr, box2.Ptr);
        }

        public bool Overabove(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OveraboveTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Overabove(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OveraboveTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Overabove(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OveraboveTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Overafter(TPCBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.OverafterTpcboxTpcbox(this.Ptr, box2.Ptr);
        }

        public bool Overafter(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Overafter(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Overafter(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Overback(TPCBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.OverbackTpcboxTpcbox(this.Ptr, box2.Ptr);
        }

        public bool Overback(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbackTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Overback(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbackTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Overback(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbackTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Overbefore(TPCBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.OverbeforeTpcboxTpcbox(this.Ptr, box2.Ptr);
        }

        public bool Overbefore(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Overbefore(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Overbefore(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Overbelow(TPCBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.OverbelowTpcboxTpcbox(this.Ptr, box2.Ptr);
        }

        public bool Overbelow(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbelowTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Overbelow(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbelowTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Overbelow(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbelowTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Overfront(TPCBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.OverfrontTpcboxTpcbox(this.Ptr, box2.Ptr);
        }

        public bool Overfront(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverfrontTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Overfront(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverfrontTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Overfront(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverfrontTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Overlaps(TPCBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.OverlapsTpcboxTpcbox(this.Ptr, box2.Ptr);
        }

        public bool Overlaps(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Overlaps(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Overlaps(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Overleft(TPCBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.OverleftTpcboxTpcbox(this.Ptr, box2.Ptr);
        }

        public bool Overleft(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverleftTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Overleft(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverleftTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Overleft(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverleftTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Overright(TPCBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.OverrightTpcboxTpcbox(this.Ptr, box2.Ptr);
        }

        public bool Overright(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverrightTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Overright(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverrightTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Overright(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverrightTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public uint Pcid()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TpcboxPcid(this.Ptr);
        }

        public bool Right(TPCBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.RightTpcboxTpcbox(this.Ptr, box2.Ptr);
        }

        public bool Right(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.RightTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Right(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.RightTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Right(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.RightTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public TPCBox? Round(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTPCBox(Meos.TpcboxRound(this.Ptr, maxdd));
        }

        public int SRID()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TpcboxSrid(this.Ptr);
        }

        public bool Same(TPCBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.SameTpcboxTpcbox(this.Ptr, box2.Ptr);
        }

        public bool Same(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Same(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public bool Same(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTpcboxTpointcloud(this.Ptr, temp.Ptr);
        }

        public byte[]? Sortkey()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.TpcboxSortkey(this.Ptr, _size);
                if (_bytes == IntPtr.Zero)
                {
                    return null;
                }

                try
                {
                    byte[] _wkb = new byte[Marshal.ReadInt64(_size)];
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
                Marshal.FreeHGlobal(_size);
            }
        }

        public DateTime? TMax()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TpcboxTmax(this.Ptr, _result))
                {
                    return null;
                }

                return MEOSConvert.ToDateTime(Marshal.ReadInt64(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public bool? TMaxInc()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(1);
            try
            {
                if (!Meos.TpcboxTmaxInc(this.Ptr, _result))
                {
                    return null;
                }

                return Marshal.ReadByte(_result) != 0;
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public DateTime? TMin()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TpcboxTmin(this.Ptr, _result))
                {
                    return null;
                }

                return MEOSConvert.ToDateTime(Marshal.ReadInt64(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public bool? TMinInc()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(1);
            try
            {
                if (!Meos.TpcboxTminInc(this.Ptr, _result))
                {
                    return null;
                }

                return Marshal.ReadByte(_result) != 0;
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public STBox? ToStbox()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBox(Meos.TpcboxToStbox(this.Ptr));
        }

        public TPCBox? Transform(uint pcid)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTPCBox(Meos.TpcboxTransform(this.Ptr, pcid));
        }

        public TPCBox? Union(TPCBox box2, bool strict)
        {
            using var _held = MEOSHold.Of(this, box2);

            return MEOSFactory.WrapTPCBox(Meos.UnionTpcboxTpcbox(this.Ptr, box2.Ptr, strict));
        }

        public double? XMax()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TpcboxXmax(this.Ptr, _result))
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

        public double? XMin()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TpcboxXmin(this.Ptr, _result))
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

        public double? YMax()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TpcboxYmax(this.Ptr, _result))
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

        public double? YMin()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TpcboxYmin(this.Ptr, _result))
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

        public double? ZMax()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TpcboxZmax(this.Ptr, _result))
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

        public double? ZMin()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TpcboxZmin(this.Ptr, _result))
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

        public static TPCBox? FromBinary(byte[] wkb)
        {
            GCHandle _wkb = GCHandle.Alloc(wkb, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTPCBox(Meos.TpcboxFromWkb(_wkb.AddrOfPinnedObject(), (ulong) wkb.Length));
            }
            finally
            {
                _wkb.Free();
            }
        }

        public static TPCBox? FromEWKB(byte[] wkb)
            => TPCBox.FromBinary(wkb);

        public static TPCBox? FromEWKT(string str)
            => TPCBox.FromText(str);

        public static TPCBox? FromHexEWKB(string hexwkb)
            => TPCBox.FromHexWKB(hexwkb);

        public static TPCBox? FromHexWKB(string hexwkb)
            => MEOSFactory.WrapTPCBox(Meos.TpcboxFromHexwkb(hexwkb));

        public static TPCBox? FromText(string str)
            => MEOSFactory.WrapTPCBox(Meos.TpcboxIn(str));

        public static TPCBox? FromTpointcloud(Temporal temp)
        {
            using var _held = MEOSHold.Of(temp);

            return MEOSFactory.WrapTPCBox(Meos.TpointcloudToTpcbox(temp.Ptr));
        }

        public static TPCBox? Make(bool hasx, bool hasz, bool geodetic, uint pcid, double xmin, double xmax, double ymin, double ymax, double zmin, double zmax, Span? period)
        {
            using var _held = MEOSHold.Of(period);

            return MEOSFactory.WrapTPCBox(Meos.TpcboxMake(hasx, hasz, geodetic, pcid, xmin, xmax, ymin, ymax, zmin, zmax, period?.Ptr ?? IntPtr.Zero));
        }

    }
}
