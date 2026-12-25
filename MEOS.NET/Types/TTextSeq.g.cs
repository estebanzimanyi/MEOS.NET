#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A TText of subtype TSequence.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TTextSeq : TText, ITSequence
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TTextSeq(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public static Temporal? FromBaseTstzset(Text txt, Set s)
        {
            using var _held = MEOSHold.Of(txt, s);

            return MEOSFactory.WrapTemporal(Meos.TtextseqFromBaseTstzset(txt.Ptr, s.Ptr));
        }

        public static Temporal? FromBaseTstzspan(Text txt, Span s)
        {
            using var _held = MEOSHold.Of(txt, s);

            return MEOSFactory.WrapTemporal(Meos.TtextseqFromBaseTstzspan(txt.Ptr, s.Ptr));
        }

    }
}
