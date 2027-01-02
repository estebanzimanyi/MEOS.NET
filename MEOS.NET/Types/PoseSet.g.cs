#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The PoseSet class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class PoseSet : SpatialSet
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal PoseSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public bool Contained(PoseSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainedSetSet(this.Ptr, s2.Ptr);
        }

        public bool Contains(Pose pose)
        {
            using var _held = MEOSHold.Of(this, pose);

            return Meos.ContainsSetPose(this.Ptr, pose.Ptr);
        }

        public bool Contains(PoseSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainsSetSet(this.Ptr, s2.Ptr);
        }

        public double Distance(Pose pose)
        {
            using var _held = MEOSHold.Of(this, pose);

            return Meos.DistanceSetPose(this.Ptr, pose.Ptr);
        }

        public double Distance(PoseSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.DistancePosesetPoseset(this.Ptr, s2.Ptr);
        }

        public Pose? EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPose(Meos.PosesetEndValue(this.Ptr));
        }

        public Set? Intersection(Pose pose)
        {
            using var _held = MEOSHold.Of(this, pose);

            return MEOSFactory.WrapSet(Meos.IntersectionSetPose(this.Ptr, pose.Ptr));
        }

        public Set? Intersection(PoseSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.IntersectionSetSet(this.Ptr, s2.Ptr));
        }

        public Set? Minus(Pose pose)
        {
            using var _held = MEOSHold.Of(this, pose);

            return MEOSFactory.WrapSet(Meos.MinusSetPose(this.Ptr, pose.Ptr));
        }

        public Set? Minus(PoseSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.MinusSetSet(this.Ptr, s2.Ptr));
        }

        public bool Overlaps(PoseSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverlapsSetSet(this.Ptr, s2.Ptr);
        }

        public Pose? StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPose(Meos.PosesetStartValue(this.Ptr));
        }

        public Set? Union(Pose pose)
        {
            using var _held = MEOSHold.Of(this, pose);

            return MEOSFactory.WrapSet(Meos.UnionSetPose(this.Ptr, pose.Ptr));
        }

        public Set? Union(PoseSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.UnionSetSet(this.Ptr, s2.Ptr));
        }

        public Pose? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.PosesetValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return MEOSFactory.WrapPose(Marshal.ReadIntPtr(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public Pose?[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPoseArray(Meos.PosesetValues(this.Ptr));
        }

        public static Set? FromEWKB(byte[] wkb)
            => Set.FromBinary(wkb);

        public static Set? FromEWKT(string str)
            => PoseSet.FromText(str);

        public static Set? FromHexEWKB(string hexwkb)
            => Set.FromHexWKB(hexwkb);

        public static Set? FromText(string str)
            => MEOSFactory.WrapSet(Meos.PosesetIn(str));

        public static Set? Make(Pose[] values)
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
                return MEOSFactory.WrapSet(Meos.PosesetMake(_values.AddrOfPinnedObject(), values.Length));
            }
            finally
            {
                _values.Free();
            }
        }

    }
}
