#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The NPoint class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class NPoint : Value
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal NPoint(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int AEqual(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysEqNpointTnpoint(this.Ptr, temp.Ptr);
        }

        public int ANotEqual(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysNeNpointTnpoint(this.Ptr, temp.Ptr);
        }

        public byte[]? AsBinary(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.NpointAsWkb(this.Ptr, variant, _size_out);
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
                IntPtr _bytes = Meos.NpointAsEwkb(this.Ptr, variant, _size_out);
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

            return Meos.NpointAsEwkt(this.Ptr, maxdd);
        }

        public string AsHexEWKB(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.NpointAsHexewkb(this.Ptr, variant);
        }

        public string AsHexWKB(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.NpointAsHexwkb(this.Ptr, variant);
        }

        public string AsText(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.NpointAsText(this.Ptr, maxdd);
        }

        public int Cmp(NPoint np2)
        {
            using var _held = MEOSHold.Of(this, np2);

            return Meos.NpointCmp(this.Ptr, np2.Ptr);
        }

        public bool Contained(NPointSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedNpointSet(this.Ptr, s.Ptr);
        }

        public bool ContainedRid(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedRidNpointTnpoint(this.Ptr, temp.Ptr);
        }

        public NPoint? Copy()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapNPoint(Meos.NpointCopy(this.Ptr));
        }

        public int EEqual(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverEqNpointTnpoint(this.Ptr, temp.Ptr);
        }

        public int ENotEqual(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverNeNpointTnpoint(this.Ptr, temp.Ptr);
        }

        public bool Eq(NPoint np2)
        {
            using var _held = MEOSHold.Of(this, np2);

            return Meos.NpointEq(this.Ptr, np2.Ptr);
        }

        public bool Ge(NPoint np2)
        {
            using var _held = MEOSHold.Of(this, np2);

            return Meos.NpointGe(this.Ptr, np2.Ptr);
        }

        public bool Gt(NPoint np2)
        {
            using var _held = MEOSHold.Of(this, np2);

            return Meos.NpointGt(this.Ptr, np2.Ptr);
        }

        public uint Hash()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.NpointHash(this.Ptr);
        }

        public ulong HashExtended(ulong seed)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.NpointHashExtended(this.Ptr, seed);
        }

        public Set? Intersection(NPointSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.IntersectionNpointSet(this.Ptr, s.Ptr));
        }

        public bool Le(NPoint np2)
        {
            using var _held = MEOSHold.Of(this, np2);

            return Meos.NpointLe(this.Ptr, np2.Ptr);
        }

        public bool Lt(NPoint np2)
        {
            using var _held = MEOSHold.Of(this, np2);

            return Meos.NpointLt(this.Ptr, np2.Ptr);
        }

        public Set? Minus(NPointSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.MinusNpointSet(this.Ptr, s.Ptr));
        }

        public bool Ne(NPoint np2)
        {
            using var _held = MEOSHold.Of(this, np2);

            return Meos.NpointNe(this.Ptr, np2.Ptr);
        }

        public double Position()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.NpointPosition(this.Ptr);
        }

        public NPoint? Round(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapNPoint(Meos.NpointRound(this.Ptr, maxdd));
        }

        public long Route()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.NpointRoute(this.Ptr);
        }

        public int SRID()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.NpointSrid(this.Ptr);
        }

        public bool SameRid(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameRidNpointTnpoint(this.Ptr, temp.Ptr);
        }

        public Geo? ToGeog()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.NpointToGeog(this.Ptr));
        }

        public Geo? ToGeompoint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.NpointToGeompoint(this.Ptr));
        }

        public NSegment? ToNsegment()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapNSegment(Meos.NpointToNsegment(this.Ptr));
        }

        public Set? ToSet()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.NpointToSet(this.Ptr));
        }

        public STBox? ToStbox()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBox(Meos.NpointToStbox(this.Ptr));
        }

        public Set? Union(NPointSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.UnionNpointSet(this.Ptr, s.Ptr));
        }

        public static byte[] AsEWKTArray(NPoint[] nparr, int maxdd)
        {
            using var _held = MEOSHold.Of([.. nparr]);

            IntPtr[] _nparrValues = new IntPtr[nparr.Length];
            for (int i = 0; i < nparr.Length; i++)
            {
                _nparrValues[i] = nparr[i].Ptr;
            }

            GCHandle _nparr = GCHandle.Alloc(_nparrValues, GCHandleType.Pinned);
            try
            {
                return Meos.NpointarrAsEwkt(_nparr.AddrOfPinnedObject(), nparr.Length, maxdd);
            }
            finally
            {
                _nparr.Free();
            }
        }

        public static byte[] AsTextArray(NPoint[] nparr, int maxdd)
        {
            using var _held = MEOSHold.Of([.. nparr]);

            IntPtr[] _nparrValues = new IntPtr[nparr.Length];
            for (int i = 0; i < nparr.Length; i++)
            {
                _nparrValues[i] = nparr[i].Ptr;
            }

            GCHandle _nparr = GCHandle.Alloc(_nparrValues, GCHandleType.Pinned);
            try
            {
                return Meos.NpointarrAsText(_nparr.AddrOfPinnedObject(), nparr.Length, maxdd);
            }
            finally
            {
                _nparr.Free();
            }
        }

        public static NPoint? FromBinary(byte[] wkb)
        {
            GCHandle _wkb = GCHandle.Alloc(wkb, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapNPoint(Meos.NpointFromWkb(_wkb.AddrOfPinnedObject(), (ulong) wkb.Length));
            }
            finally
            {
                _wkb.Free();
            }
        }

        public static NPoint? FromEWKB(byte[] wkb)
            => NPoint.FromBinary(wkb);

        public static NPoint? FromEWKT(string str)
            => NPoint.FromText(str);

        public static NPoint? FromGeompoint(Geo gs)
        {
            using var _held = MEOSHold.Of(gs);

            return MEOSFactory.WrapNPoint(Meos.GeompointToNpoint(gs.Ptr));
        }

        public static NPoint? FromGeompointTolerance(Geo gs, double tolerance)
        {
            using var _held = MEOSHold.Of(gs);

            return MEOSFactory.WrapNPoint(Meos.GeompointToNpointTolerance(gs.Ptr, tolerance));
        }

        public static NPoint? FromHexEWKB(string hexwkb)
            => NPoint.FromHexWKB(hexwkb);

        public static NPoint? FromHexWKB(string hexwkb)
            => MEOSFactory.WrapNPoint(Meos.NpointFromHexwkb(hexwkb));

        public static NPoint? FromText(string str)
            => MEOSFactory.WrapNPoint(Meos.NpointIn(str));

        public static NPoint? Make(long rid, double pos)
            => MEOSFactory.WrapNPoint(Meos.NpointMake(rid, pos));

        public static Set? SetUnionAgg(NPoint[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.NpointUnionTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapSet(Meos.SetUnionFinalfn(_state));
        }

    }
}
