#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The SP-tree's nearest-neighbour walk, the R-tree cursor's sibling. MEOS registers it in no enum, so it names no temptype.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class SPNNCursor : Value
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>sptree_nn_cursor_close</c> where none is given.</summary>
        internal SPNNCursor(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.SptreeNnCursorClose(p))) { }

        public void Close()
        {
            this.Dispose();
        }

        public (long, double)? Next()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _id_out = Marshal.AllocHGlobal(8);
            IntPtr _dist_out = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.SptreeNnCursorNext(this.Ptr, _id_out, _dist_out))
                {
                    return null;
                }

                return (Marshal.ReadInt64(_id_out), Marshal.PtrToStructure<double>(_dist_out));
            }
            finally
            {
                Marshal.FreeHGlobal(_id_out);
                Marshal.FreeHGlobal(_dist_out);
            }
        }

        public static SPNNCursor? OpenSpan(SPTree sptree, Span query)
        {
            using var _held = MEOSHold.Of(sptree, query);

            return MEOSObject.Keeping(MEOSFactory.WrapSPNNCursor(Meos.SptreeNnCursorOpenSpan(sptree.Ptr, query.Ptr)), [sptree]);
        }

        public static SPNNCursor? OpenStbox(SPTree sptree, STBox query)
        {
            using var _held = MEOSHold.Of(sptree, query);

            return MEOSObject.Keeping(MEOSFactory.WrapSPNNCursor(Meos.SptreeNnCursorOpenStbox(sptree.Ptr, query.Ptr)), [sptree]);
        }

        public static SPNNCursor? OpenTbox(SPTree sptree, TBox query)
        {
            using var _held = MEOSHold.Of(sptree, query);

            return MEOSObject.Keeping(MEOSFactory.WrapSPNNCursor(Meos.SptreeNnCursorOpenTbox(sptree.Ptr, query.Ptr)), [sptree]);
        }

        public static SPNNCursor? OpenTpcbox(SPTree sptree, TPCBox query)
        {
            using var _held = MEOSHold.Of(sptree, query);

            return MEOSObject.Keeping(MEOSFactory.WrapSPNNCursor(Meos.SptreeNnCursorOpenTpcbox(sptree.Ptr, query.Ptr)), [sptree]);
        }

    }
}
