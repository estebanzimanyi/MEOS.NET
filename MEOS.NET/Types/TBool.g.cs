#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The TBool class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TBool : TAlpha
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TBool(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int AEqual(bool b)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysEqTboolBool(this.Ptr, b);
        }

        public int AEqual(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int ANotEqual(bool b)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysNeTboolBool(this.Ptr, b);
        }

        public int ANotEqual(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int AOverlaps(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysOverlapsTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public bool Adjacent(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdjacentTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public bool After(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AfterTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public Temporal? AtValue(bool b)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TboolAtValue(this.Ptr, b));
        }

        public bool Before(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BeforeTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public bool Contained(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainedTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public bool Contains(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainsTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int EEqual(bool b)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverEqTboolBool(this.Ptr, b);
        }

        public int EEqual(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int ENotEqual(bool b)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverNeTboolBool(this.Ptr, b);
        }

        public int ENotEqual(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int EOverlaps(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverOverlapsTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public bool EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TboolEndValue(this.Ptr);
        }

        public Temporal? MinusValue(bool b)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TboolMinusValue(this.Ptr, b));
        }

        public bool Overafter(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverafterTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public bool Overbefore(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbeforeTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public bool Overlaps(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverlapsTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public bool Same(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.SameTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public bool StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TboolStartValue(this.Ptr);
        }

        public Temporal? TAnd(bool b)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TandTboolBool(this.Ptr, b));
        }

        public Temporal? TAnd(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TandTboolTbool(this.Ptr, temp2.Ptr));
        }

        public Temporal? TEqual(bool b)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TeqTboolBool(this.Ptr, b));
        }

        public Temporal? TEqual(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? TNot()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TnotTbool(this.Ptr));
        }

        public Temporal? TNotEqual(bool b)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TneTboolBool(this.Ptr, b));
        }

        public Temporal? TNotEqual(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? TOr(bool b)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TorTboolBool(this.Ptr, b));
        }

        public Temporal? TOr(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TorTboolTbool(this.Ptr, temp2.Ptr));
        }

        public Temporal? ToTint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TboolToTint(this.Ptr));
        }

        public (SpanSet?[], bool[]) Unnest()
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.TboolUnnest(this.Ptr);

            return (MEOSFactory.WrapSpanSetArray(_answered.Item1), _answered.Item2);
        }

        public bool Value()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TboolValue(this.Ptr);
        }

        public bool? ValueAtTimestamp(DateTime t, bool strict)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _value = Marshal.AllocHGlobal(1);
            try
            {
                if (!Meos.TboolValueAtTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t), strict, _value))
                {
                    return null;
                }

                return Marshal.ReadByte(_value) != 0;
            }
            finally
            {
                Marshal.FreeHGlobal(_value);
            }
        }

        public bool? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(1);
            try
            {
                if (!Meos.TboolValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return Marshal.ReadByte(_result) != 0;
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public bool[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TboolValues(this.Ptr);
        }

        public SpanSet? WhenTrue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.TboolWhenTrue(this.Ptr));
        }

        public static Temporal? AppendInstantAgg(TBool[] values, string interp, double maxdist, Interval maxt)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _maxt = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(maxt, _maxt, false);
                IntPtr _state = IntPtr.Zero;
                foreach (var _v in values)
                {
                    _state = Meos.TemporalAppTinstTransfn(_state, _v.Ptr, Meos.InterptypeFromString(interp), maxdist, _maxt);
                }

                return MEOSFactory.WrapTemporal(Meos.TemporalAppendFinalfn(_state));
            }
            finally
            {
                Marshal.FreeHGlobal(_maxt);
            }
        }

        public static Temporal? AppendSequenceAgg(TBool[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalAppTseqTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalAppendFinalfn(_state));
        }

        public static Temporal? FromBaseTemp(bool b, Temporal temp)
        {
            using var _held = MEOSHold.Of(temp);

            return MEOSFactory.WrapTemporal(Meos.TboolFromBaseTemp(b, temp.Ptr));
        }

        public static Temporal? FromMFJSON(string str)
            => MEOSFactory.WrapTemporal(Meos.TboolFromMfjson(str));

        public static Temporal? FromText(string str)
            => MEOSFactory.WrapTemporal(Meos.TboolIn(str));

        public static Temporal? MergeAgg(TBool[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalMergeTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? TAndAgg(TBool[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TboolTandTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? TCount(TBool[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalTcountTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? TOrAgg(TBool[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TboolTorTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static TemporalStats? TemporalStats(TBool[] values, int nbins)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalStatsTransfn(_state, _v.Ptr, nbins);
            }

            return MEOSFactory.WrapTemporalStats(Meos.TemporalStatsFinalfn(_state));
        }

    }
}
