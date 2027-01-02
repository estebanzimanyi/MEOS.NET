#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A TPoseChain of subtype TSequenceSet.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TPoseChainSeqSet : TPoseChain, ITSequenceSet
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TPoseChainSeqSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public static Temporal? FromBaseTstzspanset(PoseChain pc, SpanSet ss, string interp)
        {
            using var _held = MEOSHold.Of(pc, ss);

            return MEOSFactory.WrapTemporal(Meos.TposechainseqsetFromBaseTstzspanset(pc.Ptr, ss.Ptr, Meos.InterptypeFromString(interp)));
        }

    }
}
