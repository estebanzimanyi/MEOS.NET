#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The growable array MEOS builds its own results in, the ids an index search or join answers among them: createIndexResult makes the array a search fills and id reads the n-th id. MEOS registers it in no enum, so it names no temptype.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class MeosArray : Value
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by an owner that releases nothing
        /// where none is given: the catalog states no release of it.</summary>
        internal MeosArray(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? MEOSHandle.Unreleased(ptr)) { }

        public int Count()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.MeosArrayCount(this.Ptr);
        }

        public void Destroy()
        {
            using var _held = MEOSHold.Of(this);

            Meos.MeosArrayDestroy(this.Ptr);
            MEOSObject.Relinquish(this);
        }

        public void DestroyFree()
        {
            using var _held = MEOSHold.Of(this);

            Meos.MeosArrayDestroyFree(this.Ptr);
            MEOSObject.Relinquish(this);
        }

        public long? Id(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _id = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.IndexResultId(this.Ptr, n, _id))
                {
                    return null;
                }

                return Marshal.ReadInt64(_id);
            }
            finally
            {
                Marshal.FreeHGlobal(_id);
            }
        }

        public void Reset()
        {
            using var _held = MEOSHold.Of(this);

            Meos.MeosArrayReset(this.Ptr);
        }

        public void ResetFree()
        {
            using var _held = MEOSHold.Of(this);

            Meos.MeosArrayResetFree(this.Ptr);
        }

        public static MeosArray? Create(int elem_size)
            => MEOSFactory.WrapMeosArray(Meos.MeosArrayCreate(elem_size));

        public static MeosArray? CreateIndexResult()
            => MEOSFactory.WrapMeosArray(Meos.IndexResultCreate());

    }
}
