#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The JsonbSet class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class JsonbSet : Set
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal JsonbSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public Set? ArrayElement(int idx, string null_handle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.JsonbsetArrayElement(this.Ptr, idx, Meos.NullhandletypeFromString(null_handle)));
        }

        public Set? ArrayElementText(int idx, string null_handle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.JsonbsetArrayElementText(this.Ptr, idx, Meos.NullhandletypeFromString(null_handle)));
        }

        public Set? ArrayLength()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.JsonbsetArrayLength(this.Ptr));
        }

        public Set? Concat(Jsonb jb)
        {
            using var _held = MEOSHold.Of(this, jb);

            return MEOSFactory.WrapSet(Meos.ConcatJsonbsetJsonb(this.Ptr, jb.Ptr));
        }

        public bool Contained(JsonbSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainedSetSet(this.Ptr, s2.Ptr);
        }

        public bool Contains(Jsonb jb)
        {
            using var _held = MEOSHold.Of(this, jb);

            return Meos.ContainsSetJsonb(this.Ptr, jb.Ptr);
        }

        public bool Contains(JsonbSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainsSetSet(this.Ptr, s2.Ptr);
        }

        public Set? Delete(Text key)
        {
            using var _held = MEOSHold.Of(this, key);

            return MEOSFactory.WrapSet(Meos.JsonbsetDelete(this.Ptr, key.Ptr));
        }

        public Set? DeleteArray(Text[] keys)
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
                return MEOSFactory.WrapSet(Meos.JsonbsetDeleteArray(this.Ptr, _keys.AddrOfPinnedObject(), keys.Length));
            }
            finally
            {
                _keys.Free();
            }
        }

        public Set? DeleteIndex(int idx)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.JsonbsetDeleteIndex(this.Ptr, idx));
        }

        public Set? DeletePath(Text[] path_elems)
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
                return MEOSFactory.WrapSet(Meos.JsonbsetDeletePath(this.Ptr, _path_elems.AddrOfPinnedObject(), path_elems.Length));
            }
            finally
            {
                _path_elems.Free();
            }
        }

        public Jsonb? EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapJsonb(Meos.JsonbsetEndValue(this.Ptr));
        }

        public bool[] Exists(Text key)
        {
            using var _held = MEOSHold.Of(this, key);

            return Meos.JsonbsetExists(this.Ptr, key.Ptr);
        }

        public bool[] ExistsArray(Text[] keys, bool any)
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
                return Meos.JsonbsetExistsArray(this.Ptr, _keys.AddrOfPinnedObject(), keys.Length, any);
            }
            finally
            {
                _keys.Free();
            }
        }

        public Set? ExtractPath(Text[] path_elems, string null_handle)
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
                return MEOSFactory.WrapSet(Meos.JsonbsetExtractPath(this.Ptr, _path_elems.AddrOfPinnedObject(), path_elems.Length, Meos.NullhandletypeFromString(null_handle)));
            }
            finally
            {
                _path_elems.Free();
            }
        }

        public Set? ExtractPathText(Text[] path_elems, string null_handle)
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
                return MEOSFactory.WrapSet(Meos.JsonbsetExtractPathText(this.Ptr, _path_elems.AddrOfPinnedObject(), path_elems.Length, Meos.NullhandletypeFromString(null_handle)));
            }
            finally
            {
                _path_elems.Free();
            }
        }

        public Set? Insert(Text[] path_elems, Jsonb newjb, bool after)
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
                return MEOSFactory.WrapSet(Meos.JsonbsetInsert(this.Ptr, _path_elems.AddrOfPinnedObject(), path_elems.Length, newjb.Ptr, after));
            }
            finally
            {
                _path_elems.Free();
            }
        }

        public Set? Intersection(Jsonb jb)
        {
            using var _held = MEOSHold.Of(this, jb);

            return MEOSFactory.WrapSet(Meos.IntersectionSetJsonb(this.Ptr, jb.Ptr));
        }

        public Set? Intersection(JsonbSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.IntersectionSetSet(this.Ptr, s2.Ptr));
        }

        public Set? Minus(Jsonb jb)
        {
            using var _held = MEOSHold.Of(this, jb);

            return MEOSFactory.WrapSet(Meos.MinusSetJsonb(this.Ptr, jb.Ptr));
        }

        public Set? Minus(JsonbSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.MinusSetSet(this.Ptr, s2.Ptr));
        }

        public Set? ObjectField(Text key, string null_handle)
        {
            using var _held = MEOSHold.Of(this, key);

            return MEOSFactory.WrapSet(Meos.JsonbsetObjectField(this.Ptr, key.Ptr, Meos.NullhandletypeFromString(null_handle)));
        }

        public Set? ObjectFieldText(Text key, string null_handle)
        {
            using var _held = MEOSHold.Of(this, key);

            return MEOSFactory.WrapSet(Meos.JsonbsetObjectFieldText(this.Ptr, key.Ptr, Meos.NullhandletypeFromString(null_handle)));
        }

        public bool Overlaps(JsonbSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverlapsSetSet(this.Ptr, s2.Ptr);
        }

        public bool[] PathExists(JsonPath jp, Jsonb vars, bool silent, bool tz)
        {
            using var _held = MEOSHold.Of(this, jp, vars);

            return Meos.JsonbsetPathExists(this.Ptr, jp.Ptr, vars.Ptr, silent, tz);
        }

        public bool[] PathMatch(JsonPath jp, Jsonb vars, bool silent, bool tz)
        {
            using var _held = MEOSHold.Of(this, jp, vars);

            return Meos.JsonbsetPathMatch(this.Ptr, jp.Ptr, vars.Ptr, silent, tz);
        }

        public Set? PathQueryArray(JsonPath jp, Jsonb vars, bool silent, bool tz)
        {
            using var _held = MEOSHold.Of(this, jp, vars);

            return MEOSFactory.WrapSet(Meos.JsonbsetPathQueryArray(this.Ptr, jp.Ptr, vars.Ptr, silent, tz));
        }

        public Set? PathQueryFirst(JsonPath jp, Jsonb vars, bool silent, bool tz)
        {
            using var _held = MEOSHold.Of(this, jp, vars);

            return MEOSFactory.WrapSet(Meos.JsonbsetPathQueryFirst(this.Ptr, jp.Ptr, vars.Ptr, silent, tz));
        }

        public Set? Pretty()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.JsonbsetPretty(this.Ptr));
        }

        public Set? Set(Text[] keys, Jsonb newjb, bool create)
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
                return MEOSFactory.WrapSet(Meos.JsonbsetSet(this.Ptr, _keys.AddrOfPinnedObject(), keys.Length, newjb.Ptr, create));
            }
            finally
            {
                _keys.Free();
            }
        }

        public Set? SetLax(Text[] keys, Jsonb? newjb, bool create, Text null_handle)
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
                return MEOSFactory.WrapSet(Meos.JsonbsetSetLax(this.Ptr, _keys.AddrOfPinnedObject(), keys.Length, newjb?.Ptr ?? IntPtr.Zero, create, null_handle.Ptr));
            }
            finally
            {
                _keys.Free();
            }
        }

        public Jsonb? StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapJsonb(Meos.JsonbsetStartValue(this.Ptr));
        }

        public Set? StripNulls(bool strip_in_arrays)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.JsonbsetStripNulls(this.Ptr, strip_in_arrays));
        }

        public Set? ToAlphanumset(string key, string settype, string null_handle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.JsonbsetToAlphanumset(this.Ptr, key, Meos.MeostypeFromString(settype), Meos.NullhandletypeFromString(null_handle)));
        }

        public Set? ToBigintset(string key, string null_handle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.JsonbsetToBigintset(this.Ptr, key, Meos.NullhandletypeFromString(null_handle)));
        }

        public Set? ToFloatset(string key, string null_handle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.JsonbsetToFloatset(this.Ptr, key, Meos.NullhandletypeFromString(null_handle)));
        }

        public Set? ToIntset(string key, string null_handle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.JsonbsetToIntset(this.Ptr, key, Meos.NullhandletypeFromString(null_handle)));
        }

        public Set? ToTextset()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.JsonbsetToTextset(this.Ptr));
        }

        public Set? ToTextsetKey(string key, string null_handle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.JsonbsetToTextsetKey(this.Ptr, key, Meos.NullhandletypeFromString(null_handle)));
        }

        public Set? Union(Jsonb jb)
        {
            using var _held = MEOSHold.Of(this, jb);

            return MEOSFactory.WrapSet(Meos.UnionSetJsonb(this.Ptr, jb.Ptr));
        }

        public Set? Union(JsonbSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.UnionSetSet(this.Ptr, s2.Ptr));
        }

        public Jsonb? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.JsonbsetValueN(this.Ptr, n, _result))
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

            return MEOSFactory.WrapJsonbArray(Meos.JsonbsetValues(this.Ptr));
        }

        public static Set? FromText(string str)
            => MEOSFactory.WrapSet(Meos.JsonbsetIn(str));

        public static Set? Make(Jsonb[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr[] _valuesValues = new IntPtr[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                _valuesValues[i] = values[i].Ptr;
            }

            GCHandle _values = GCHandle.Alloc(_valuesValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapSet(Meos.JsonbsetMake(_values.AddrOfPinnedObject(), values.Length));
            }
            finally
            {
                _values.Free();
            }
        }

    }
}
