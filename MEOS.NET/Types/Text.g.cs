#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>PostgreSQL text, the base type of TText and TextSet.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class Text : Value
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal Text(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => Meos.TextOut(this.Ptr);

        public int AEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysEqTextTtext(this.Ptr, temp.Ptr);
        }

        public int AGreaterEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysGeTextTtext(this.Ptr, temp.Ptr);
        }

        public int AGreaterThan(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysGtTextTtext(this.Ptr, temp.Ptr);
        }

        public int ALessEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysLeTextTtext(this.Ptr, temp.Ptr);
        }

        public int ALessThan(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysLtTextTtext(this.Ptr, temp.Ptr);
        }

        public int ANotEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysNeTextTtext(this.Ptr, temp.Ptr);
        }

        public Set? Concat(TextSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.TextcatTextTextset(this.Ptr, s.Ptr));
        }

        public bool Contained(TextSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedTextSet(this.Ptr, s.Ptr);
        }

        public int EEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverEqTextTtext(this.Ptr, temp.Ptr);
        }

        public int EGreaterEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverGeTextTtext(this.Ptr, temp.Ptr);
        }

        public int EGreaterThan(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverGtTextTtext(this.Ptr, temp.Ptr);
        }

        public int ELessEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverLeTextTtext(this.Ptr, temp.Ptr);
        }

        public int ELessThan(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverLtTextTtext(this.Ptr, temp.Ptr);
        }

        public int ENotEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverNeTextTtext(this.Ptr, temp.Ptr);
        }

        public uint Hash(uint collid)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TextHash(this.Ptr, collid);
        }

        public ulong HashExtended(ulong seed, uint collid)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TextHashExtended(this.Ptr, seed, collid);
        }

        public Text? Initcap()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapText(Meos.TextInitcap(this.Ptr));
        }

        public Set? Intersection(TextSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.IntersectionTextSet(this.Ptr, s.Ptr));
        }

        public bool Left(TextSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.LeftTextSet(this.Ptr, s.Ptr);
        }

        public Text? Lower()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapText(Meos.TextLower(this.Ptr));
        }

        public Set? Minus(TextSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.MinusTextSet(this.Ptr, s.Ptr));
        }

        public bool Overleft(TextSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverleftTextSet(this.Ptr, s.Ptr);
        }

        public bool Overright(TextSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverrightTextSet(this.Ptr, s.Ptr);
        }

        public bool Right(TextSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.RightTextSet(this.Ptr, s.Ptr);
        }

        public Temporal? TConcat(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TextcatTextTtext(this.Ptr, temp.Ptr));
        }

        public Temporal? TEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TeqTextTtext(this.Ptr, temp.Ptr));
        }

        public Temporal? TGreaterEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TgeTextTtext(this.Ptr, temp.Ptr));
        }

        public Temporal? TGreaterThan(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TgtTextTtext(this.Ptr, temp.Ptr));
        }

        public Temporal? TLessEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TleTextTtext(this.Ptr, temp.Ptr));
        }

        public Temporal? TLessThan(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TltTextTtext(this.Ptr, temp.Ptr));
        }

        public Temporal? TNotEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TneTextTtext(this.Ptr, temp.Ptr));
        }

        public Text? Textcat(Text txt2)
        {
            using var _held = MEOSHold.Of(this, txt2);

            return MEOSFactory.WrapText(Meos.TextcatTextText(this.Ptr, txt2.Ptr));
        }

        public Set? ToSet()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.TextToSet(this.Ptr));
        }

        public Set? Union(TextSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.UnionTextSet(this.Ptr, s.Ptr));
        }

        public Text? Upper()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapText(Meos.TextUpper(this.Ptr));
        }

        public static Text? FromBool(bool b)
            => MEOSFactory.WrapText(Meos.BoolToText(b));

        public static Text? FromCstring(string str)
            => MEOSFactory.WrapText(Meos.CstringToText(str));

        public static Set? SetUnionAgg(Text[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TextUnionTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapSet(Meos.SetUnionFinalfn(_state));
        }

    }
}
