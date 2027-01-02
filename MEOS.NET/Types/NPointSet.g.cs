#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The NPointSet class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class NPointSet : SpatialSet
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal NPointSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public bool Contained(NPointSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainedSetSet(this.Ptr, s2.Ptr);
        }

        public bool Contains(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return Meos.ContainsSetNpoint(this.Ptr, np.Ptr);
        }

        public bool Contains(NPointSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainsSetSet(this.Ptr, s2.Ptr);
        }

        public double Distance(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return Meos.DistanceSetNpoint(this.Ptr, np.Ptr);
        }

        public double Distance(NPointSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.DistanceNpointsetNpointset(this.Ptr, s2.Ptr);
        }

        public NPoint? EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapNPoint(Meos.NpointsetEndValue(this.Ptr));
        }

        public Set? Intersection(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return MEOSFactory.WrapSet(Meos.IntersectionSetNpoint(this.Ptr, np.Ptr));
        }

        public Set? Intersection(NPointSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.IntersectionSetSet(this.Ptr, s2.Ptr));
        }

        public Set? Minus(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return MEOSFactory.WrapSet(Meos.MinusSetNpoint(this.Ptr, np.Ptr));
        }

        public Set? Minus(NPointSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.MinusSetSet(this.Ptr, s2.Ptr));
        }

        public bool Overlaps(NPointSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverlapsSetSet(this.Ptr, s2.Ptr);
        }

        public Set? Routes()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.NpointsetRoutes(this.Ptr));
        }

        public NPoint? StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapNPoint(Meos.NpointsetStartValue(this.Ptr));
        }

        public Set? Union(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return MEOSFactory.WrapSet(Meos.UnionSetNpoint(this.Ptr, np.Ptr));
        }

        public Set? Union(NPointSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.UnionSetSet(this.Ptr, s2.Ptr));
        }

        public NPoint? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.NpointsetValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return MEOSFactory.WrapNPoint(Marshal.ReadIntPtr(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public NPoint?[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapNPointArray(Meos.NpointsetValues(this.Ptr));
        }

        public static Set? FromEWKB(byte[] wkb)
            => Set.FromBinary(wkb);

        public static Set? FromEWKT(string str)
            => NPointSet.FromText(str);

        public static Set? FromHexEWKB(string hexwkb)
            => Set.FromHexWKB(hexwkb);

        public static Set? FromText(string str)
            => MEOSFactory.WrapSet(Meos.NpointsetIn(str));

        public static Set? Make(NPoint[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _values = Marshal.AllocHGlobal(16 * Math.Max(values.Length, 1));
            byte[] _valuesValue = new byte[16];
            for (int i = 0; i < values.Length; i++)
            {
                Marshal.Copy(values[i].Ptr, _valuesValue, 0, 16);
                Marshal.Copy(_valuesValue, 0, IntPtr.Add(_values, i * 16), 16);
            }

            try
            {
                return MEOSFactory.WrapSet(Meos.NpointsetMake(_values, values.Length));
            }
            finally
            {
                Marshal.FreeHGlobal(_values);
            }
        }

    }
}
