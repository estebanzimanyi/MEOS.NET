#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A TPoseChain of subtype TSequence.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TPoseChainSeq : TPoseChain, ITSequence
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TPoseChainSeq(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public static Temporal? FromBaseTstzset(PoseChain pc, Set s)
        {
            using var _held = MEOSHold.Of(pc, s);

            return MEOSFactory.WrapTemporal(Meos.TposechainseqFromBaseTstzset(pc.Ptr, s.Ptr));
        }

        public static Temporal? FromBaseTstzspan(PoseChain pc, Span s, string interp)
        {
            using var _held = MEOSHold.Of(pc, s);

            return MEOSFactory.WrapTemporal(Meos.TposechainseqFromBaseTstzspan(pc.Ptr, s.Ptr, Meos.InterptypeFromString(interp)));
        }

    }
}
