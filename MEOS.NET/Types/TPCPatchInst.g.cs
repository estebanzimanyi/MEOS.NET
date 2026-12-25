#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A TPCPatch of subtype TInstant.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TPCPatchInst : TPCPatch, ITInstant
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TPCPatchInst(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public DateTime Timestamptz()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToDateTime(Meos.TinstantTimestamptz(this.Ptr));
        }

        public static Temporal? Make(PCPatch pa, DateTime t)
        {
            using var _held = MEOSHold.Of(pa);

            return MEOSFactory.WrapTemporal(Meos.TpcpatchinstMake(pa.Ptr, MEOSConvert.ToTimestampTz(t)));
        }

    }
}
