#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A TJsonb of subtype TSequence.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TJsonbSeq : TJsonb, ITSequence
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TJsonbSeq(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public static Temporal? FromBaseTstzset(Jsonb jsonb, Set s)
        {
            using var _held = MEOSHold.Of(jsonb, s);

            return MEOSFactory.WrapTemporal(Meos.TjsonbseqFromBaseTstzset(jsonb.Ptr, s.Ptr));
        }

        public static Temporal? FromBaseTstzspan(Jsonb jsonb, Span sp)
        {
            using var _held = MEOSHold.Of(jsonb, sp);

            return MEOSFactory.WrapTemporal(Meos.TjsonbseqFromBaseTstzspan(jsonb.Ptr, sp.Ptr));
        }

    }
}
