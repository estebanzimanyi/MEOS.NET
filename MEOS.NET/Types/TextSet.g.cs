#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The TextSet class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TextSet : Set
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TextSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public Set? Concat(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return MEOSFactory.WrapSet(Meos.TextcatTextsetText(this.Ptr, txt.Ptr));
        }

        public bool Contained(TextSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainedSetSet(this.Ptr, s2.Ptr);
        }

        public bool Contains(Text t)
        {
            using var _held = MEOSHold.Of(this, t);

            return Meos.ContainsSetText(this.Ptr, t.Ptr);
        }

        public bool Contains(TextSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainsSetSet(this.Ptr, s2.Ptr);
        }

        public Text? EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapText(Meos.TextsetEndValue(this.Ptr));
        }

        public Set? Initcap()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.TextsetInitcap(this.Ptr));
        }

        public Set? Intersection(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return MEOSFactory.WrapSet(Meos.IntersectionSetText(this.Ptr, txt.Ptr));
        }

        public Set? Intersection(TextSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.IntersectionSetSet(this.Ptr, s2.Ptr));
        }

        public bool Left(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.LeftSetText(this.Ptr, txt.Ptr);
        }

        public bool Left(TextSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.LeftSetSet(this.Ptr, s2.Ptr);
        }

        public Set? Lower()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.TextsetLower(this.Ptr));
        }

        public Set? Minus(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return MEOSFactory.WrapSet(Meos.MinusSetText(this.Ptr, txt.Ptr));
        }

        public Set? Minus(TextSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.MinusSetSet(this.Ptr, s2.Ptr));
        }

        public bool Overlaps(TextSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverlapsSetSet(this.Ptr, s2.Ptr);
        }

        public bool Overleft(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.OverleftSetText(this.Ptr, txt.Ptr);
        }

        public bool Overleft(TextSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverleftSetSet(this.Ptr, s2.Ptr);
        }

        public bool Overright(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.OverrightSetText(this.Ptr, txt.Ptr);
        }

        public bool Overright(TextSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverrightSetSet(this.Ptr, s2.Ptr);
        }

        public bool Right(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.RightSetText(this.Ptr, txt.Ptr);
        }

        public bool Right(TextSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.RightSetSet(this.Ptr, s2.Ptr);
        }

        public Text? StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapText(Meos.TextsetStartValue(this.Ptr));
        }

        public Set? ToJsonbset()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.TextsetToJsonbset(this.Ptr));
        }

        public Set? Union(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return MEOSFactory.WrapSet(Meos.UnionSetText(this.Ptr, txt.Ptr));
        }

        public Set? Union(TextSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.UnionSetSet(this.Ptr, s2.Ptr));
        }

        public Set? Upper()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.TextsetUpper(this.Ptr));
        }

        public Text? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TextsetValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return MEOSFactory.WrapText(Marshal.ReadIntPtr(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public Text?[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTextArray(Meos.TextsetValues(this.Ptr));
        }

        public static Set? FromText(string str)
            => MEOSFactory.WrapSet(Meos.TextsetIn(str));

        public static Set? Make(Text[] values)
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
                return MEOSFactory.WrapSet(Meos.TextsetMake(_values.AddrOfPinnedObject(), values.Length));
            }
            finally
            {
                _values.Free();
            }
        }

    }
}
