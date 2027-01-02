#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The PoseChain class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class PoseChain : Value
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal PoseChain(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int AEqual(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysEqPosechainTposechain(this.Ptr, temp.Ptr);
        }

        public int ANotEqual(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysNePosechainTposechain(this.Ptr, temp.Ptr);
        }

        public PoseChain? Append(Pose pose)
        {
            using var _held = MEOSHold.Of(this, pose);

            return MEOSFactory.WrapPoseChain(Meos.PosechainAppend(this.Ptr, pose.Ptr));
        }

        public byte[]? AsBinary(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.PosechainAsWkb(this.Ptr, variant, _size_out);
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
                IntPtr _bytes = Meos.PosechainAsEwkb(this.Ptr, variant, _size_out);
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

            return Meos.PosechainAsEwkt(this.Ptr, maxdd);
        }

        public string AsHexEWKB(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PosechainAsHexewkb(this.Ptr, variant);
        }

        public string AsHexWKB(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PosechainAsHexwkb(this.Ptr, variant);
        }

        public string AsText(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PosechainAsText(this.Ptr, maxdd);
        }

        public int Cmp(PoseChain pc2)
        {
            using var _held = MEOSHold.Of(this, pc2);

            return Meos.PosechainCmp(this.Ptr, pc2.Ptr);
        }

        public bool Contained(PoseChainSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedPosechainSet(this.Ptr, s.Ptr);
        }

        public PoseChain? Copy()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPoseChain(Meos.PosechainCopy(this.Ptr));
        }

        public double Distance(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.DistancePosechainGeo(this.Ptr, gs.Ptr);
        }

        public double Distance(PoseChain pc2)
        {
            using var _held = MEOSHold.Of(this, pc2);

            return Meos.DistancePosechainPosechain(this.Ptr, pc2.Ptr);
        }

        public double Distance(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.DistancePosechainStbox(this.Ptr, bbox.Ptr);
        }

        public double Distance(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.DistancePosechainGeo(this.Ptr, gs.Ptr);
        }

        public double Distance(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.DistancePosechainGeo(this.Ptr, gs.Ptr);
        }

        public int EEqual(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverEqPosechainTposechain(this.Ptr, temp.Ptr);
        }

        public int ENotEqual(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverNePosechainTposechain(this.Ptr, temp.Ptr);
        }

        public Pose? EndPose()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPose(Meos.PosechainEndPose(this.Ptr));
        }

        public bool Eq(PoseChain pc2)
        {
            using var _held = MEOSHold.Of(this, pc2);

            return Meos.PosechainEq(this.Ptr, pc2.Ptr);
        }

        public bool Ge(PoseChain pc2)
        {
            using var _held = MEOSHold.Of(this, pc2);

            return Meos.PosechainGe(this.Ptr, pc2.Ptr);
        }

        public bool Gt(PoseChain pc2)
        {
            using var _held = MEOSHold.Of(this, pc2);

            return Meos.PosechainGt(this.Ptr, pc2.Ptr);
        }

        public uint Hash()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PosechainHash(this.Ptr);
        }

        public ulong HashExtended(ulong seed)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PosechainHashExtended(this.Ptr, seed);
        }

        public Set? Intersection(PoseChainSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.IntersectionPosechainSet(this.Ptr, s.Ptr));
        }

        public bool Le(PoseChain pc2)
        {
            using var _held = MEOSHold.Of(this, pc2);

            return Meos.PosechainLe(this.Ptr, pc2.Ptr);
        }

        public bool Lt(PoseChain pc2)
        {
            using var _held = MEOSHold.Of(this, pc2);

            return Meos.PosechainLt(this.Ptr, pc2.Ptr);
        }

        public int MemSize()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PosechainMemSize(this.Ptr);
        }

        public Set? Minus(PoseChainSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.MinusPosechainSet(this.Ptr, s.Ptr));
        }

        public bool Ne(PoseChain pc2)
        {
            using var _held = MEOSHold.Of(this, pc2);

            return Meos.PosechainNe(this.Ptr, pc2.Ptr);
        }

        public int NumPoses()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PosechainNumPoses(this.Ptr);
        }

        public Pose? PoseN(int n)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPose(Meos.PosechainPoseN(this.Ptr, n));
        }

        public Pose?[] Poses()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPoseArray(Meos.PosechainPoses(this.Ptr));
        }

        public Pose? PrefixPose(int n)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPose(Meos.PosechainPrefixPose(this.Ptr, n));
        }

        public PoseChain? Round(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPoseChain(Meos.PosechainRound(this.Ptr, maxdd));
        }

        public int SRID()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PosechainSrid(this.Ptr);
        }

        public PoseChain? SetSRID(int srid)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPoseChain(Meos.PosechainSetSrid(this.Ptr, srid));
        }

        public Pose? StartPose()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPose(Meos.PosechainStartPose(this.Ptr));
        }

        public Temporal? TEqual(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TeqPosechainTposechain(this.Ptr, temp.Ptr));
        }

        public Temporal? TNotEqual(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TnePosechainTposechain(this.Ptr, temp.Ptr));
        }

        public Geo? ToGeog()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.PosechainToGeog(this.Ptr));
        }

        public Geo? ToPoint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.PosechainToPoint(this.Ptr));
        }

        public Pose? ToPose()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPose(Meos.PosechainToPose(this.Ptr));
        }

        public Set? ToSet()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.PosechainToSet(this.Ptr));
        }

        public STBox? ToStbox()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBox(Meos.PosechainToStbox(this.Ptr));
        }

        public PoseChain? Transform(int srid_to)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPoseChain(Meos.PosechainTransform(this.Ptr, srid_to));
        }

        public PoseChain? TransformPipeline(string pipelinestr, int srid, bool is_forward)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPoseChain(Meos.PosechainTransformPipeline(this.Ptr, pipelinestr, srid, is_forward));
        }

        public Set? Union(PoseChainSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.UnionPosechainSet(this.Ptr, s.Ptr));
        }

        public static byte[] AsEWKTArray(PoseChain[] posechainarr, int maxdd)
        {
            using var _held = MEOSHold.Of([.. posechainarr]);

            IntPtr[] _posechainarrValues = new IntPtr[posechainarr.Length];
            for (int i = 0; i < posechainarr.Length; i++)
            {
                _posechainarrValues[i] = posechainarr[i].Ptr;
            }

            GCHandle _posechainarr = GCHandle.Alloc(_posechainarrValues, GCHandleType.Pinned);
            try
            {
                return Meos.PosechainarrAsEwkt(_posechainarr.AddrOfPinnedObject(), posechainarr.Length, maxdd);
            }
            finally
            {
                _posechainarr.Free();
            }
        }

        public static byte[] AsTextArray(PoseChain[] posechainarr, int maxdd)
        {
            using var _held = MEOSHold.Of([.. posechainarr]);

            IntPtr[] _posechainarrValues = new IntPtr[posechainarr.Length];
            for (int i = 0; i < posechainarr.Length; i++)
            {
                _posechainarrValues[i] = posechainarr[i].Ptr;
            }

            GCHandle _posechainarr = GCHandle.Alloc(_posechainarrValues, GCHandleType.Pinned);
            try
            {
                return Meos.PosechainarrAsText(_posechainarr.AddrOfPinnedObject(), posechainarr.Length, maxdd);
            }
            finally
            {
                _posechainarr.Free();
            }
        }

        public static PoseChain? FromBinary(byte[] wkb)
        {
            GCHandle _wkb = GCHandle.Alloc(wkb, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapPoseChain(Meos.PosechainFromWkb(_wkb.AddrOfPinnedObject(), (ulong) wkb.Length));
            }
            finally
            {
                _wkb.Free();
            }
        }

        public static PoseChain? FromEWKB(byte[] wkb)
            => PoseChain.FromBinary(wkb);

        public static PoseChain? FromEWKT(string str)
            => PoseChain.FromText(str);

        public static PoseChain? FromHexEWKB(string hexwkb)
            => PoseChain.FromHexWKB(hexwkb);

        public static PoseChain? FromHexWKB(string hexwkb)
            => MEOSFactory.WrapPoseChain(Meos.PosechainFromHexwkb(hexwkb));

        public static PoseChain? FromText(string str)
            => MEOSFactory.WrapPoseChain(Meos.PosechainIn(str));

        public static PoseChain? Make(Pose[] poses)
        {
            using var _held = MEOSHold.Of([.. poses]);

            IntPtr[] _posesValues = new IntPtr[poses.Length];
            for (int i = 0; i < poses.Length; i++)
            {
                _posesValues[i] = poses[i].Ptr;
            }

            GCHandle _poses = GCHandle.Alloc(_posesValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapPoseChain(Meos.PosechainMake(_poses.AddrOfPinnedObject(), poses.Length));
            }
            finally
            {
                _poses.Free();
            }
        }

        public static Set? SetUnionAgg(PoseChain[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.PosechainUnionTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapSet(Meos.SetUnionFinalfn(_state));
        }

    }
}
