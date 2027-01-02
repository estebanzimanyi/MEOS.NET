#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A walk over an R-tree's entries in order of distance from a query. MEOS registers it in no enum, so it names no temptype.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class RTreeNNCursor : Value
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>rtree_nn_cursor_close</c> where none is given.</summary>
        internal RTreeNNCursor(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.RtreeNnCursorClose(p))) { }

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
                if (!Meos.RtreeNnCursorNext(this.Ptr, _id_out, _dist_out))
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

        public static RTreeNNCursor? OpenSpan(RTree rtree, Span query)
        {
            using var _held = MEOSHold.Of(rtree, query);

            return MEOSObject.Keeping(MEOSFactory.WrapRTreeNNCursor(Meos.RtreeNnCursorOpenSpan(rtree.Ptr, query.Ptr)), [rtree]);
        }

        public static RTreeNNCursor? OpenStbox(RTree rtree, STBox query)
        {
            using var _held = MEOSHold.Of(rtree, query);

            return MEOSObject.Keeping(MEOSFactory.WrapRTreeNNCursor(Meos.RtreeNnCursorOpenStbox(rtree.Ptr, query.Ptr)), [rtree]);
        }

        public static RTreeNNCursor? OpenTbox(RTree rtree, TBox query)
        {
            using var _held = MEOSHold.Of(rtree, query);

            return MEOSObject.Keeping(MEOSFactory.WrapRTreeNNCursor(Meos.RtreeNnCursorOpenTbox(rtree.Ptr, query.Ptr)), [rtree]);
        }

        public static RTreeNNCursor? OpenTpcbox(RTree rtree, TPCBox query)
        {
            using var _held = MEOSHold.Of(rtree, query);

            return MEOSObject.Keeping(MEOSFactory.WrapRTreeNNCursor(Meos.RtreeNnCursorOpenTpcbox(rtree.Ptr, query.Ptr)), [rtree]);
        }

    }
}
