#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A TPCPatch of subtype TSequence.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TPCPatchSeq : TPCPatch, ITSequence
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TPCPatchSeq(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public static Temporal? FromBaseTstzset(PCPatch pa, Set s)
        {
            using var _held = MEOSHold.Of(pa, s);

            return MEOSFactory.WrapTemporal(Meos.TpcpatchseqFromBaseTstzset(pa.Ptr, s.Ptr));
        }

        public static Temporal? FromBaseTstzspan(PCPatch pa, Span sp)
        {
            using var _held = MEOSHold.Of(pa, sp);

            return MEOSFactory.WrapTemporal(Meos.TpcpatchseqFromBaseTstzspan(pa.Ptr, sp.Ptr));
        }

    }
}
