#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A TRGeometry of subtype TInstant.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TRGeometryInst : TRGeometry, ITInstant
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TRGeometryInst(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public DateTime Timestamptz()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToDateTime(Meos.TinstantTimestamptz(this.Ptr));
        }

        public static Temporal? Make(Geo geom, Pose pose, DateTime t)
        {
            using var _held = MEOSHold.Of(geom, pose);

            return MEOSFactory.WrapTemporal(Meos.TrgeometryinstMake(geom.Ptr, pose.Ptr, MEOSConvert.ToTimestampTz(t)));
        }

    }
}
