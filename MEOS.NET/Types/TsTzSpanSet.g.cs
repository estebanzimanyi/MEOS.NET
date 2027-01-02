#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The TsTzSpanSet class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TsTzSpanSet : SpanSet
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TsTzSpanSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public int AOverlaps(TAlpha temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public int AOverlaps(TBool temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public int AOverlaps(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public int AOverlaps(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Adjacent(DateTime t)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AdjacentSpansetTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t));
        }

        public bool Adjacent(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AdjacentTstzspansetTbox(this.Ptr, bbox.Ptr);
        }

        public bool Adjacent(Temporal temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Adjacent(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AdjacentTstzspansetStbox(this.Ptr, bbox.Ptr);
        }

        public bool Adjacent(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.AdjacentSpansetSpan(this.Ptr, s.Ptr);
        }

        public bool Adjacent(TsTzSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.AdjacentSpansetSpanset(this.Ptr, ss2.Ptr);
        }

        public bool Adjacent(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Adjacent(TBool temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Adjacent(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Adjacent(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Adjacent(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Adjacent(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Adjacent(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Adjacent(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Adjacent(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Adjacent(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Adjacent(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Adjacent(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Adjacent(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Adjacent(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Adjacent(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Adjacent(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Adjacent(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Adjacent(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Adjacent(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Adjacent(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool After(DateTime t)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AfterSpansetTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t));
        }

        public bool After(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AfterTstzspansetTbox(this.Ptr, bbox.Ptr);
        }

        public bool After(Temporal temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool After(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AfterTstzspansetStbox(this.Ptr, bbox.Ptr);
        }

        public bool After(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool After(TBool temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool After(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool After(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool After(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool After(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool After(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool After(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool After(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool After(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool After(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool After(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool After(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool After(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool After(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool After(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool After(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool After(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool After(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool After(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Before(DateTime t)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.BeforeSpansetTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t));
        }

        public bool Before(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.BeforeTstzspansetTbox(this.Ptr, bbox.Ptr);
        }

        public bool Before(Temporal temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Before(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.BeforeTstzspansetStbox(this.Ptr, bbox.Ptr);
        }

        public bool Before(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Before(TBool temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Before(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Before(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Before(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Before(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Before(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Before(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Before(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Before(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Before(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Before(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Before(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Before(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Before(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Before(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Before(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Before(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Before(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Before(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public Span?[] Bins(Interval duration, DateTime torigin, bool border_inc, Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapSpanBlock(Meos.TstzspansetBins(this.Ptr, _duration, MEOSConvert.ToTimestampTz(torigin), border_inc, zone.Ptr));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public bool Contained(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.ContainedTstzspansetTbox(this.Ptr, bbox.Ptr);
        }

        public bool Contained(Temporal temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contained(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.ContainedTstzspansetStbox(this.Ptr, bbox.Ptr);
        }

        public bool Contained(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedSpansetSpan(this.Ptr, s.Ptr);
        }

        public bool Contained(TsTzSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.ContainedSpansetSpanset(this.Ptr, ss2.Ptr);
        }

        public bool Contained(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contained(TBool temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contained(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contained(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contained(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contained(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contained(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contained(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contained(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contained(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contained(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contained(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contained(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contained(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contained(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contained(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contained(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contained(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contained(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contained(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contains(DateTime t)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.ContainsSpansetTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t));
        }

        public bool Contains(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.ContainsTstzspansetTbox(this.Ptr, bbox.Ptr);
        }

        public bool Contains(Temporal temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contains(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.ContainsTstzspansetStbox(this.Ptr, bbox.Ptr);
        }

        public bool Contains(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainsSpansetSpan(this.Ptr, s.Ptr);
        }

        public bool Contains(TsTzSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.ContainsSpansetSpanset(this.Ptr, ss2.Ptr);
        }

        public bool Contains(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contains(TBool temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contains(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contains(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contains(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contains(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contains(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contains(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contains(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contains(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contains(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contains(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contains(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contains(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contains(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contains(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contains(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contains(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contains(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Contains(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public Interval? Distance(DateTime t)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceSpansetTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t)));
        }

        public Interval? Distance(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTstzspan(this.Ptr, s.Ptr));
        }

        public Interval? Distance(TsTzSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTstzspanset(this.Ptr, ss2.Ptr));
        }

        public Interval? Distance(Temporal temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp.Ptr));
        }

        public Interval? Distance(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTbox(this.Ptr, bbox.Ptr));
        }

        public Interval? Distance(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetStbox(this.Ptr, bbox.Ptr));
        }

        public Interval? Distance(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp.Ptr));
        }

        public Interval? Distance(TBool temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp.Ptr));
        }

        public Interval? Distance(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp.Ptr));
        }

        public Interval? Distance(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp.Ptr));
        }

        public Interval? Distance(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp.Ptr));
        }

        public Interval? Distance(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp.Ptr));
        }

        public Interval? Distance(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp.Ptr));
        }

        public Interval? Distance(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp.Ptr));
        }

        public Interval? Distance(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp.Ptr));
        }

        public Interval? Distance(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp.Ptr));
        }

        public Interval? Distance(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp.Ptr));
        }

        public Interval? Distance(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp.Ptr));
        }

        public Interval? Distance(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp.Ptr));
        }

        public Interval? Distance(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp.Ptr));
        }

        public Interval? Distance(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp.Ptr));
        }

        public Interval? Distance(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp.Ptr));
        }

        public Interval? Distance(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp.Ptr));
        }

        public Interval? Distance(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp.Ptr));
        }

        public Interval? Distance(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp.Ptr));
        }

        public Interval? Distance(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp.Ptr));
        }

        public Interval? Duration(bool boundspan)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToStruct<Interval>(Meos.TstzspansetDuration(this.Ptr, boundspan));
        }

        public int EOverlaps(TAlpha temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public int EOverlaps(TBool temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public int EOverlaps(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public int EOverlaps(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public DateTime EndTimestamptz()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToDateTime(Meos.TstzspansetEndTimestamptz(this.Ptr));
        }

        public SpanSet? Intersection(DateTime t)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpansetTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t)));
        }

        public SpanSet? Intersection(TsTzSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpansetSet(this.Ptr, set.Ptr));
        }

        public SpanSet? Intersection(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpansetSpan(this.Ptr, s.Ptr));
        }

        public SpanSet? Intersection(TsTzSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpansetSpanset(this.Ptr, ss2.Ptr));
        }

        public bool Left(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.LeftSpansetSpan(this.Ptr, s.Ptr);
        }

        public bool Left(TsTzSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.LeftSpansetSpanset(this.Ptr, ss2.Ptr);
        }

        public DateTime Lower()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToDateTime(Meos.TstzspansetLower(this.Ptr));
        }

        public SpanSet? Minus(DateTime t)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpansetTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t)));
        }

        public SpanSet? Minus(TsTzSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpansetSet(this.Ptr, set.Ptr));
        }

        public SpanSet? Minus(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpansetSpan(this.Ptr, s.Ptr));
        }

        public SpanSet? Minus(TsTzSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpansetSpanset(this.Ptr, ss2.Ptr));
        }

        public int NumTimestamps()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TstzspansetNumTimestamps(this.Ptr);
        }

        public bool Overafter(DateTime t)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverafterSpansetTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t));
        }

        public bool Overafter(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverafterTstzspansetTbox(this.Ptr, bbox.Ptr);
        }

        public bool Overafter(Temporal temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overafter(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverafterTstzspansetStbox(this.Ptr, bbox.Ptr);
        }

        public bool Overafter(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overafter(TBool temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overafter(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overafter(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overafter(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overafter(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overafter(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overafter(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overafter(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overafter(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overafter(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overafter(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overafter(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overafter(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overafter(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overafter(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overafter(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overafter(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overafter(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overafter(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overbefore(DateTime t)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverbeforeSpansetTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t));
        }

        public bool Overbefore(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverbeforeTstzspansetTbox(this.Ptr, bbox.Ptr);
        }

        public bool Overbefore(Temporal temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overbefore(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverbeforeTstzspansetStbox(this.Ptr, bbox.Ptr);
        }

        public bool Overbefore(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overbefore(TBool temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overbefore(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overbefore(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overbefore(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overbefore(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overbefore(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overbefore(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overbefore(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overbefore(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overbefore(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overbefore(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overbefore(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overbefore(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overbefore(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overbefore(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overbefore(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overbefore(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overbefore(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overbefore(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overlaps(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverlapsTstzspansetTbox(this.Ptr, bbox.Ptr);
        }

        public bool Overlaps(Temporal temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overlaps(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverlapsTstzspansetStbox(this.Ptr, bbox.Ptr);
        }

        public bool Overlaps(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverlapsSpansetSpan(this.Ptr, s.Ptr);
        }

        public bool Overlaps(TsTzSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.OverlapsSpansetSpanset(this.Ptr, ss2.Ptr);
        }

        public bool Overlaps(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overlaps(TBool temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overlaps(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overlaps(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overlaps(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overlaps(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overlaps(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overlaps(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overlaps(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overlaps(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overlaps(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overlaps(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overlaps(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overlaps(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overlaps(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overlaps(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overlaps(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overlaps(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overlaps(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overlaps(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Overleft(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverleftSpansetSpan(this.Ptr, s.Ptr);
        }

        public bool Overleft(TsTzSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.OverleftSpansetSpanset(this.Ptr, ss2.Ptr);
        }

        public bool Overright(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverrightSpansetSpan(this.Ptr, s.Ptr);
        }

        public bool Overright(TsTzSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.OverrightSpansetSpanset(this.Ptr, ss2.Ptr);
        }

        public bool Right(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.RightSpansetSpan(this.Ptr, s.Ptr);
        }

        public bool Right(TsTzSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.RightSpansetSpanset(this.Ptr, ss2.Ptr);
        }

        public bool Same(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.SameTstzspansetTbox(this.Ptr, bbox.Ptr);
        }

        public bool Same(Temporal temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Same(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.SameTstzspansetStbox(this.Ptr, bbox.Ptr);
        }

        public bool Same(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Same(TBool temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Same(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Same(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Same(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Same(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Same(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Same(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Same(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Same(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Same(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Same(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Same(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Same(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Same(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Same(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Same(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Same(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Same(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public bool Same(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp.Ptr);
        }

        public SpanSet? Scale(Interval duration)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapSpanSet(Meos.TstzspansetScale(this.Ptr, _duration));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public SpanSet? Shift(Interval shift)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _shift = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(shift, _shift, false);
                return MEOSFactory.WrapSpanSet(Meos.TstzspansetShift(this.Ptr, _shift));
            }
            finally
            {
                Marshal.FreeHGlobal(_shift);
            }
        }

        public SpanSet? ShiftScale(Interval shift, Interval duration)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _shift = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(shift, _shift, false);
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapSpanSet(Meos.TstzspansetShiftScale(this.Ptr, _shift, _duration));
            }
            finally
            {
                Marshal.FreeHGlobal(_shift);
                Marshal.FreeHGlobal(_duration);
            }
        }

        public DateTime StartTimestamptz()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToDateTime(Meos.TstzspansetStartTimestamptz(this.Ptr));
        }

        public Set? Timestamps()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.TstzspansetTimestamps(this.Ptr));
        }

        public DateTime? TimestamptzN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TstzspansetTimestamptzN(this.Ptr, n, _result))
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

        public SpanSet? ToDatespanset()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.TstzspansetToDatespanset(this.Ptr));
        }

        public STBox? ToStbox()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBox(Meos.TstzspansetToStbox(this.Ptr));
        }

        public SpanSet? Tprecision(Interval duration, DateTime torigin, Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapSpanSet(Meos.TstzspansetTprecision(this.Ptr, _duration, MEOSConvert.ToTimestampTz(torigin), zone.Ptr));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public SpanSet? Union(DateTime t)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpansetTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t)));
        }

        public SpanSet? Union(TsTzSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpansetSet(this.Ptr, set.Ptr));
        }

        public SpanSet? Union(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpansetSpan(this.Ptr, s.Ptr));
        }

        public SpanSet? Union(TsTzSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpansetSpanset(this.Ptr, ss2.Ptr));
        }

        public DateTime Upper()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToDateTime(Meos.TstzspansetUpper(this.Ptr));
        }

        public static SpanSet? FromText(string str)
            => MEOSFactory.WrapSpanSet(Meos.TstzspansetIn(str));

        public static SpanSet? FromTimestamptz(DateTime t)
            => MEOSFactory.WrapSpanSet(Meos.TimestamptzToSpanset(MEOSConvert.ToTimestampTz(t)));

        public static SpanSet? Minus(DateTime t, SpanSet ss)
        {
            using var _held = MEOSHold.Of(ss);

            return MEOSFactory.WrapSpanSet(Meos.MinusTimestamptzSpanset(MEOSConvert.ToTimestampTz(t), ss.Ptr));
        }

        public static bool Overafter(DateTime t, SpanSet ss)
        {
            using var _held = MEOSHold.Of(ss);

            return Meos.OverafterTimestamptzSpanset(MEOSConvert.ToTimestampTz(t), ss.Ptr);
        }

        public static bool Overbefore(DateTime t, SpanSet ss)
        {
            using var _held = MEOSHold.Of(ss);

            return Meos.OverbeforeTimestamptzSpanset(MEOSConvert.ToTimestampTz(t), ss.Ptr);
        }

    }
}
