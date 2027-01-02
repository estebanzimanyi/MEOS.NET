#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The PoseChainSet class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class PoseChainSet : SpatialSet
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal PoseChainSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public bool Contained(PoseChainSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainedSetSet(this.Ptr, s2.Ptr);
        }

        public bool Contains(PoseChain pc)
        {
            using var _held = MEOSHold.Of(this, pc);

            return Meos.ContainsSetPosechain(this.Ptr, pc.Ptr);
        }

        public bool Contains(PoseChainSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainsSetSet(this.Ptr, s2.Ptr);
        }

        public double Distance(PoseChain pc)
        {
            using var _held = MEOSHold.Of(this, pc);

            return Meos.DistanceSetPosechain(this.Ptr, pc.Ptr);
        }

        public double Distance(PoseChainSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.DistancePosechainsetPosechainset(this.Ptr, s2.Ptr);
        }

        public PoseChain? EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPoseChain(Meos.PosechainsetEndValue(this.Ptr));
        }

        public Set? Intersection(PoseChain pc)
        {
            using var _held = MEOSHold.Of(this, pc);

            return MEOSFactory.WrapSet(Meos.IntersectionSetPosechain(this.Ptr, pc.Ptr));
        }

        public Set? Intersection(PoseChainSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.IntersectionSetSet(this.Ptr, s2.Ptr));
        }

        public Set? Minus(PoseChain pc)
        {
            using var _held = MEOSHold.Of(this, pc);

            return MEOSFactory.WrapSet(Meos.MinusSetPosechain(this.Ptr, pc.Ptr));
        }

        public Set? Minus(PoseChainSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.MinusSetSet(this.Ptr, s2.Ptr));
        }

        public bool Overlaps(PoseChainSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverlapsSetSet(this.Ptr, s2.Ptr);
        }

        public PoseChain? StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPoseChain(Meos.PosechainsetStartValue(this.Ptr));
        }

        public Set? Union(PoseChain pc)
        {
            using var _held = MEOSHold.Of(this, pc);

            return MEOSFactory.WrapSet(Meos.UnionSetPosechain(this.Ptr, pc.Ptr));
        }

        public Set? Union(PoseChainSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.UnionSetSet(this.Ptr, s2.Ptr));
        }

        public PoseChain? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.PosechainsetValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return MEOSFactory.WrapPoseChain(Marshal.ReadIntPtr(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public PoseChain?[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPoseChainArray(Meos.PosechainsetValues(this.Ptr));
        }

        public static Set? FromEWKB(byte[] wkb)
            => Set.FromBinary(wkb);

        public static Set? FromEWKT(string str)
            => PoseChainSet.FromText(str);

        public static Set? FromHexEWKB(string hexwkb)
            => Set.FromHexWKB(hexwkb);

        public static Set? FromText(string str)
            => MEOSFactory.WrapSet(Meos.PosechainsetIn(str));

        public static Set? Make(PoseChain[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr[] _valuesValues = new IntPtr[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                _valuesValues[i] = values[i].Ptr;
            }

            GCHandle _values = GCHandle.Alloc(_valuesValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapSet(Meos.PosechainsetMake(_values.AddrOfPinnedObject(), values.Length));
            }
            finally
            {
                _values.Free();
            }
        }

    }
}
