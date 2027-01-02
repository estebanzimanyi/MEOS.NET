#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>PostgreSQL jsonb, the base type of TJsonb and JsonbSet.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class Jsonb : Value
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal Jsonb(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText();

        public int AEqual(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysEqJsonbTjsonb(this.Ptr, temp.Ptr);
        }

        public int ANotEqual(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysNeJsonbTjsonb(this.Ptr, temp.Ptr);
        }

        public Jsonb? ArrayElement(int element)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapJsonb(Meos.JsonbArrayElement(this.Ptr, element));
        }

        public Text? ArrayElementText(int element)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapText(Meos.JsonbArrayElementText(this.Ptr, element));
        }

        public Jsonb?[] ArrayElements()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapJsonbArray(Meos.JsonbArrayElements(this.Ptr));
        }

        public Text?[] ArrayElementsText()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTextArray(Meos.JsonbArrayElementsText(this.Ptr));
        }

        public int ArrayLength()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.JsonbArrayLength(this.Ptr);
        }

        public string AsText()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.JsonbOut(this.Ptr);
        }

        public int Cmp(Jsonb jb2)
        {
            using var _held = MEOSHold.Of(this, jb2);

            return Meos.JsonbCmp(this.Ptr, jb2.Ptr);
        }

        public Jsonb? Concat(Jsonb jb2)
        {
            using var _held = MEOSHold.Of(this, jb2);

            return MEOSFactory.WrapJsonb(Meos.JsonbConcat(this.Ptr, jb2.Ptr));
        }

        public bool Contained(Jsonb jb2)
        {
            using var _held = MEOSHold.Of(this, jb2);

            return Meos.ContainedJsonbJsonb(this.Ptr, jb2.Ptr);
        }

        public bool Contained(JsonbSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedJsonbSet(this.Ptr, s.Ptr);
        }

        public bool Contains(Jsonb jb2)
        {
            using var _held = MEOSHold.Of(this, jb2);

            return Meos.ContainsJsonbJsonb(this.Ptr, jb2.Ptr);
        }

        public Jsonb? Copy()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapJsonb(Meos.JsonbCopy(this.Ptr));
        }

        public Jsonb? Delete(Text key)
        {
            using var _held = MEOSHold.Of(this, key);

            return MEOSFactory.WrapJsonb(Meos.JsonbDelete(this.Ptr, key.Ptr));
        }

        public Jsonb? DeleteArray(Text[] keys_elems)
        {
            using var _held = MEOSHold.Of([this, .. keys_elems]);

            IntPtr[] _keys_elemsValues = new IntPtr[keys_elems.Length];
            for (int i = 0; i < keys_elems.Length; i++)
            {
                _keys_elemsValues[i] = keys_elems[i].Ptr;
            }

            GCHandle _keys_elems = GCHandle.Alloc(_keys_elemsValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapJsonb(Meos.JsonbDeleteArray(this.Ptr, _keys_elems.AddrOfPinnedObject(), keys_elems.Length));
            }
            finally
            {
                _keys_elems.Free();
            }
        }

        public Jsonb? DeleteIndex(int idx)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapJsonb(Meos.JsonbDeleteIndex(this.Ptr, idx));
        }

        public Jsonb? DeletePath(Text[] path_elems)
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
                return MEOSFactory.WrapJsonb(Meos.JsonbDeletePath(this.Ptr, _path_elems.AddrOfPinnedObject(), path_elems.Length));
            }
            finally
            {
                _path_elems.Free();
            }
        }

        public int EEqual(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverEqJsonbTjsonb(this.Ptr, temp.Ptr);
        }

        public int ENotEqual(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverNeJsonbTjsonb(this.Ptr, temp.Ptr);
        }

        public (Text?[], Jsonb?[]) Each()
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.JsonbEach(this.Ptr);

            return (MEOSFactory.WrapTextArray(_answered.Item1), MEOSFactory.WrapJsonbArray(_answered.Item2));
        }

        public (Text?[], Text?[]) EachText()
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.JsonbEachText(this.Ptr);

            return (MEOSFactory.WrapTextArray(_answered.Item1), MEOSFactory.WrapTextArray(_answered.Item2));
        }

        public bool Eq(Jsonb jb2)
        {
            using var _held = MEOSHold.Of(this, jb2);

            return Meos.JsonbEq(this.Ptr, jb2.Ptr);
        }

        public bool Exists(Text key)
        {
            using var _held = MEOSHold.Of(this, key);

            return Meos.JsonbExists(this.Ptr, key.Ptr);
        }

        public bool ExistsArray(Text[] keys_elems, bool any)
        {
            using var _held = MEOSHold.Of([this, .. keys_elems]);

            IntPtr[] _keys_elemsValues = new IntPtr[keys_elems.Length];
            for (int i = 0; i < keys_elems.Length; i++)
            {
                _keys_elemsValues[i] = keys_elems[i].Ptr;
            }

            GCHandle _keys_elems = GCHandle.Alloc(_keys_elemsValues, GCHandleType.Pinned);
            try
            {
                return Meos.JsonbExistsArray(this.Ptr, _keys_elems.AddrOfPinnedObject(), keys_elems.Length, any);
            }
            finally
            {
                _keys_elems.Free();
            }
        }

        public Jsonb? ExtractPath(Text[] path_elems)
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
                return MEOSFactory.WrapJsonb(Meos.JsonbExtractPath(this.Ptr, _path_elems.AddrOfPinnedObject(), path_elems.Length));
            }
            finally
            {
                _path_elems.Free();
            }
        }

        public Text? ExtractPathText(Text[] path_elems)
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
                return MEOSFactory.WrapText(Meos.JsonbExtractPathText(this.Ptr, _path_elems.AddrOfPinnedObject(), path_elems.Length));
            }
            finally
            {
                _path_elems.Free();
            }
        }

        public bool Ge(Jsonb jb2)
        {
            using var _held = MEOSHold.Of(this, jb2);

            return Meos.JsonbGe(this.Ptr, jb2.Ptr);
        }

        public bool Gt(Jsonb jb2)
        {
            using var _held = MEOSHold.Of(this, jb2);

            return Meos.JsonbGt(this.Ptr, jb2.Ptr);
        }

        public uint Hash()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.JsonbHash(this.Ptr);
        }

        public ulong HashExtended(ulong seed)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.JsonbHashExtended(this.Ptr, seed);
        }

        public Jsonb? Insert(Text[] path_elems, Jsonb newjb, bool after)
        {
            using var _held = MEOSHold.Of([this, .. path_elems, newjb]);

            IntPtr[] _path_elemsValues = new IntPtr[path_elems.Length];
            for (int i = 0; i < path_elems.Length; i++)
            {
                _path_elemsValues[i] = path_elems[i].Ptr;
            }

            GCHandle _path_elems = GCHandle.Alloc(_path_elemsValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapJsonb(Meos.JsonbInsert(this.Ptr, _path_elems.AddrOfPinnedObject(), path_elems.Length, newjb.Ptr, after));
            }
            finally
            {
                _path_elems.Free();
            }
        }

        public Set? Intersection(JsonbSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.IntersectionJsonbSet(this.Ptr, s.Ptr));
        }

        public bool Le(Jsonb jb2)
        {
            using var _held = MEOSHold.Of(this, jb2);

            return Meos.JsonbLe(this.Ptr, jb2.Ptr);
        }

        public bool Lt(Jsonb jb2)
        {
            using var _held = MEOSHold.Of(this, jb2);

            return Meos.JsonbLt(this.Ptr, jb2.Ptr);
        }

        public int MemSize()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.JsonbMemSize(this.Ptr);
        }

        public Set? Minus(JsonbSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.MinusJsonbSet(this.Ptr, s.Ptr));
        }

        public bool Ne(Jsonb jb2)
        {
            using var _held = MEOSHold.Of(this, jb2);

            return Meos.JsonbNe(this.Ptr, jb2.Ptr);
        }

        public Jsonb? ObjectField(Text key)
        {
            using var _held = MEOSHold.Of(this, key);

            return MEOSFactory.WrapJsonb(Meos.JsonbObjectField(this.Ptr, key.Ptr));
        }

        public Text? ObjectFieldText(Text key)
        {
            using var _held = MEOSHold.Of(this, key);

            return MEOSFactory.WrapText(Meos.JsonbObjectFieldText(this.Ptr, key.Ptr));
        }

        public Text?[] ObjectKeys()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTextArray(Meos.JsonbObjectKeys(this.Ptr));
        }

        public int PathExists(JsonPath jp, Jsonb vars, bool silent, bool tz)
        {
            using var _held = MEOSHold.Of(this, jp, vars);

            return Meos.JsonbPathExists(this.Ptr, jp.Ptr, vars.Ptr, silent, tz);
        }

        public int PathMatch(JsonPath jp, Jsonb vars, bool silent, bool tz)
        {
            using var _held = MEOSHold.Of(this, jp, vars);

            return Meos.JsonbPathMatch(this.Ptr, jp.Ptr, vars.Ptr, silent, tz);
        }

        public Jsonb?[] PathQueryAll(JsonPath jp, Jsonb vars, bool silent, bool tz)
        {
            using var _held = MEOSHold.Of(this, jp, vars);

            return MEOSFactory.WrapJsonbArray(Meos.JsonbPathQueryAll(this.Ptr, jp.Ptr, vars.Ptr, silent, tz));
        }

        public Jsonb? PathQueryArray(JsonPath jp, Jsonb vars, bool silent, bool tz)
        {
            using var _held = MEOSHold.Of(this, jp, vars);

            return MEOSFactory.WrapJsonb(Meos.JsonbPathQueryArray(this.Ptr, jp.Ptr, vars.Ptr, silent, tz));
        }

        public Jsonb? PathQueryFirst(JsonPath jp, Jsonb vars, bool silent, bool tz)
        {
            using var _held = MEOSHold.Of(this, jp, vars);

            return MEOSFactory.WrapJsonb(Meos.JsonbPathQueryFirst(this.Ptr, jp.Ptr, vars.Ptr, silent, tz));
        }

        public Text? Pretty()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapText(Meos.JsonbPretty(this.Ptr));
        }

        public Jsonb? Set(Text[] path_elems, Jsonb newjb, bool create)
        {
            using var _held = MEOSHold.Of([this, .. path_elems, newjb]);

            IntPtr[] _path_elemsValues = new IntPtr[path_elems.Length];
            for (int i = 0; i < path_elems.Length; i++)
            {
                _path_elemsValues[i] = path_elems[i].Ptr;
            }

            GCHandle _path_elems = GCHandle.Alloc(_path_elemsValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapJsonb(Meos.JsonbSet(this.Ptr, _path_elems.AddrOfPinnedObject(), path_elems.Length, newjb.Ptr, create));
            }
            finally
            {
                _path_elems.Free();
            }
        }

        public Set? SetConcat(JsonbSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.ConcatJsonbJsonbset(this.Ptr, s.Ptr));
        }

        public Jsonb? SetLax(Text[] path_elems, Jsonb? newjb, bool create, Text handle_null)
        {
            using var _held = MEOSHold.Of([this, .. path_elems, newjb, handle_null]);

            IntPtr[] _path_elemsValues = new IntPtr[path_elems.Length];
            for (int i = 0; i < path_elems.Length; i++)
            {
                _path_elemsValues[i] = path_elems[i].Ptr;
            }

            GCHandle _path_elems = GCHandle.Alloc(_path_elemsValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapJsonb(Meos.JsonbSetLax(this.Ptr, _path_elems.AddrOfPinnedObject(), path_elems.Length, newjb?.Ptr ?? IntPtr.Zero, create, handle_null.Ptr));
            }
            finally
            {
                _path_elems.Free();
            }
        }

        public Jsonb? StripNulls(bool strip_in_arrays)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapJsonb(Meos.JsonbStripNulls(this.Ptr, strip_in_arrays));
        }

        public Temporal? TConcat(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.ConcatJsonbTjsonb(this.Ptr, temp.Ptr));
        }

        public Temporal? TEqual(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TeqJsonbTjsonb(this.Ptr, temp.Ptr));
        }

        public Temporal? TNotEqual(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TneJsonbTjsonb(this.Ptr, temp.Ptr));
        }

        public Temporal? TjsonbContained(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.ContainedJsonbTjsonb(this.Ptr, temp.Ptr));
        }

        public Temporal? TjsonbContains(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.ContainsJsonbTjsonb(this.Ptr, temp.Ptr));
        }

        public bool ToBool()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.JsonbToBool(this.Ptr);
        }

        public string ToCstring()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.JsonbToCstring(this.Ptr);
        }

        public float ToFloat4()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.JsonbToFloat4(this.Ptr);
        }

        public double ToFloat8()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.JsonbToFloat8(this.Ptr);
        }

        public short ToInt16()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.JsonbToInt16(this.Ptr);
        }

        public int ToInt32()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.JsonbToInt32(this.Ptr);
        }

        public long ToInt64()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.JsonbToInt64(this.Ptr);
        }

        public Set? ToSet()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.JsonbToSet(this.Ptr));
        }

        public Text? ToText()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapText(Meos.JsonbToText(this.Ptr));
        }

        public Set? Union(JsonbSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.UnionJsonbSet(this.Ptr, s.Ptr));
        }

        public static Jsonb? FromText(Text txt, bool unique_keys)
        {
            using var _held = MEOSHold.Of(txt);

            return MEOSFactory.WrapJsonb(Meos.JsonbFromText(txt.Ptr, unique_keys));
        }

        public static Jsonb? FromText(string str)
            => MEOSFactory.WrapJsonb(Meos.JsonbIn(str));

        public static Jsonb? Make(Text[] keys_vals)
        {
            using var _held = MEOSHold.Of([.. keys_vals]);

            IntPtr[] _keys_valsValues = new IntPtr[keys_vals.Length];
            for (int i = 0; i < keys_vals.Length; i++)
            {
                _keys_valsValues[i] = keys_vals[i].Ptr;
            }

            GCHandle _keys_vals = GCHandle.Alloc(_keys_valsValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapJsonb(Meos.JsonbMake(_keys_vals.AddrOfPinnedObject(), keys_vals.Length));
            }
            finally
            {
                _keys_vals.Free();
            }
        }

        public static Jsonb? MakeTwoArg(Text[] keys, Text[] values)
        {
            using var _held = MEOSHold.Of([.. keys, .. values]);

            if (keys.Length != values.Length)
            {
                throw new ArgumentException(
                    "keys and values are read in step, so they hold the same number of elements.");
            }

            IntPtr[] _keysValues = new IntPtr[keys.Length];
            for (int i = 0; i < keys.Length; i++)
            {
                _keysValues[i] = keys[i].Ptr;
            }

            GCHandle _keys = GCHandle.Alloc(_keysValues, GCHandleType.Pinned);
            IntPtr[] _valuesValues = new IntPtr[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                _valuesValues[i] = values[i].Ptr;
            }

            GCHandle _values = GCHandle.Alloc(_valuesValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapJsonb(Meos.JsonbMakeTwoArg(_keys.AddrOfPinnedObject(), _values.AddrOfPinnedObject(), keys.Length));
            }
            finally
            {
                _keys.Free();
                _values.Free();
            }
        }

        public static Set? SetUnionAgg(Jsonb[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.JsonbUnionTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapSet(Meos.SetUnionFinalfn(_state));
        }

    }
}
