#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A TBigInt of subtype TSequence.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TBigIntSeq : TBigInt, ITSequence
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TBigIntSeq(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public static Temporal? FromBaseTstzset(long i, Set s)
        {
            using var _held = MEOSHold.Of(s);

            return MEOSFactory.WrapTemporal(Meos.TbigintseqFromBaseTstzset(i, s.Ptr));
        }

        public static Temporal? FromBaseTstzspan(long i, Span s)
        {
            using var _held = MEOSHold.Of(s);

            return MEOSFactory.WrapTemporal(Meos.TbigintseqFromBaseTstzspan(i, s.Ptr));
        }

    }
}
