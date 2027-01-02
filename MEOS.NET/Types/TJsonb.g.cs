#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The TJsonb class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TJsonb : TAlpha
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TJsonb(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int AEqual(Jsonb jb)
        {
            using var _held = MEOSHold.Of(this, jb);

            return Meos.AlwaysEqTjsonbJsonb(this.Ptr, jb.Ptr);
        }

        public int AEqual(TJsonb temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTjsonbTjsonb(this.Ptr, temp2.Ptr);
        }

        public int ANotEqual(Jsonb jb)
        {
            using var _held = MEOSHold.Of(this, jb);

            return Meos.AlwaysNeTjsonbJsonb(this.Ptr, jb.Ptr);
        }

        public int ANotEqual(TJsonb temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTjsonbTjsonb(this.Ptr, temp2.Ptr);
        }

        public int AOverlaps(TJsonb temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysOverlapsTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public bool Adjacent(TJsonb temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdjacentTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public bool After(TJsonb temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AfterTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public Temporal? ArrayElement(int idx, string null_handle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TjsonbArrayElement(this.Ptr, idx, Meos.NullhandletypeFromString(null_handle)));
        }

        public Temporal? ArrayElementText(int idx, string null_handle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TjsonbArrayElementText(this.Ptr, idx, Meos.NullhandletypeFromString(null_handle)));
        }

        public Temporal? ArrayLength()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TjsonbArrayLength(this.Ptr));
        }

        public Temporal? AtValue(Jsonb jsb)
        {
            using var _held = MEOSHold.Of(this, jsb);

            return MEOSFactory.WrapTemporal(Meos.TjsonbAtValue(this.Ptr, jsb.Ptr));
        }

        public bool Before(TJsonb temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BeforeTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public bool Contained(TJsonb temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainedTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public bool Contains(TJsonb temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainsTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public Temporal? Delete(Text key)
        {
            using var _held = MEOSHold.Of(this, key);

            return MEOSFactory.WrapTemporal(Meos.TjsonbDelete(this.Ptr, key.Ptr));
        }

        public Temporal? DeleteArray(Text[] keys)
        {
            using var _held = MEOSHold.Of([this, .. keys]);

            IntPtr[] _keysValues = new IntPtr[keys.Length];
            for (int i = 0; i < keys.Length; i++)
            {
                _keysValues[i] = keys[i].Ptr;
            }

            GCHandle _keys = GCHandle.Alloc(_keysValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTemporal(Meos.TjsonbDeleteArray(this.Ptr, _keys.AddrOfPinnedObject(), keys.Length));
            }
            finally
            {
                _keys.Free();
            }
        }

        public Temporal? DeleteIndex(int idx)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TjsonbDeleteIndex(this.Ptr, idx));
        }

        public Temporal? DeletePath(Text[] path_elems)
        {
            using var _held = MEOSHold.Of([this, .. path_elems]);

            IntPtr[] _path_elemsValues = new IntPtr[path_elems.Length];
            for (int i = 0; i < path_elems.Length; i++)
            {
                _path_elemsValues[i] = path_elems[i].Ptr;
            }

            GCHandle _path_elems = GCHandle.Alloc(_path_elemsValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTemporal(Meos.TjsonbDeletePath(this.Ptr, _path_elems.AddrOfPinnedObject(), path_elems.Length));
            }
            finally
            {
                _path_elems.Free();
            }
        }

        public int EEqual(Jsonb jb)
        {
            using var _held = MEOSHold.Of(this, jb);

            return Meos.EverEqTjsonbJsonb(this.Ptr, jb.Ptr);
        }

        public int EEqual(TJsonb temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTjsonbTjsonb(this.Ptr, temp2.Ptr);
        }

        public int ENotEqual(Jsonb jb)
        {
            using var _held = MEOSHold.Of(this, jb);

            return Meos.EverNeTjsonbJsonb(this.Ptr, jb.Ptr);
        }

        public int ENotEqual(TJsonb temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTjsonbTjsonb(this.Ptr, temp2.Ptr);
        }

        public int EOverlaps(TJsonb temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverOverlapsTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public Jsonb? EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapJsonb(Meos.TjsonbEndValue(this.Ptr));
        }

        public Temporal? Exists(Text key)
        {
            using var _held = MEOSHold.Of(this, key);

            return MEOSFactory.WrapTemporal(Meos.TjsonbExists(this.Ptr, key.Ptr));
        }

        public Temporal? ExistsAll(Text[] keys)
        {
            using var _held = MEOSHold.Of([this, .. keys]);

            IntPtr[] _keysValues = new IntPtr[keys.Length];
            for (int i = 0; i < keys.Length; i++)
            {
                _keysValues[i] = keys[i].Ptr;
            }

            GCHandle _keys = GCHandle.Alloc(_keysValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTemporal(Meos.TjsonbExistsAll(this.Ptr, _keys.AddrOfPinnedObject(), keys.Length));
            }
            finally
            {
                _keys.Free();
            }
        }

        public Temporal? ExistsAny(Text[] keys)
        {
            using var _held = MEOSHold.Of([this, .. keys]);

            IntPtr[] _keysValues = new IntPtr[keys.Length];
            for (int i = 0; i < keys.Length; i++)
            {
                _keysValues[i] = keys[i].Ptr;
            }

            GCHandle _keys = GCHandle.Alloc(_keysValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTemporal(Meos.TjsonbExistsAny(this.Ptr, _keys.AddrOfPinnedObject(), keys.Length));
            }
            finally
            {
                _keys.Free();
            }
        }

        public Temporal? ExistsArray(Text[] keys, bool any)
        {
            using var _held = MEOSHold.Of([this, .. keys]);

            IntPtr[] _keysValues = new IntPtr[keys.Length];
            for (int i = 0; i < keys.Length; i++)
            {
                _keysValues[i] = keys[i].Ptr;
            }

            GCHandle _keys = GCHandle.Alloc(_keysValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTemporal(Meos.TjsonbExistsArray(this.Ptr, _keys.AddrOfPinnedObject(), keys.Length, any));
            }
            finally
            {
                _keys.Free();
            }
        }

        public Temporal? ExtractPath(Text[] path_elems, string null_handle)
        {
            using var _held = MEOSHold.Of([this, .. path_elems]);

            IntPtr[] _path_elemsValues = new IntPtr[path_elems.Length];
            for (int i = 0; i < path_elems.Length; i++)
            {
                _path_elemsValues[i] = path_elems[i].Ptr;
            }

            GCHandle _path_elems = GCHandle.Alloc(_path_elemsValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTemporal(Meos.TjsonbExtractPath(this.Ptr, _path_elems.AddrOfPinnedObject(), path_elems.Length, Meos.NullhandletypeFromString(null_handle)));
            }
            finally
            {
                _path_elems.Free();
            }
        }

        public Temporal? ExtractPathText(Text[] path_elems, string null_handle)
        {
            using var _held = MEOSHold.Of([this, .. path_elems]);

            IntPtr[] _path_elemsValues = new IntPtr[path_elems.Length];
            for (int i = 0; i < path_elems.Length; i++)
            {
                _path_elemsValues[i] = path_elems[i].Ptr;
            }

            GCHandle _path_elems = GCHandle.Alloc(_path_elemsValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTemporal(Meos.TjsonbExtractPathText(this.Ptr, _path_elems.AddrOfPinnedObject(), path_elems.Length, Meos.NullhandletypeFromString(null_handle)));
            }
            finally
            {
                _path_elems.Free();
            }
        }

        public Temporal? MinusValue(Jsonb jsb)
        {
            using var _held = MEOSHold.Of(this, jsb);

            return MEOSFactory.WrapTemporal(Meos.TjsonbMinusValue(this.Ptr, jsb.Ptr));
        }

        public Temporal? ObjectField(Text key, string null_handle)
        {
            using var _held = MEOSHold.Of(this, key);

            return MEOSFactory.WrapTemporal(Meos.TjsonbObjectField(this.Ptr, key.Ptr, Meos.NullhandletypeFromString(null_handle)));
        }

        public Temporal? ObjectFieldText(Text key, string null_handle)
        {
            using var _held = MEOSHold.Of(this, key);

            return MEOSFactory.WrapTemporal(Meos.TjsonbObjectFieldText(this.Ptr, key.Ptr, Meos.NullhandletypeFromString(null_handle)));
        }

        public bool Overafter(TJsonb temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverafterTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public bool Overbefore(TJsonb temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbeforeTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public bool Overlaps(TJsonb temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverlapsTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public Temporal? PathExists(JsonPath jp, Jsonb vars, bool silent, bool tz)
        {
            using var _held = MEOSHold.Of(this, jp, vars);

            return MEOSFactory.WrapTemporal(Meos.TjsonbPathExists(this.Ptr, jp.Ptr, vars.Ptr, silent, tz));
        }

        public Temporal? PathMatch(JsonPath jp, Jsonb vars, bool silent, bool tz)
        {
            using var _held = MEOSHold.Of(this, jp, vars);

            return MEOSFactory.WrapTemporal(Meos.TjsonbPathMatch(this.Ptr, jp.Ptr, vars.Ptr, silent, tz));
        }

        public Temporal? PathQueryArray(JsonPath jp, Jsonb vars, bool silent, bool tz)
        {
            using var _held = MEOSHold.Of(this, jp, vars);

            return MEOSFactory.WrapTemporal(Meos.TjsonbPathQueryArray(this.Ptr, jp.Ptr, vars.Ptr, silent, tz));
        }

        public Temporal? PathQueryFirst(JsonPath jp, Jsonb vars, bool silent, bool tz)
        {
            using var _held = MEOSHold.Of(this, jp, vars);

            return MEOSFactory.WrapTemporal(Meos.TjsonbPathQueryFirst(this.Ptr, jp.Ptr, vars.Ptr, silent, tz));
        }

        public Temporal? Pretty()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TjsonbPretty(this.Ptr));
        }

        public bool Same(TJsonb temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.SameTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public Temporal? Set(Text[] keys, Jsonb newjb, bool create)
        {
            using var _held = MEOSHold.Of([this, .. keys, newjb]);

            IntPtr[] _keysValues = new IntPtr[keys.Length];
            for (int i = 0; i < keys.Length; i++)
            {
                _keysValues[i] = keys[i].Ptr;
            }

            GCHandle _keys = GCHandle.Alloc(_keysValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTemporal(Meos.TjsonbSet(this.Ptr, _keys.AddrOfPinnedObject(), keys.Length, newjb.Ptr, create));
            }
            finally
            {
                _keys.Free();
            }
        }

        public Temporal? SetLax(Text[] keys, Jsonb? newjb, bool create, Text null_handle)
        {
            using var _held = MEOSHold.Of([this, .. keys, newjb, null_handle]);

            IntPtr[] _keysValues = new IntPtr[keys.Length];
            for (int i = 0; i < keys.Length; i++)
            {
                _keysValues[i] = keys[i].Ptr;
            }

            GCHandle _keys = GCHandle.Alloc(_keysValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTemporal(Meos.TjsonbSetLax(this.Ptr, _keys.AddrOfPinnedObject(), keys.Length, newjb?.Ptr ?? IntPtr.Zero, create, null_handle.Ptr));
            }
            finally
            {
                _keys.Free();
            }
        }

        public Jsonb? StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapJsonb(Meos.TjsonbStartValue(this.Ptr));
        }

        public Temporal? StripNulls(bool strip_in_arrays)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TjsonbStripNulls(this.Ptr, strip_in_arrays));
        }

        public Temporal? TConcat(Jsonb jb)
        {
            using var _held = MEOSHold.Of(this, jb);

            return MEOSFactory.WrapTemporal(Meos.ConcatTjsonbJsonb(this.Ptr, jb.Ptr));
        }

        public Temporal? TConcat(TJsonb temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.ConcatTjsonbTjsonb(this.Ptr, temp2.Ptr));
        }

        public Temporal? TEqual(Jsonb jb)
        {
            using var _held = MEOSHold.Of(this, jb);

            return MEOSFactory.WrapTemporal(Meos.TeqTjsonbJsonb(this.Ptr, jb.Ptr));
        }

        public Temporal? TEqual(TJsonb temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? TNotEqual(Jsonb jb)
        {
            using var _held = MEOSHold.Of(this, jb);

            return MEOSFactory.WrapTemporal(Meos.TneTjsonbJsonb(this.Ptr, jb.Ptr));
        }

        public Temporal? TNotEqual(TJsonb temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? TjsonbContained(Jsonb jb)
        {
            using var _held = MEOSHold.Of(this, jb);

            return MEOSFactory.WrapTemporal(Meos.ContainedTjsonbJsonb(this.Ptr, jb.Ptr));
        }

        public Temporal? TjsonbContained(TJsonb temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.ContainedTjsonbTjsonb(this.Ptr, temp2.Ptr));
        }

        public Temporal? TjsonbContains(Jsonb jb)
        {
            using var _held = MEOSHold.Of(this, jb);

            return MEOSFactory.WrapTemporal(Meos.ContainsTjsonbJsonb(this.Ptr, jb.Ptr));
        }

        public Temporal? TjsonbContains(TJsonb temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.ContainsTjsonbTjsonb(this.Ptr, temp2.Ptr));
        }

        public Temporal? TjsonbInsert(Text[] keys, Jsonb newjb, bool after)
        {
            using var _held = MEOSHold.Of([this, .. keys, newjb]);

            IntPtr[] _keysValues = new IntPtr[keys.Length];
            for (int i = 0; i < keys.Length; i++)
            {
                _keysValues[i] = keys[i].Ptr;
            }

            GCHandle _keys = GCHandle.Alloc(_keysValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTemporal(Meos.TjsonbInsert(this.Ptr, _keys.AddrOfPinnedObject(), keys.Length, newjb.Ptr, after));
            }
            finally
            {
                _keys.Free();
            }
        }

        public Temporal? ToTbigint(string key, string null_handle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TjsonbToTbigint(this.Ptr, key, Meos.NullhandletypeFromString(null_handle)));
        }

        public Temporal? ToTbool(string key, string null_handle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TjsonbToTbool(this.Ptr, key, Meos.NullhandletypeFromString(null_handle)));
        }

        public Temporal? ToTfloat(string key, string interp, string null_handle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TjsonbToTfloat(this.Ptr, key, Meos.InterptypeFromString(interp), Meos.NullhandletypeFromString(null_handle)));
        }

        public Temporal? ToTgeogpoint(string key, string interp, string null_handle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TjsonbToTgeogpoint(this.Ptr, key, Meos.InterptypeFromString(interp), Meos.NullhandletypeFromString(null_handle)));
        }

        public Temporal? ToTgeography(string key, string null_handle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TjsonbToTgeography(this.Ptr, key, Meos.NullhandletypeFromString(null_handle)));
        }

        public Temporal? ToTgeometry(string key, string null_handle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TjsonbToTgeometry(this.Ptr, key, Meos.NullhandletypeFromString(null_handle)));
        }

        public Temporal? ToTgeompoint(string key, string interp, string null_handle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TjsonbToTgeompoint(this.Ptr, key, Meos.InterptypeFromString(interp), Meos.NullhandletypeFromString(null_handle)));
        }

        public Temporal? ToTint(string key, string null_handle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TjsonbToTint(this.Ptr, key, Meos.NullhandletypeFromString(null_handle)));
        }

        public Temporal? ToTtext()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TjsonbToTtext(this.Ptr));
        }

        public Temporal? ToTtextKey(string key, string null_handle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TjsonbToTtextKey(this.Ptr, key, Meos.NullhandletypeFromString(null_handle)));
        }

        public (SpanSet?[], Jsonb?[]) Unnest()
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.TjsonbUnnest(this.Ptr);

            return (MEOSFactory.WrapSpanSetArray(_answered.Item1), MEOSFactory.WrapJsonbArray(_answered.Item2));
        }

        public Jsonb? Value()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapJsonb(Meos.TjsonbValue(this.Ptr));
        }

        public Jsonb? ValueAtTimestamp(DateTime t, bool strict)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _value = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TjsonbValueAtTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t), strict, _value))
                {
                    return null;
                }

                return MEOSFactory.WrapJsonb(Marshal.ReadIntPtr(_value));
            }
            finally
            {
                Marshal.FreeHGlobal(_value);
            }
        }

        public Jsonb? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TjsonbValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return MEOSFactory.WrapJsonb(Marshal.ReadIntPtr(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public Jsonb?[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapJsonbArray(Meos.TjsonbValues(this.Ptr));
        }

        public static Temporal? AppendInstantAgg(TJsonb[] values, string interp, double maxdist, Interval maxt)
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

        public static Temporal? AppendSequenceAgg(TJsonb[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalAppTseqTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalAppendFinalfn(_state));
        }

        public static Temporal? FromBaseTemp(Jsonb jsonb, Temporal temp)
        {
            using var _held = MEOSHold.Of(jsonb, temp);

            return MEOSFactory.WrapTemporal(Meos.TjsonbFromBaseTemp(jsonb.Ptr, temp.Ptr));
        }

        public static Temporal? FromMFJSON(string str)
            => MEOSFactory.WrapTemporal(Meos.TjsonbFromMfjson(str));

        public static Temporal? FromText(string str)
            => MEOSFactory.WrapTemporal(Meos.TjsonbIn(str));

        public static Temporal? MergeAgg(TJsonb[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalMergeTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? TCount(TJsonb[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalTcountTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static TemporalStats? TemporalStats(TJsonb[] values, int nbins)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalStatsTransfn(_state, _v.Ptr, nbins);
            }

            return MEOSFactory.WrapTemporalStats(Meos.TemporalStatsFinalfn(_state));
        }

        public static Temporal? WCount(TJsonb[] values, Interval interv)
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
