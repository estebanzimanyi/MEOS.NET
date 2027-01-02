#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>Superclass of every temporal type; temporal_* functions are late-bound over `subtype` and `temptype`.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class Temporal : MEOSObject
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal Temporal(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public int AEqual(Temporal temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int AGreaterEqual(Temporal temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysGeTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int AGreaterThan(Temporal temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysGtTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int ALessEqual(Temporal temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysLeTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int ALessThan(Temporal temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysLtTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int ANotEqual(Temporal temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int AOverlaps(Temporal temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysOverlapsTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public bool Adjacent(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.AdjacentTemporalTstzspan(this.Ptr, s.Ptr);
        }

        public bool Adjacent(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.AdjacentTemporalTstzspanset(this.Ptr, ss.Ptr);
        }

        public bool After(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.AfterTemporalTstzspan(this.Ptr, s.Ptr);
        }

        public bool After(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.AfterTemporalTstzspanset(this.Ptr, ss.Ptr);
        }

        public Temporal? AfterTimestamptz(DateTime t, bool strict)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TemporalAfterTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t), strict));
        }

        public Temporal? AppendTinstant(Temporal inst, string interp, double maxdist, Interval? maxt, bool expand)
        {
            using var _held = MEOSHold.Of(this, inst);

            IntPtr _maxt = maxt is null ? IntPtr.Zero : Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                if (maxt is not null) Marshal.StructureToPtr(maxt.Value, _maxt, false);
                var _answer = MEOSFactory.WrapTemporal(Meos.TemporalAppendTinstant(this.Ptr, inst.Ptr, Meos.InterptypeFromString(interp), maxdist, _maxt, expand));
                MEOSObject.Relinquish(this);
                return _answer;
            }
            finally
            {
                Marshal.FreeHGlobal(_maxt);
            }
        }

        public Temporal? AppendTsequence(Temporal seq, bool expand)
        {
            using var _held = MEOSHold.Of(this, seq);

            var _answer = MEOSFactory.WrapTemporal(Meos.TemporalAppendTsequence(this.Ptr, seq.Ptr, expand));
            MEOSObject.Relinquish(this);
            return _answer;
        }

        public byte[]? AsBinary(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.TemporalAsWkb(this.Ptr, variant, _size_out);
                if (_bytes == IntPtr.Zero)
                {
                    return null;
                }

                try
                {
                    byte[] _wkb = new byte[Marshal.ReadInt64(_size_out)];
                    Marshal.Copy(_bytes, _wkb, 0, _wkb.Length);
                    return _wkb;
                }
                finally
                {
                    MEOSHandle.FreeWithC(_bytes);
                }
            }
            finally
            {
                Marshal.FreeHGlobal(_size_out);
            }
        }

        public string AsHexWKB(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TemporalAsHexwkb(this.Ptr, variant);
        }

        public string AsMFJSON(int option, int flags, int maxdd, string srs)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TemporalAsMfjson(this.Ptr, option, flags, maxdd, srs);
        }

        public string AsText(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TemporalOut(this.Ptr, maxdd);
        }

        public Temporal? AsTinstant()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TemporalAsTinstant(this.Ptr));
        }

        public Temporal? AsTsequence(string interp)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TemporalAsTsequence(this.Ptr, Meos.InterptypeFromString(interp)));
        }

        public Temporal? AsTsequenceset(string interp)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TemporalAsTsequenceset(this.Ptr, Meos.InterptypeFromString(interp)));
        }

        public Temporal? AtMax()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TemporalAtMax(this.Ptr));
        }

        public Temporal? AtMin()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TemporalAtMin(this.Ptr));
        }

        public Temporal? AtTimestamptz(DateTime t)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TemporalAtTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t)));
        }

        public Temporal? AtTstzset(Set s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapTemporal(Meos.TemporalAtTstzset(this.Ptr, s.Ptr));
        }

        public Temporal? AtTstzspan(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapTemporal(Meos.TemporalAtTstzspan(this.Ptr, s.Ptr));
        }

        public Temporal? AtTstzspanset(SpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapTemporal(Meos.TemporalAtTstzspanset(this.Ptr, ss.Ptr));
        }

        public Temporal? AtValues(Set set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapTemporal(Meos.TemporalAtValues(this.Ptr, set.Ptr));
        }

        public double AverageHausdorffDistance(Temporal temp2, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.TemporalAverageHausdorffDistance(this.Ptr, temp2.Ptr, spheroid);
        }

        public string? BasetypeName()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TemporalBasetypeName(this.Ptr);
        }

        public bool Before(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.BeforeTemporalTstzspan(this.Ptr, s.Ptr);
        }

        public bool Before(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.BeforeTemporalTstzspanset(this.Ptr, ss.Ptr);
        }

        public Temporal? BeforeTimestamptz(DateTime t, bool strict)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TemporalBeforeTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t), strict));
        }

        public int Cmp(Temporal temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.TemporalCmp(this.Ptr, temp2.Ptr);
        }

        public bool Contained(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedTemporalTstzspan(this.Ptr, s.Ptr);
        }

        public bool Contained(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.ContainedTemporalTstzspanset(this.Ptr, ss.Ptr);
        }

        public bool Contains(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainsTemporalTstzspan(this.Ptr, s.Ptr);
        }

        public bool Contains(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.ContainsTemporalTstzspanset(this.Ptr, ss.Ptr);
        }

        public Temporal? Copy()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TemporalCopy(this.Ptr));
        }

        public Temporal? DeleteTimestamptz(DateTime t, bool connect)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TemporalDeleteTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t), connect));
        }

        public Temporal? DeleteTstzset(Set s, bool connect)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapTemporal(Meos.TemporalDeleteTstzset(this.Ptr, s.Ptr, connect));
        }

        public Temporal? DeleteTstzspan(Span s, bool connect)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapTemporal(Meos.TemporalDeleteTstzspan(this.Ptr, s.Ptr, connect));
        }

        public Temporal? DeleteTstzspanset(SpanSet ss, bool connect)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapTemporal(Meos.TemporalDeleteTstzspanset(this.Ptr, ss.Ptr, connect));
        }

        public Temporal? Derivative()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TemporalDerivative(this.Ptr));
        }

        public Temporal? DouglasPeuckerSimplify(double dist, bool syncdist)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TemporalDouglasPeuckerSimplify(this.Ptr, dist, syncdist));
        }

        public Interval? Duration(bool boundspan)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToStruct<Interval>(Meos.TemporalDuration(this.Ptr, boundspan));
        }

        public double DynTimeWarpDistance(Temporal temp2, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.TemporalDynTimeWarpDistance(this.Ptr, temp2.Ptr, spheroid);
        }

        public Match[] DynTimeWarpPath(Temporal temp2, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSConvert.ToStructArray<Match>(Meos.TemporalDynTimeWarpPath(this.Ptr, temp2.Ptr, spheroid), true);
        }

        public int EEqual(Temporal temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int EGreaterEqual(Temporal temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverGeTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int EGreaterThan(Temporal temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverGtTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int ELessEqual(Temporal temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverLeTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int ELessThan(Temporal temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverLtTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int ENotEqual(Temporal temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int EOverlaps(Temporal temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverOverlapsTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public Temporal? EndInstant()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TemporalEndInstant(this.Ptr));
        }

        public Temporal? EndSequence()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TemporalEndSequence(this.Ptr));
        }

        public DateTime EndTimestamptz()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToDateTime(Meos.TemporalEndTimestamptz(this.Ptr));
        }

        public bool Eq(Temporal temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.TemporalEq(this.Ptr, temp2.Ptr);
        }

        public Temporal? ExtendedKalmanFilter(double gate, double q, double variance, bool to_drop)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TemporalExtendedKalmanFilter(this.Ptr, gate, q, variance, to_drop));
        }

        public double FrechetDistance(Temporal temp2, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.TemporalFrechetDistance(this.Ptr, temp2.Ptr, spheroid);
        }

        public Match[] FrechetDistancePath(Temporal temp2, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSConvert.ToStructArray<Match>(Meos.TemporalFrechetDistancePath(this.Ptr, temp2.Ptr, spheroid), true);
        }

        public bool Ge(Temporal temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.TemporalGe(this.Ptr, temp2.Ptr);
        }

        public bool Gt(Temporal temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.TemporalGt(this.Ptr, temp2.Ptr);
        }

        public uint Hash()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TemporalHash(this.Ptr);
        }

        public ulong HashExtended(ulong seed)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TemporalHashExtended(this.Ptr, seed);
        }

        public double HausdorffDistance(Temporal temp2, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.TemporalHausdorffDistance(this.Ptr, temp2.Ptr, spheroid);
        }

        public Temporal? Insert(Temporal temp2, bool connect)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TemporalInsert(this.Ptr, temp2.Ptr, connect));
        }

        public Temporal? InstantN(int n)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TemporalInstantN(this.Ptr, n));
        }

        public Temporal?[] Instants()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporalArray(Meos.TemporalInstants(this.Ptr));
        }

        public string? Interp()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TemporalInterp(this.Ptr);
        }

        public double LcssDistance(Temporal temp2, double epsilon, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.TemporalLcssDistance(this.Ptr, temp2.Ptr, epsilon, spheroid);
        }

        public bool Le(Temporal temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.TemporalLe(this.Ptr, temp2.Ptr);
        }

        public bool LowerInc()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TemporalLowerInc(this.Ptr);
        }

        public bool Lt(Temporal temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.TemporalLt(this.Ptr, temp2.Ptr);
        }

        public Temporal? MaxDistSimplify(double dist, bool syncdist)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TemporalMaxDistSimplify(this.Ptr, dist, syncdist));
        }

        public Temporal? MaxInstant()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TemporalMaxInstant(this.Ptr));
        }

        public int MemSize()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TemporalMemSize(this.Ptr);
        }

        public Temporal? Merge(Temporal? temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TemporalMerge(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Span?[] MergeEachNSpans(int elem_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanBlock(Meos.TemporalMergeEachNSpans(this.Ptr, elem_count));
        }

        public Span?[] MergeNSpans(int span_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanBlock(Meos.TemporalMergeNSpans(this.Ptr, span_count));
        }

        public Span?[] MergeQuerySpans(Span query)
        {
            using var _held = MEOSHold.Of(this, query);

            return MEOSFactory.WrapSpanBlock(Meos.TemporalMergeQuerySpans(this.Ptr, query.Ptr));
        }

        public Temporal? MinDistSimplify(double dist)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TemporalMinDistSimplify(this.Ptr, dist));
        }

        public Temporal? MinInstant()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TemporalMinInstant(this.Ptr));
        }

        public Temporal? MinTimeDeltaSimplify(Interval mint)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _mint = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(mint, _mint, false);
                return MEOSFactory.WrapTemporal(Meos.TemporalMinTimeDeltaSimplify(this.Ptr, _mint));
            }
            finally
            {
                Marshal.FreeHGlobal(_mint);
            }
        }

        public Temporal? MinusMax()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TemporalMinusMax(this.Ptr));
        }

        public Temporal? MinusMin()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TemporalMinusMin(this.Ptr));
        }

        public Temporal? MinusTimestamptz(DateTime t)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TemporalMinusTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t)));
        }

        public Temporal? MinusTstzset(Set s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapTemporal(Meos.TemporalMinusTstzset(this.Ptr, s.Ptr));
        }

        public Temporal? MinusTstzspan(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapTemporal(Meos.TemporalMinusTstzspan(this.Ptr, s.Ptr));
        }

        public Temporal? MinusTstzspanset(SpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapTemporal(Meos.TemporalMinusTstzspanset(this.Ptr, ss.Ptr));
        }

        public Temporal? MinusValues(Set set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapTemporal(Meos.TemporalMinusValues(this.Ptr, set.Ptr));
        }

        public bool Ne(Temporal temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.TemporalNe(this.Ptr, temp2.Ptr);
        }

        public int NumInstants()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TemporalNumInstants(this.Ptr);
        }

        public int NumSequences()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TemporalNumSequences(this.Ptr);
        }

        public int NumTimestamps()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TemporalNumTimestamps(this.Ptr);
        }

        public Temporal? Occurrence(DateTime reference, DateTime origin)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TemporalOccurrence(this.Ptr, MEOSConvert.ToTimestampTz(reference), MEOSConvert.ToTimestampTz(origin)));
        }

        public Set? OccurrenceOrigins(DateTime reference, Set origins, Span s)
        {
            using var _held = MEOSHold.Of(this, origins, s);

            return MEOSFactory.WrapSet(Meos.TemporalOccurrenceOrigins(this.Ptr, MEOSConvert.ToTimestampTz(reference), origins.Ptr, s.Ptr));
        }

        public (Temporal?[], DateTime[]) Occurrences(DateTime reference, Set origins, Span s)
        {
            using var _held = MEOSHold.Of(this, origins, s);

            var _answered = Meos.TemporalOccurrences(this.Ptr, MEOSConvert.ToTimestampTz(reference), origins.Ptr, s.Ptr);

            return (MEOSFactory.WrapTemporalArray(_answered.Item1), MEOSConvert.ToDateTimeArray(_answered.Item2));
        }

        public bool Overafter(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverafterTemporalTstzspan(this.Ptr, s.Ptr);
        }

        public bool Overafter(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.OverafterTemporalTstzspanset(this.Ptr, ss.Ptr);
        }

        public bool Overbefore(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverbeforeTemporalTstzspan(this.Ptr, s.Ptr);
        }

        public bool Overbefore(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.OverbeforeTemporalTstzspanset(this.Ptr, ss.Ptr);
        }

        public bool Overlaps(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverlapsTemporalTstzspan(this.Ptr, s.Ptr);
        }

        public bool Overlaps(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.OverlapsTemporalTstzspanset(this.Ptr, ss.Ptr);
        }

        public Temporal? ReachabilityFilter(double maxspeed)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TemporalReachabilityFilter(this.Ptr, maxspeed));
        }

        public Temporal? Round(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TemporalRound(this.Ptr, maxdd));
        }

        public bool Same(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.SameTemporalTstzspan(this.Ptr, s.Ptr);
        }

        public bool Same(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.SameTemporalTstzspanset(this.Ptr, ss.Ptr);
        }

        public Temporal? ScaleTime(Interval duration)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapTemporal(Meos.TemporalScaleTime(this.Ptr, _duration));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public Temporal? SegmentMaxDuration(Interval duration, bool strict)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapTemporal(Meos.TemporalSegmentMaxDuration(this.Ptr, _duration, strict));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public Temporal? SegmentMinDuration(Interval duration, bool strict)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapTemporal(Meos.TemporalSegmentMinDuration(this.Ptr, _duration, strict));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public Temporal?[] Segments()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporalArray(Meos.TemporalSegments(this.Ptr));
        }

        public Temporal? SequenceN(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TemporalSequenceN(this.Ptr, i));
        }

        public Temporal?[] Sequences()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporalArray(Meos.TemporalSequences(this.Ptr));
        }

        public Temporal? SetInterp(string interp)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TemporalSetInterp(this.Ptr, Meos.InterptypeFromString(interp)));
        }

        public Temporal? ShiftScaleTime(Interval shift, Interval duration)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _shift = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(shift, _shift, false);
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapTemporal(Meos.TemporalShiftScaleTime(this.Ptr, _shift, _duration));
            }
            finally
            {
                Marshal.FreeHGlobal(_shift);
                Marshal.FreeHGlobal(_duration);
            }
        }

        public Temporal? ShiftTime(Interval shift)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _shift = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(shift, _shift, false);
                return MEOSFactory.WrapTemporal(Meos.TemporalShiftTime(this.Ptr, _shift));
            }
            finally
            {
                Marshal.FreeHGlobal(_shift);
            }
        }

        public byte[]? Sortkey()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.TemporalSortkey(this.Ptr, _size);
                if (_bytes == IntPtr.Zero)
                {
                    return null;
                }

                try
                {
                    byte[] _wkb = new byte[Marshal.ReadInt64(_size)];
                    Marshal.Copy(_bytes, _wkb, 0, _wkb.Length);
                    return _wkb;
                }
                finally
                {
                    MEOSHandle.FreeWithC(_bytes);
                }
            }
            finally
            {
                Marshal.FreeHGlobal(_size);
            }
        }

        public Span?[] Spans()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanBlock(Meos.TemporalSpans(this.Ptr));
        }

        public Span?[] SplitEachNSpans(int elem_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanBlock(Meos.TemporalSplitEachNSpans(this.Ptr, elem_count));
        }

        public Span?[] SplitNSpans(int span_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanBlock(Meos.TemporalSplitNSpans(this.Ptr, span_count));
        }

        public Temporal? StartInstant()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TemporalStartInstant(this.Ptr));
        }

        public Temporal? StartSequence()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TemporalStartSequence(this.Ptr));
        }

        public DateTime StartTimestamptz()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToDateTime(Meos.TemporalStartTimestamptz(this.Ptr));
        }

        public Temporal? Stops(double maxdist, Interval minduration)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _minduration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(minduration, _minduration, false);
                return MEOSFactory.WrapTemporal(Meos.TemporalStops(this.Ptr, maxdist, _minduration));
            }
            finally
            {
                Marshal.FreeHGlobal(_minduration);
            }
        }

        public string? Subtype()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TemporalSubtype(this.Ptr);
        }

        public Temporal? TEqual(Temporal temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? TGreaterEqual(Temporal temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TgeTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? TGreaterThan(Temporal temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TgtTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? TLessEqual(Temporal temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TleTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? TLessThan(Temporal temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TltTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? TNotEqual(Temporal temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public SpanSet? Time()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.TemporalTime(this.Ptr));
        }

        public Span?[] TimeBins(Interval duration, DateTime torigin, bool border_inc, Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapSpanBlock(Meos.TemporalTimeBins(this.Ptr, _duration, MEOSConvert.ToTimestampTz(torigin), border_inc, zone.Ptr));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public (Temporal?[], DateTime[]) TimeSplit(Interval duration, DateTime torigin, bool border_inc, Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                var _answered = Meos.TemporalTimeSplit(this.Ptr, _duration, MEOSConvert.ToTimestampTz(torigin), border_inc, zone.Ptr);

                return (MEOSFactory.WrapTemporalArray(_answered.Item1), MEOSConvert.ToDateTimeArray(_answered.Item2));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public long[] Timestamps()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TemporalTimestamps(this.Ptr);
        }

        public DateTime? TimestamptzN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TemporalTimestamptzN(this.Ptr, n, _result))
                {
                    return null;
                }

                return MEOSConvert.ToDateTime(Marshal.ReadInt64(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public SkipList? ToTaggstate()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSkipList(Meos.TemporalToTaggstate(this.Ptr));
        }

        public Span? ToTstzspan()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.TemporalToTstzspan(this.Ptr));
        }

        public Temporal? Tprecision(Interval duration, DateTime torigin, Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapTemporal(Meos.TemporalTprecision(this.Ptr, _duration, MEOSConvert.ToTimestampTz(torigin), zone.Ptr));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public Temporal? Tsample(Interval duration, DateTime torigin, string interp, Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapTemporal(Meos.TemporalTsample(this.Ptr, _duration, MEOSConvert.ToTimestampTz(torigin), Meos.InterptypeFromString(interp), zone.Ptr));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public Temporal? Update(Temporal temp2, bool connect)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TemporalUpdate(this.Ptr, temp2.Ptr, connect));
        }

        public bool UpperInc()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TemporalUpperInc(this.Ptr);
        }

        public Set? Valueset()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.TemporalValueset(this.Ptr));
        }

        public static byte[] AsTextArray(Temporal[] temparr, int maxdd)
        {
            using var _held = MEOSHold.Of([.. temparr]);

            IntPtr[] _temparrValues = new IntPtr[temparr.Length];
            for (int i = 0; i < temparr.Length; i++)
            {
                _temparrValues[i] = temparr[i].Ptr;
            }

            GCHandle _temparr = GCHandle.Alloc(_temparrValues, GCHandleType.Pinned);
            try
            {
                return Meos.TemparrOut(_temparr.AddrOfPinnedObject(), temparr.Length, maxdd);
            }
            finally
            {
                _temparr.Free();
            }
        }

        public static Temporal? FromBinary(byte[] wkb)
        {
            GCHandle _wkb = GCHandle.Alloc(wkb, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTemporal(Meos.TemporalFromWkb(_wkb.AddrOfPinnedObject(), (ulong) wkb.Length));
            }
            finally
            {
                _wkb.Free();
            }
        }

        public static Temporal? FromHexWKB(string hexwkb)
            => MEOSFactory.WrapTemporal(Meos.TemporalFromHexwkb(hexwkb));

        public static Temporal? MergeArray(Temporal[] temparr)
        {
            using var _held = MEOSHold.Of([.. temparr]);

            IntPtr[] _temparrValues = new IntPtr[temparr.Length];
            for (int i = 0; i < temparr.Length; i++)
            {
                _temparrValues[i] = temparr[i].Ptr;
            }

            GCHandle _temparr = GCHandle.Alloc(_temparrValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTemporal(Meos.TemporalMergeArray(_temparr.AddrOfPinnedObject(), temparr.Length));
            }
            finally
            {
                _temparr.Free();
            }
        }

        public static double OccurrencesRows(double origins, double origins_length, double duration, Span s)
        {
            using var _held = MEOSHold.Of(s);

            return Meos.TemporalOccurrencesRows(origins, origins_length, duration, s.Ptr);
        }

    }
}
