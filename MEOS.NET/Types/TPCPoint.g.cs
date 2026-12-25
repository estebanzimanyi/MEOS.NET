#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The TPCPoint class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TPCPoint : TSpatial
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TPCPoint(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int AEqual(PCPoint pt)
        {
            using var _held = MEOSHold.Of(this, pt);

            return Meos.AlwaysEqTpcpointPcpoint(this.Ptr, pt.Ptr);
        }

        public int AEqual(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTpcpointTpcpoint(this.Ptr, temp2.Ptr);
        }

        public int ANotEqual(PCPoint pt)
        {
            using var _held = MEOSHold.Of(this, pt);

            return Meos.AlwaysNeTpcpointPcpoint(this.Ptr, pt.Ptr);
        }

        public int ANotEqual(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTpcpointTpcpoint(this.Ptr, temp2.Ptr);
        }

        public int AOverlaps(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AlwaysOverlapsTpcpointTpcbox(this.Ptr, bbox.Ptr);
        }

        public Temporal? AtTpcbox(TPCBox bbox, bool border_inc)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return MEOSFactory.WrapTemporal(Meos.TpcpointAtTpcbox(this.Ptr, bbox.Ptr, border_inc));
        }

        public Temporal? AtValue(PCPoint pt)
        {
            using var _held = MEOSHold.Of(this, pt);

            return MEOSFactory.WrapTemporal(Meos.TpcpointAtValue(this.Ptr, pt.Ptr));
        }

        public int EEqual(PCPoint pt)
        {
            using var _held = MEOSHold.Of(this, pt);

            return Meos.EverEqTpcpointPcpoint(this.Ptr, pt.Ptr);
        }

        public int EEqual(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTpcpointTpcpoint(this.Ptr, temp2.Ptr);
        }

        public bool EIntersects(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EintersectsTpcpointGeo(this.Ptr, gs.Ptr);
        }

        public int ENotEqual(PCPoint pt)
        {
            using var _held = MEOSHold.Of(this, pt);

            return Meos.EverNeTpcpointPcpoint(this.Ptr, pt.Ptr);
        }

        public int ENotEqual(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTpcpointTpcpoint(this.Ptr, temp2.Ptr);
        }

        public int EOverlaps(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.EverOverlapsTpcpointTpcbox(this.Ptr, bbox.Ptr);
        }

        public PCPoint? EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPCPoint(Meos.TpcpointEndValue(this.Ptr));
        }

        public Temporal? GetDim(string name)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TpcpointGetDim(this.Ptr, name));
        }

        public Temporal? GetX()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TpcpointGetX(this.Ptr));
        }

        public Temporal? GetY()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TpcpointGetY(this.Ptr));
        }

        public Temporal? GetZ()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TpcpointGetZ(this.Ptr));
        }

        public Temporal? MinusTpcbox(TPCBox bbox, bool border_inc)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return MEOSFactory.WrapTemporal(Meos.TpcpointMinusTpcbox(this.Ptr, bbox.Ptr, border_inc));
        }

        public Temporal? MinusValue(PCPoint pt)
        {
            using var _held = MEOSHold.Of(this, pt);

            return MEOSFactory.WrapTemporal(Meos.TpcpointMinusValue(this.Ptr, pt.Ptr));
        }

        public double Nad(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.NadTpcpointGeo(this.Ptr, gs.Ptr);
        }

        public uint Pcid()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TpcpointPcid(this.Ptr);
        }

        public PCPoint? StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPCPoint(Meos.TpcpointStartValue(this.Ptr));
        }

        public Temporal? TEqual(PCPoint pt)
        {
            using var _held = MEOSHold.Of(this, pt);

            return MEOSFactory.WrapTemporal(Meos.TeqTpcpointPcpoint(this.Ptr, pt.Ptr));
        }

        public Temporal? TEqual(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? TNotEqual(PCPoint pt)
        {
            using var _held = MEOSHold.Of(this, pt);

            return MEOSFactory.WrapTemporal(Meos.TneTpcpointPcpoint(this.Ptr, pt.Ptr));
        }

        public Temporal? TNotEqual(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? ToTgeogpoint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TpcpointToTgeogpoint(this.Ptr));
        }

        public Temporal? ToTgeompoint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TpcpointToTgeompoint(this.Ptr));
        }

        public (SpanSet?[], PCPoint?[]) Unnest()
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.TpcpointUnnest(this.Ptr);

            return (MEOSFactory.WrapSpanSetArray(_answered.Item1), MEOSFactory.WrapPCPointArray(_answered.Item2));
        }

        public PCPoint? Value()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPCPoint(Meos.TpcpointValue(this.Ptr));
        }

        public PCPoint? ValueAtTimestamp(DateTime t, bool strict)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _value = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TpcpointValueAtTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t), strict, _value))
                {
                    return null;
                }

                return MEOSFactory.WrapPCPoint(Marshal.ReadIntPtr(_value));
            }
            finally
            {
                Marshal.FreeHGlobal(_value);
            }
        }

        public PCPoint? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TpcpointValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return MEOSFactory.WrapPCPoint(Marshal.ReadIntPtr(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public PCPoint?[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPCPointArray(Meos.TpcpointValues(this.Ptr));
        }

        public static Temporal? AppendInstantAgg(TPCPoint[] values, string interp, double maxdist, Interval maxt)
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

        public static Temporal? AppendSequenceAgg(TPCPoint[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalAppTseqTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalAppendFinalfn(_state));
        }

        public static Temporal? FromBaseTemp(PCPoint pt, Temporal temp)
        {
            using var _held = MEOSHold.Of(pt, temp);

            return MEOSFactory.WrapTemporal(Meos.TpcpointFromBaseTemp(pt.Ptr, temp.Ptr));
        }

        public static Temporal? FromEWKB(byte[] wkb)
            => Temporal.FromBinary(wkb);

        public static Temporal? FromEWKT(string str)
            => TPCPoint.FromText(str);

        public static Temporal? FromHexEWKB(string hexwkb)
            => Temporal.FromHexWKB(hexwkb);

        public static Temporal? FromMFJSON(string mfjson)
            => MEOSFactory.WrapTemporal(Meos.TpcpointFromMfjson(mfjson));

        public static Temporal? FromText(string str)
            => MEOSFactory.WrapTemporal(Meos.TpcpointIn(str));

        public static Temporal? MergeAgg(TPCPoint[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalMergeTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? TCount(TPCPoint[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalTcountTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? WCount(TPCPoint[] values, Interval interv)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _interv = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(interv, _interv, false);
                IntPtr _state = IntPtr.Zero;
                foreach (var _v in values)
                {
                    _state = Meos.TemporalWcountTransfn(_state, _v.Ptr, _interv);
                }

                return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
            }
            finally
            {
                Marshal.FreeHGlobal(_interv);
            }
        }

    }
}
