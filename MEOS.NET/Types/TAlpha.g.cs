#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>Non-numeric, non-spatial temporal types (step/discrete interpolation only). A real MEOS grouping (talpha_type) with no user-facing class name in MEOS — see corrections.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TAlpha : Temporal
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TAlpha(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public int AOverlaps(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.AlwaysOverlapsTemporalTstzspan(this.Ptr, s.Ptr);
        }

        public int AOverlaps(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.AlwaysOverlapsTemporalTstzspanset(this.Ptr, ss.Ptr);
        }

        public bool Adjacent(TAlpha temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdjacentTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public bool After(TAlpha temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AfterTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public bool Before(TAlpha temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BeforeTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public bool Contained(TAlpha temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainedTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public bool Contains(TAlpha temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainsTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int EOverlaps(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.EverOverlapsTemporalTstzspan(this.Ptr, s.Ptr);
        }

        public int EOverlaps(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.EverOverlapsTemporalTstzspanset(this.Ptr, ss.Ptr);
        }

        public bool Overafter(TAlpha temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverafterTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public bool Overbefore(TAlpha temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbeforeTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public bool Overlaps(TAlpha temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverlapsTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public bool Same(TAlpha temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.SameTemporalTemporal(this.Ptr, temp2.Ptr);
        }

    }
}
