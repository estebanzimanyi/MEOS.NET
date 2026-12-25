#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A TQuadbin of subtype TSequence.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TQuadbinSeq : TQuadbin, ITSequence
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TQuadbinSeq(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public static Temporal? FromBaseTstzset(Quadbin value, Set s)
        {
            using var _held = MEOSHold.Of(s);

            return MEOSFactory.WrapTemporal(Meos.TquadbinseqFromBaseTstzset(value.value, s.Ptr));
        }

        public static Temporal? FromBaseTstzspan(Quadbin value, Span s)
        {
            using var _held = MEOSHold.Of(s);

            return MEOSFactory.WrapTemporal(Meos.TquadbinseqFromBaseTstzspan(value.value, s.Ptr));
        }

        public static Temporal? Make(Quadbin[] values, long[] times, bool lower_inc, bool upper_inc)
        {
            if (values.Length != times.Length)
            {
                throw new ArgumentException(
                    "values and times are read in step, so they hold the same number of elements.");
            }

            GCHandle _values = GCHandle.Alloc(values, GCHandleType.Pinned);
            GCHandle _times = GCHandle.Alloc(times, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTemporal(Meos.TquadbinseqMake(_values.AddrOfPinnedObject(), _times.AddrOfPinnedObject(), values.Length, lower_inc, upper_inc));
            }
            finally
            {
                _values.Free();
                _times.Free();
            }
        }

    }
}
