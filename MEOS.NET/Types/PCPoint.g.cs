#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The PCPoint class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class PCPoint : Value
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal PCPoint(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int AEqual(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysEqPcpointTpcpoint(this.Ptr, temp.Ptr);
        }

        public int ANotEqual(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysNePcpointTpcpoint(this.Ptr, temp.Ptr);
        }

        public byte[]? AsBinary(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.PcpointAsWkb(this.Ptr, variant, _size_out);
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

        public string AsHexWKB(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PcpointAsHexwkb(this.Ptr, variant);
        }

        public string AsText(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PcpointHexOut(this.Ptr, maxdd);
        }

        public int Cmp(PCPoint pt2)
        {
            using var _held = MEOSHold.Of(this, pt2);

            return Meos.PcpointCmp(this.Ptr, pt2.Ptr);
        }

        public bool Contained(PCPointSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedPcpointSet(this.Ptr, s.Ptr);
        }

        public PCPoint? Copy()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPCPoint(Meos.PcpointCopy(this.Ptr));
        }

        public int EEqual(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverEqPcpointTpcpoint(this.Ptr, temp.Ptr);
        }

        public int ENotEqual(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverNePcpointTpcpoint(this.Ptr, temp.Ptr);
        }

        public bool Eq(PCPoint pt2)
        {
            using var _held = MEOSHold.Of(this, pt2);

            return Meos.PcpointEq(this.Ptr, pt2.Ptr);
        }

        public bool Ge(PCPoint pt2)
        {
            using var _held = MEOSHold.Of(this, pt2);

            return Meos.PcpointGe(this.Ptr, pt2.Ptr);
        }

        public double? GetDim(string name)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _output = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.PcpointGetDim(this.Ptr, name, _output))
                {
                    return null;
                }

                return Marshal.PtrToStructure<double>(_output);
            }
            finally
            {
                Marshal.FreeHGlobal(_output);
            }
        }

        public uint GetPcid()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PcpointGetPcid(this.Ptr);
        }

        public double? GetX()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _output = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.PcpointGetX(this.Ptr, _output))
                {
                    return null;
                }

                return Marshal.PtrToStructure<double>(_output);
            }
            finally
            {
                Marshal.FreeHGlobal(_output);
            }
        }

        public double? GetY()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _output = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.PcpointGetY(this.Ptr, _output))
                {
                    return null;
                }

                return Marshal.PtrToStructure<double>(_output);
            }
            finally
            {
                Marshal.FreeHGlobal(_output);
            }
        }

        public double? GetZ()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _output = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.PcpointGetZ(this.Ptr, _output))
                {
                    return null;
                }

                return Marshal.PtrToStructure<double>(_output);
            }
            finally
            {
                Marshal.FreeHGlobal(_output);
            }
        }

        public bool Gt(PCPoint pt2)
        {
            using var _held = MEOSHold.Of(this, pt2);

            return Meos.PcpointGt(this.Ptr, pt2.Ptr);
        }

        public uint Hash()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PcpointHash(this.Ptr);
        }

        public ulong HashExtended(ulong seed)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PcpointHashExtended(this.Ptr, seed);
        }

        public Set? Intersection(PCPointSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.IntersectionPcpointSet(this.Ptr, s.Ptr));
        }

        public bool Le(PCPoint pt2)
        {
            using var _held = MEOSHold.Of(this, pt2);

            return Meos.PcpointLe(this.Ptr, pt2.Ptr);
        }

        public bool Lt(PCPoint pt2)
        {
            using var _held = MEOSHold.Of(this, pt2);

            return Meos.PcpointLt(this.Ptr, pt2.Ptr);
        }

        public int MemSize()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PcpointMemSize(this.Ptr);
        }

        public Set? Minus(PCPointSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.MinusPcpointSet(this.Ptr, s.Ptr));
        }

        public bool Ne(PCPoint pt2)
        {
            using var _held = MEOSHold.Of(this, pt2);

            return Meos.PcpointNe(this.Ptr, pt2.Ptr);
        }

        public int SRID()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PcpointSrid(this.Ptr);
        }

        public Temporal? TEqual(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TeqPcpointTpcpoint(this.Ptr, temp.Ptr));
        }

        public Temporal? TNotEqual(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TnePcpointTpcpoint(this.Ptr, temp.Ptr));
        }

        public Set? ToSet()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.PcpointToSet(this.Ptr));
        }

        public TPCBox? ToTpcbox()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTPCBox(Meos.PcpointToTpcbox(this.Ptr));
        }

        public PCPoint? Transform(uint pcid)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPCPoint(Meos.PcpointTransform(this.Ptr, pcid));
        }

        public Set? Union(PCPointSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.UnionPcpointSet(this.Ptr, s.Ptr));
        }

        public static PCPoint? FromBinary(byte[] wkb)
        {
            GCHandle _wkb = GCHandle.Alloc(wkb, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapPCPoint(Meos.PcpointFromWkb(_wkb.AddrOfPinnedObject(), (ulong) wkb.Length));
            }
            finally
            {
                _wkb.Free();
            }
        }

        public static PCPoint? FromHexWKB(string hexwkb)
            => MEOSFactory.WrapPCPoint(Meos.PcpointFromHexwkb(hexwkb));

        public static PCPoint? FromText(string str)
            => MEOSFactory.WrapPCPoint(Meos.PcpointHexIn(str));

        public static PCPoint? Make(uint pcid, double[] values)
        {
            GCHandle _values = GCHandle.Alloc(values, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapPCPoint(Meos.PcpointMake(pcid, _values.AddrOfPinnedObject(), values.Length));
            }
            finally
            {
                _values.Free();
            }
        }

        public static Set? SetUnionAgg(PCPoint[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.PcpointUnionTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapSet(Meos.SetUnionFinalfn(_state));
        }

    }
}
