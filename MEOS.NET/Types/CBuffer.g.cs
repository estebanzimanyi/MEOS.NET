#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The CBuffer class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class CBuffer : Value
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal CBuffer(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int AContains(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcontainsCbufferTcbuffer(this.Ptr, temp.Ptr);
        }

        public int ACovers(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcoversCbufferTcbuffer(this.Ptr, temp.Ptr);
        }

        public int ADisjoint(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdisjointCbufferTcbuffer(this.Ptr, temp.Ptr);
        }

        public int ADwithin(TCBuffer temp, double dist)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdwithinCbufferTcbuffer(this.Ptr, temp.Ptr, dist);
        }

        public int AEqual(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysEqCbufferTcbuffer(this.Ptr, temp.Ptr);
        }

        public int AIntersects(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AintersectsCbufferTcbuffer(this.Ptr, temp.Ptr);
        }

        public int ANotEqual(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysNeCbufferTcbuffer(this.Ptr, temp.Ptr);
        }

        public int ATouches(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AtouchesCbufferTcbuffer(this.Ptr, temp.Ptr);
        }

        public byte[]? AsBinary(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.CbufferAsWkb(this.Ptr, variant, _size_out);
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
                IntPtr _bytes = Meos.CbufferAsEwkb(this.Ptr, variant, _size_out);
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

            return Meos.CbufferAsEwkt(this.Ptr, maxdd);
        }

        public string AsHexEWKB(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.CbufferAsHexewkb(this.Ptr, variant);
        }

        public string AsHexWKB(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.CbufferAsHexwkb(this.Ptr, variant);
        }

        public string AsText(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.CbufferAsText(this.Ptr, maxdd);
        }

        public int Cmp(CBuffer cb2)
        {
            using var _held = MEOSHold.Of(this, cb2);

            return Meos.CbufferCmp(this.Ptr, cb2.Ptr);
        }

        public bool Contained(CBufferSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedCbufferSet(this.Ptr, s.Ptr);
        }

        public int Contains(CBuffer cb2)
        {
            using var _held = MEOSHold.Of(this, cb2);

            return Meos.ContainsCbufferCbuffer(this.Ptr, cb2.Ptr);
        }

        public CBuffer? Copy()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapCBuffer(Meos.CbufferCopy(this.Ptr));
        }

        public int Covers(CBuffer cb2)
        {
            using var _held = MEOSHold.Of(this, cb2);

            return Meos.CoversCbufferCbuffer(this.Ptr, cb2.Ptr);
        }

        public int Disjoint(CBuffer cb2)
        {
            using var _held = MEOSHold.Of(this, cb2);

            return Meos.DisjointCbufferCbuffer(this.Ptr, cb2.Ptr);
        }

        public double Distance(CBuffer cb2)
        {
            using var _held = MEOSHold.Of(this, cb2);

            return Meos.DistanceCbufferCbuffer(this.Ptr, cb2.Ptr);
        }

        public double Distance(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.DistanceCbufferGeo(this.Ptr, gs.Ptr);
        }

        public double Distance(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.DistanceCbufferStbox(this.Ptr, bbox.Ptr);
        }

        public int Dwithin(CBuffer cb2, double dist)
        {
            using var _held = MEOSHold.Of(this, cb2);

            return Meos.DwithinCbufferCbuffer(this.Ptr, cb2.Ptr, dist);
        }

        public int EContains(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcontainsCbufferTcbuffer(this.Ptr, temp.Ptr);
        }

        public int ECovers(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcoversCbufferTcbuffer(this.Ptr, temp.Ptr);
        }

        public int EDisjoint(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdisjointCbufferTcbuffer(this.Ptr, temp.Ptr);
        }

        public int EDwithin(TCBuffer temp, double dist)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdwithinCbufferTcbuffer(this.Ptr, temp.Ptr, dist);
        }

        public int EEqual(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverEqCbufferTcbuffer(this.Ptr, temp.Ptr);
        }

        public int EIntersects(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EintersectsCbufferTcbuffer(this.Ptr, temp.Ptr);
        }

        public int ENotEqual(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverNeCbufferTcbuffer(this.Ptr, temp.Ptr);
        }

        public int ETouches(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EtouchesCbufferTcbuffer(this.Ptr, temp.Ptr);
        }

        public bool Eq(CBuffer cb2)
        {
            using var _held = MEOSHold.Of(this, cb2);

            return Meos.CbufferEq(this.Ptr, cb2.Ptr);
        }

        public bool Ge(CBuffer cb2)
        {
            using var _held = MEOSHold.Of(this, cb2);

            return Meos.CbufferGe(this.Ptr, cb2.Ptr);
        }

        public bool Gt(CBuffer cb2)
        {
            using var _held = MEOSHold.Of(this, cb2);

            return Meos.CbufferGt(this.Ptr, cb2.Ptr);
        }

        public uint Hash()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.CbufferHash(this.Ptr);
        }

        public ulong HashExtended(ulong seed)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.CbufferHashExtended(this.Ptr, seed);
        }

        public Set? Intersection(CBufferSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.IntersectionCbufferSet(this.Ptr, s.Ptr));
        }

        public int Intersects(CBuffer cb2)
        {
            using var _held = MEOSHold.Of(this, cb2);

            return Meos.IntersectsCbufferCbuffer(this.Ptr, cb2.Ptr);
        }

        public bool Le(CBuffer cb2)
        {
            using var _held = MEOSHold.Of(this, cb2);

            return Meos.CbufferLe(this.Ptr, cb2.Ptr);
        }

        public bool Lt(CBuffer cb2)
        {
            using var _held = MEOSHold.Of(this, cb2);

            return Meos.CbufferLt(this.Ptr, cb2.Ptr);
        }

        public int MemSize()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.CbufferMemSize(this.Ptr);
        }

        public Set? Minus(CBufferSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.MinusCbufferSet(this.Ptr, s.Ptr));
        }

        public bool Ne(CBuffer cb2)
        {
            using var _held = MEOSHold.Of(this, cb2);

            return Meos.CbufferNe(this.Ptr, cb2.Ptr);
        }

        public Geo? Point()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.CbufferPoint(this.Ptr));
        }

        public double Radius()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.CbufferRadius(this.Ptr);
        }

        public CBuffer? Round(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapCBuffer(Meos.CbufferRound(this.Ptr, maxdd));
        }

        public int SRID()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.CbufferSrid(this.Ptr);
        }

        public CBuffer? SetSRID(int srid)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapCBuffer(Meos.CbufferSetSrid(this.Ptr, srid));
        }

        public Temporal? TContains(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcontainsCbufferTcbuffer(this.Ptr, temp.Ptr));
        }

        public Temporal? TCovers(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcoversCbufferTcbuffer(this.Ptr, temp.Ptr));
        }

        public Temporal? TDisjoint(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdisjointCbufferTcbuffer(this.Ptr, temp.Ptr));
        }

        public Temporal? TDwithin(TCBuffer temp, double dist)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdwithinCbufferTcbuffer(this.Ptr, temp.Ptr, dist));
        }

        public Temporal? TEqual(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TeqCbufferTcbuffer(this.Ptr, temp.Ptr));
        }

        public Temporal? TIntersects(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TintersectsCbufferTcbuffer(this.Ptr, temp.Ptr));
        }

        public Temporal? TNotEqual(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TneCbufferTcbuffer(this.Ptr, temp.Ptr));
        }

        public Temporal? TTouches(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TtouchesCbufferTcbuffer(this.Ptr, temp.Ptr));
        }

        public Geo? ToGeog()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.CbufferToGeog(this.Ptr));
        }

        public Geo? ToGeom()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.CbufferToGeom(this.Ptr));
        }

        public Set? ToSet()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.CbufferToSet(this.Ptr));
        }

        public STBox? ToStbox()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBox(Meos.CbufferToStbox(this.Ptr));
        }

        public int Touches(CBuffer cb2)
        {
            using var _held = MEOSHold.Of(this, cb2);

            return Meos.TouchesCbufferCbuffer(this.Ptr, cb2.Ptr);
        }

        public CBuffer? Transform(int srid)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapCBuffer(Meos.CbufferTransform(this.Ptr, srid));
        }

        public CBuffer? TransformPipeline(string pipelinestr, int srid, bool is_forward)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapCBuffer(Meos.CbufferTransformPipeline(this.Ptr, pipelinestr, srid, is_forward));
        }

        public Set? Union(CBufferSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.UnionCbufferSet(this.Ptr, s.Ptr));
        }

        public static byte[] AsEWKTArray(CBuffer[] cbarr, int maxdd)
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
                return Meos.CbufferarrAsEwkt(_cbarr.AddrOfPinnedObject(), cbarr.Length, maxdd);
            }
            finally
            {
                _cbarr.Free();
            }
        }

        public static byte[] AsTextArray(CBuffer[] cbarr, int maxdd)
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
                return Meos.CbufferarrAsText(_cbarr.AddrOfPinnedObject(), cbarr.Length, maxdd);
            }
            finally
            {
                _cbarr.Free();
            }
        }

        public static CBuffer? FromBinary(byte[] wkb)
        {
            GCHandle _wkb = GCHandle.Alloc(wkb, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapCBuffer(Meos.CbufferFromWkb(_wkb.AddrOfPinnedObject(), (ulong) wkb.Length));
            }
            finally
            {
                _wkb.Free();
            }
        }

        public static CBuffer? FromEWKB(byte[] wkb)
            => CBuffer.FromBinary(wkb);

        public static CBuffer? FromEWKT(string str)
            => CBuffer.FromText(str);

        public static CBuffer? FromHexEWKB(string hexwkb)
            => CBuffer.FromHexWKB(hexwkb);

        public static CBuffer? FromHexWKB(string hexwkb)
            => MEOSFactory.WrapCBuffer(Meos.CbufferFromHexwkb(hexwkb));

        public static CBuffer? FromText(string str)
            => MEOSFactory.WrapCBuffer(Meos.CbufferIn(str));

        public static CBuffer? Make(Geo point, double radius)
        {
            using var _held = MEOSHold.Of(point);

            return MEOSFactory.WrapCBuffer(Meos.CbufferMake(point.Ptr, radius));
        }

        public static Set? SetUnionAgg(CBuffer[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.CbufferUnionTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapSet(Meos.SetUnionFinalfn(_state));
        }

    }
}
