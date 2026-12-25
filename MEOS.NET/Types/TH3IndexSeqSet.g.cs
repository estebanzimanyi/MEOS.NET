#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A TH3Index of subtype TSequenceSet.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TH3IndexSeqSet : TH3Index, ITSequenceSet
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TH3IndexSeqSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public static Temporal? FromBaseTstzspanset(H3Index value, SpanSet ss)
        {
            using var _held = MEOSHold.Of(ss);

            return MEOSFactory.WrapTemporal(Meos.Th3indexseqsetFromBaseTstzspanset(value.value, ss.Ptr));
        }

        public static Temporal? Make(Temporal[] sequences)
        {
            using var _held = MEOSHold.Of([.. sequences]);

            IntPtr[] _sequencesValues = new IntPtr[sequences.Length];
            for (int i = 0; i < sequences.Length; i++)
            {
                _sequencesValues[i] = sequences[i].Ptr;
            }

            GCHandle _sequences = GCHandle.Alloc(_sequencesValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTemporal(Meos.Th3indexseqsetMake(_sequences.AddrOfPinnedObject(), sequences.Length));
            }
            finally
            {
                _sequences.Free();
            }
        }

    }
}
