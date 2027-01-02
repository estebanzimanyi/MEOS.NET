#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The TPCPatch class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TPCPatch : TSpatial
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TPCPatch(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int AEqual(PCPatch pa)
        {
            using var _held = MEOSHold.Of(this, pa);

            return Meos.AlwaysEqTpcpatchPcpatch(this.Ptr, pa.Ptr);
        }

        public int AEqual(TPCPatch temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTpcpatchTpcpatch(this.Ptr, temp2.Ptr);
        }

        public int ANotEqual(PCPatch pa)
        {
            using var _held = MEOSHold.Of(this, pa);

            return Meos.AlwaysNeTpcpatchPcpatch(this.Ptr, pa.Ptr);
        }

        public int ANotEqual(TPCPatch temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTpcpatchTpcpatch(this.Ptr, temp2.Ptr);
        }

        public int AOverlaps(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AlwaysOverlapsTpcpatchTpcbox(this.Ptr, bbox.Ptr);
        }

        public bool Above(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AboveTpointcloudTpcbox(this.Ptr, bbox.Ptr);
        }

        public bool Above(TPCPatch temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AboveTpointcloudTpointcloud(this.Ptr, temp2.Ptr);
        }

        public bool Adjacent(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AdjacentTpointcloudTpcbox(this.Ptr, bbox.Ptr);
        }

        public bool Adjacent(TPCPatch temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdjacentTpointcloudTpointcloud(this.Ptr, temp2.Ptr);
        }

        public bool After(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AfterTpointcloudTpcbox(this.Ptr, bbox.Ptr);
        }

        public bool After(TPCPatch temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AfterTpointcloudTpointcloud(this.Ptr, temp2.Ptr);
        }

        public Temporal? AtGeometry(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TpcpatchAtGeometry(this.Ptr, gs.Ptr));
        }

        public Temporal? AtTpcbox(TPCBox bbox, bool border_inc)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return MEOSFactory.WrapTemporal(Meos.TpcpatchAtTpcbox(this.Ptr, bbox.Ptr, border_inc));
        }

        public Temporal? AtTpcboxFine(TPCBox bbox, bool border_inc)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return MEOSFactory.WrapTemporal(Meos.TpcpatchAtTpcboxFine(this.Ptr, bbox.Ptr, border_inc));
        }

        public Temporal? AtValue(PCPatch pa)
        {
            using var _held = MEOSHold.Of(this, pa);

            return MEOSFactory.WrapTemporal(Meos.TpcpatchAtValue(this.Ptr, pa.Ptr));
        }

        public bool Back(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.BackTpointcloudTpcbox(this.Ptr, bbox.Ptr);
        }

        public bool Back(TPCPatch temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BackTpointcloudTpointcloud(this.Ptr, temp2.Ptr);
        }

        public bool Before(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.BeforeTpointcloudTpcbox(this.Ptr, bbox.Ptr);
        }

        public bool Before(TPCPatch temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BeforeTpointcloudTpointcloud(this.Ptr, temp2.Ptr);
        }

        public bool Below(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.BelowTpointcloudTpcbox(this.Ptr, bbox.Ptr);
        }

        public bool Below(TPCPatch temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BelowTpointcloudTpointcloud(this.Ptr, temp2.Ptr);
        }

        public bool Contained(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.ContainedTpointcloudTpcbox(this.Ptr, bbox.Ptr);
        }

        public bool Contained(TPCPatch temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainedTpointcloudTpointcloud(this.Ptr, temp2.Ptr);
        }

        public bool Contains(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.ContainsTpointcloudTpcbox(this.Ptr, bbox.Ptr);
        }

        public bool Contains(TPCPatch temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainsTpointcloudTpointcloud(this.Ptr, temp2.Ptr);
        }

        public int EEqual(PCPatch pa)
        {
            using var _held = MEOSHold.Of(this, pa);

            return Meos.EverEqTpcpatchPcpatch(this.Ptr, pa.Ptr);
        }

        public int EEqual(TPCPatch temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTpcpatchTpcpatch(this.Ptr, temp2.Ptr);
        }

        public bool EIntersects(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EintersectsTpcpatchGeo(this.Ptr, gs.Ptr);
        }

        public int ENotEqual(PCPatch pa)
        {
            using var _held = MEOSHold.Of(this, pa);

            return Meos.EverNeTpcpatchPcpatch(this.Ptr, pa.Ptr);
        }

        public int ENotEqual(TPCPatch temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTpcpatchTpcpatch(this.Ptr, temp2.Ptr);
        }

        public int EOverlaps(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.EverOverlapsTpcpatchTpcbox(this.Ptr, bbox.Ptr);
        }

        public uint EndNumPoints()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TpcpatchEndNumPoints(this.Ptr);
        }

        public PCPatch? EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPCPatch(Meos.TpcpatchEndValue(this.Ptr));
        }

        public bool Front(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.FrontTpointcloudTpcbox(this.Ptr, bbox.Ptr);
        }

        public bool Front(TPCPatch temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.FrontTpointcloudTpointcloud(this.Ptr, temp2.Ptr);
        }

        public bool Left(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.LeftTpointcloudTpcbox(this.Ptr, bbox.Ptr);
        }

        public bool Left(TPCPatch temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.LeftTpointcloudTpointcloud(this.Ptr, temp2.Ptr);
        }

        public TPCBox?[] MergeEachNTpcboxes(int elem_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTPCBoxBlock(Meos.TpointcloudMergeEachNTpcboxes(this.Ptr, elem_count));
        }

        public TPCBox?[] MergeNTpcboxes(int box_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTPCBoxBlock(Meos.TpointcloudMergeNTpcboxes(this.Ptr, box_count));
        }

        public TPCBox?[] MergeQueryTpcboxes(TPCBox query)
        {
            using var _held = MEOSHold.Of(this, query);

            return MEOSFactory.WrapTPCBoxBlock(Meos.TpointcloudMergeQueryTpcboxes(this.Ptr, query.Ptr));
        }

        public Temporal? MinusGeometry(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TpcpatchMinusGeometry(this.Ptr, gs.Ptr));
        }

        public Temporal? MinusTpcbox(TPCBox bbox, bool border_inc)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return MEOSFactory.WrapTemporal(Meos.TpcpatchMinusTpcbox(this.Ptr, bbox.Ptr, border_inc));
        }

        public Temporal? MinusTpcboxFine(TPCBox bbox, bool border_inc)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return MEOSFactory.WrapTemporal(Meos.TpcpatchMinusTpcboxFine(this.Ptr, bbox.Ptr, border_inc));
        }

        public Temporal? MinusValue(PCPatch pa)
        {
            using var _held = MEOSHold.Of(this, pa);

            return MEOSFactory.WrapTemporal(Meos.TpcpatchMinusValue(this.Ptr, pa.Ptr));
        }

        public double Nad(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.NadTpointcloudTpcbox(this.Ptr, bbox.Ptr);
        }

        public double Nad(TPCPatch temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.NadTpointcloudTpointcloud(this.Ptr, temp2.Ptr);
        }

        public long NumPoints()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TpcpatchNumPoints(this.Ptr);
        }

        public bool Overabove(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OveraboveTpointcloudTpcbox(this.Ptr, bbox.Ptr);
        }

        public bool Overabove(TPCPatch temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OveraboveTpointcloudTpointcloud(this.Ptr, temp2.Ptr);
        }

        public bool Overafter(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverafterTpointcloudTpcbox(this.Ptr, bbox.Ptr);
        }

        public bool Overafter(TPCPatch temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverafterTpointcloudTpointcloud(this.Ptr, temp2.Ptr);
        }

        public bool Overback(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverbackTpointcloudTpcbox(this.Ptr, bbox.Ptr);
        }

        public bool Overback(TPCPatch temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbackTpointcloudTpointcloud(this.Ptr, temp2.Ptr);
        }

        public bool Overbefore(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverbeforeTpointcloudTpcbox(this.Ptr, bbox.Ptr);
        }

        public bool Overbefore(TPCPatch temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbeforeTpointcloudTpointcloud(this.Ptr, temp2.Ptr);
        }

        public bool Overbelow(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverbelowTpointcloudTpcbox(this.Ptr, bbox.Ptr);
        }

        public bool Overbelow(TPCPatch temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbelowTpointcloudTpointcloud(this.Ptr, temp2.Ptr);
        }

        public bool Overfront(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverfrontTpointcloudTpcbox(this.Ptr, bbox.Ptr);
        }

        public bool Overfront(TPCPatch temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverfrontTpointcloudTpointcloud(this.Ptr, temp2.Ptr);
        }

        public bool Overlaps(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverlapsTpointcloudTpcbox(this.Ptr, bbox.Ptr);
        }

        public bool Overlaps(TPCPatch temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverlapsTpointcloudTpointcloud(this.Ptr, temp2.Ptr);
        }

        public bool Overleft(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverleftTpointcloudTpcbox(this.Ptr, bbox.Ptr);
        }

        public bool Overleft(TPCPatch temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverleftTpointcloudTpointcloud(this.Ptr, temp2.Ptr);
        }

        public bool Overright(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverrightTpointcloudTpcbox(this.Ptr, bbox.Ptr);
        }

        public bool Overright(TPCPatch temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverrightTpointcloudTpointcloud(this.Ptr, temp2.Ptr);
        }

        public uint Pcid()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TpcpatchPcid(this.Ptr);
        }

        public (PCPoint?[], DateTime[]) Points()
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.TpcpatchPoints(this.Ptr);

            return (MEOSFactory.WrapPCPointArray(_answered.Item1), MEOSConvert.ToDateTimeArray(_answered.Item2));
        }

        public bool Right(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.RightTpointcloudTpcbox(this.Ptr, bbox.Ptr);
        }

        public bool Right(TPCPatch temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.RightTpointcloudTpointcloud(this.Ptr, temp2.Ptr);
        }

        public bool Same(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.SameTpointcloudTpcbox(this.Ptr, bbox.Ptr);
        }

        public bool Same(TPCPatch temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.SameTpointcloudTpointcloud(this.Ptr, temp2.Ptr);
        }

        public TPCBox?[] SplitEachNTpcboxes(int elem_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTPCBoxBlock(Meos.TpointcloudSplitEachNTpcboxes(this.Ptr, elem_count));
        }

        public TPCBox?[] SplitNTpcboxes(int box_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTPCBoxBlock(Meos.TpointcloudSplitNTpcboxes(this.Ptr, box_count));
        }

        public uint StartNumPoints()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TpcpatchStartNumPoints(this.Ptr);
        }

        public PCPatch? StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPCPatch(Meos.TpcpatchStartValue(this.Ptr));
        }

        public Geo? Swath(Interval? maxt)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _maxt = maxt is null ? IntPtr.Zero : Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                if (maxt is not null) Marshal.StructureToPtr(maxt.Value, _maxt, false);
                return MEOSFactory.WrapGeo(Meos.TpcpatchSwath(this.Ptr, _maxt));
            }
            finally
            {
                Marshal.FreeHGlobal(_maxt);
            }
        }

        public Temporal? TEqual(PCPatch pa)
        {
            using var _held = MEOSHold.Of(this, pa);

            return MEOSFactory.WrapTemporal(Meos.TeqTpcpatchPcpatch(this.Ptr, pa.Ptr));
        }

        public Temporal? TEqual(TPCPatch temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? TNotEqual(PCPatch pa)
        {
            using var _held = MEOSHold.Of(this, pa);

            return MEOSFactory.WrapTemporal(Meos.TneTpcpatchPcpatch(this.Ptr, pa.Ptr));
        }

        public Temporal? TNotEqual(TPCPatch temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? ToTgeography()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TpcpatchToTgeography(this.Ptr));
        }

        public Temporal? ToTgeometry()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TpcpatchToTgeometry(this.Ptr));
        }

        public TPCBox?[] Tpcboxes()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTPCBoxBlock(Meos.TpointcloudTpcboxes(this.Ptr));
        }

        public Temporal? Transform(uint pcid)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TpointcloudTransform(this.Ptr, pcid));
        }

        public (SpanSet?[], PCPatch?[]) Unnest()
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.TpcpatchUnnest(this.Ptr);

            return (MEOSFactory.WrapSpanSetArray(_answered.Item1), MEOSFactory.WrapPCPatchArray(_answered.Item2));
        }

        public PCPatch? Value()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPCPatch(Meos.TpcpatchValue(this.Ptr));
        }

        public PCPatch? ValueAtTimestamp(DateTime t, bool strict)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _value = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TpcpatchValueAtTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t), strict, _value))
                {
                    return null;
                }

                return MEOSFactory.WrapPCPatch(Marshal.ReadIntPtr(_value));
            }
            finally
            {
                Marshal.FreeHGlobal(_value);
            }
        }

        public PCPatch? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TpcpatchValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return MEOSFactory.WrapPCPatch(Marshal.ReadIntPtr(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public PCPatch?[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPCPatchArray(Meos.TpcpatchValues(this.Ptr));
        }

        public static Temporal? AppendInstantAgg(TPCPatch[] values, string interp, double maxdist, Interval maxt)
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

        public static Temporal? AppendSequenceAgg(TPCPatch[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalAppTseqTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalAppendFinalfn(_state));
        }

        public static Temporal? FromBaseTemp(PCPatch pa, Temporal temp)
        {
            using var _held = MEOSHold.Of(pa, temp);

            return MEOSFactory.WrapTemporal(Meos.TpcpatchFromBaseTemp(pa.Ptr, temp.Ptr));
        }

        public static Temporal? FromEWKB(byte[] wkb)
            => Temporal.FromBinary(wkb);

        public static Temporal? FromEWKT(string str)
            => TPCPatch.FromText(str);

        public static Temporal? FromHexEWKB(string hexwkb)
            => Temporal.FromHexWKB(hexwkb);

        public static Temporal? FromMFJSON(string mfjson)
            => MEOSFactory.WrapTemporal(Meos.TpcpatchFromMfjson(mfjson));

        public static Temporal? FromText(string str)
            => MEOSFactory.WrapTemporal(Meos.TpcpatchIn(str));

        public static Temporal? MergeAgg(TPCPatch[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalMergeTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? TCount(TPCPatch[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalTcountTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? TDensity(TPCPatch[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TpcpatchTdensityTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? TNumPoints(TPCPatch[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TpcpatchTnumPointsTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static TemporalStats? TemporalStats(TPCPatch[] values, int nbins)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalStatsTransfn(_state, _v.Ptr, nbins);
            }

            return MEOSFactory.WrapTemporalStats(Meos.TemporalStatsFinalfn(_state));
        }

        public static NDStats? TspatialStats(TPCPatch[] values, int nbins)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TspatialStatsTransfn(_state, _v.Ptr, nbins);
            }

            return MEOSFactory.WrapNDStats(Meos.TspatialStatsFinalfn(_state));
        }

        public static Temporal? WCount(TPCPatch[] values, Interval interv)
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
