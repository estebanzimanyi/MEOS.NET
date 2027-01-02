#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A TBool of subtype TSequence.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TBoolSeq : TBool, ITSequence
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TBoolSeq(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public static Temporal? FromBaseTstzset(bool b, Set s)
        {
            using var _held = MEOSHold.Of(s);

            return MEOSFactory.WrapTemporal(Meos.TboolseqFromBaseTstzset(b, s.Ptr));
        }

        public static Temporal? FromBaseTstzspan(bool b, Span s)
        {
            using var _held = MEOSHold.Of(s);

            return MEOSFactory.WrapTemporal(Meos.TboolseqFromBaseTstzspan(b, s.Ptr));
        }

    }
}
