#nullable enable

using System.Runtime.InteropServices;

namespace MEOS.NET.Types
{
    /// <summary>
    /// Wraps a MEOS pointer in the class the model gives its runtime type.
    /// The discriminator is the struct field the catalog records, read at the
    /// offset the catalog's own field layout puts it at.
    /// </summary>
    /// <remarks>
    /// This is the way back from a function on
    /// <see cref="MEOS.NET.Functions.Meos"/>, which answers the MEOS pointer,
    /// into the object layer.
    /// </remarks>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public static class MEOSFactory
    {
        /// <summary>The value at <paramref name="ptr"/> as the BandStats
        /// class the model gives its runtime type, owning it: the pointer is
        /// a value a MEOS function answered and nothing else releases. A value
        /// this layer already holds is read as another class by a C# cast,
        /// never wrapped again: two owners of one value release it twice.</summary>
        public static BandStats? WrapBandStats(IntPtr ptr)
            => WrapBandStats(ptr, null);

        /// <summary>The value at <paramref name="ptr"/> as the BandStats
        /// class the model gives its runtime type, owned by
        /// <paramref name="owner"/>, or by a new owner where none is
        /// given.</summary>
        internal static BandStats? WrapBandStats(IntPtr ptr, MEOSHandle? owner)
        {
            if (ptr == IntPtr.Zero)
            {
                return null;
            }

            return new BandStats(ptr, owner);
        }

        /// <summary>Every element of a C array of BandStats pointers, wrapped.</summary>
        public static BandStats?[] WrapBandStatsArray(IntPtr[] ptrs)
        {
            BandStats?[] wrapped = new BandStats?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapBandStats(ptrs[i]);
            }

            return wrapped;
        }

        /// <summary>Every element of a C array of BandStats values MEOS answers
        /// one after another in one block, wrapped: each element is an address
        /// inside the block, which is released once, with the C allocator's
        /// free, when no element holds it any more, so the elements share
        /// one owner of it.</summary>
        internal static BandStats?[] WrapBandStatsBlock(IntPtr[] ptrs)
        {
            MEOSHandle? owner = ptrs.Length > 0 && ptrs[0] != IntPtr.Zero
                ? new MEOSHandle(ptrs[0], MEOSHandle.FreeWithC) : null;
            BandStats?[] wrapped = new BandStats?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapBandStats(ptrs[i], owner);
            }

            return wrapped;
        }

        /// <summary>The value at <paramref name="ptr"/> as the CBuffer
        /// class the model gives its runtime type, owning it: the pointer is
        /// a value a MEOS function answered and nothing else releases. A value
        /// this layer already holds is read as another class by a C# cast,
        /// never wrapped again: two owners of one value release it twice.</summary>
        public static CBuffer? WrapCBuffer(IntPtr ptr)
            => WrapCBuffer(ptr, null);

        /// <summary>The value at <paramref name="ptr"/> as the CBuffer
        /// class the model gives its runtime type, owned by
        /// <paramref name="owner"/>, or by a new owner where none is
        /// given.</summary>
        internal static CBuffer? WrapCBuffer(IntPtr ptr, MEOSHandle? owner)
        {
            if (ptr == IntPtr.Zero)
            {
                return null;
            }

            return new CBuffer(ptr, owner);
        }

        /// <summary>Every element of a C array of CBuffer pointers, wrapped.</summary>
        public static CBuffer?[] WrapCBufferArray(IntPtr[] ptrs)
        {
            CBuffer?[] wrapped = new CBuffer?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapCBuffer(ptrs[i]);
            }

            return wrapped;
        }

        /// <summary>Every element of a C array of CBuffer values MEOS answers
        /// one after another in one block, wrapped: each element is an address
        /// inside the block, which is released once, with the C allocator's
        /// free, when no element holds it any more, so the elements share
        /// one owner of it.</summary>
        internal static CBuffer?[] WrapCBufferBlock(IntPtr[] ptrs)
        {
            MEOSHandle? owner = ptrs.Length > 0 && ptrs[0] != IntPtr.Zero
                ? new MEOSHandle(ptrs[0], MEOSHandle.FreeWithC) : null;
            CBuffer?[] wrapped = new CBuffer?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapCBuffer(ptrs[i], owner);
            }

            return wrapped;
        }

        /// <summary>The value at <paramref name="ptr"/> as the Geo
        /// class the model gives its runtime type, owning it: the pointer is
        /// a value a MEOS function answered and nothing else releases. A value
        /// this layer already holds is read as another class by a C# cast,
        /// never wrapped again: two owners of one value release it twice.</summary>
        public static Geo? WrapGeo(IntPtr ptr)
            => WrapGeo(ptr, null);

        /// <summary>The value at <paramref name="ptr"/> as the Geo
        /// class the model gives its runtime type, owned by
        /// <paramref name="owner"/>, or by a new owner where none is
        /// given.</summary>
        internal static Geo? WrapGeo(IntPtr ptr, MEOSHandle? owner)
        {
            if (ptr == IntPtr.Zero)
            {
                return null;
            }

            return new Geo(ptr, owner);
        }

        /// <summary>Every element of a C array of Geo pointers, wrapped.</summary>
        public static Geo?[] WrapGeoArray(IntPtr[] ptrs)
        {
            Geo?[] wrapped = new Geo?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapGeo(ptrs[i]);
            }

            return wrapped;
        }

        /// <summary>Every element of a C array of Geo values MEOS answers
        /// one after another in one block, wrapped: each element is an address
        /// inside the block, which is released once, with the C allocator's
        /// free, when no element holds it any more, so the elements share
        /// one owner of it.</summary>
        internal static Geo?[] WrapGeoBlock(IntPtr[] ptrs)
        {
            MEOSHandle? owner = ptrs.Length > 0 && ptrs[0] != IntPtr.Zero
                ? new MEOSHandle(ptrs[0], MEOSHandle.FreeWithC) : null;
            Geo?[] wrapped = new Geo?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapGeo(ptrs[i], owner);
            }

            return wrapped;
        }

        /// <summary>The value at <paramref name="ptr"/> as the JsonPath
        /// class the model gives its runtime type, owning it: the pointer is
        /// a value a MEOS function answered and nothing else releases. A value
        /// this layer already holds is read as another class by a C# cast,
        /// never wrapped again: two owners of one value release it twice.</summary>
        public static JsonPath? WrapJsonPath(IntPtr ptr)
            => WrapJsonPath(ptr, null);

        /// <summary>The value at <paramref name="ptr"/> as the JsonPath
        /// class the model gives its runtime type, owned by
        /// <paramref name="owner"/>, or by a new owner where none is
        /// given.</summary>
        internal static JsonPath? WrapJsonPath(IntPtr ptr, MEOSHandle? owner)
        {
            if (ptr == IntPtr.Zero)
            {
                return null;
            }

            return new JsonPath(ptr, owner);
        }

        /// <summary>Every element of a C array of JsonPath pointers, wrapped.</summary>
        public static JsonPath?[] WrapJsonPathArray(IntPtr[] ptrs)
        {
            JsonPath?[] wrapped = new JsonPath?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapJsonPath(ptrs[i]);
            }

            return wrapped;
        }

        /// <summary>Every element of a C array of JsonPath values MEOS answers
        /// one after another in one block, wrapped: each element is an address
        /// inside the block, which is released once, with the C allocator's
        /// free, when no element holds it any more, so the elements share
        /// one owner of it.</summary>
        internal static JsonPath?[] WrapJsonPathBlock(IntPtr[] ptrs)
        {
            MEOSHandle? owner = ptrs.Length > 0 && ptrs[0] != IntPtr.Zero
                ? new MEOSHandle(ptrs[0], MEOSHandle.FreeWithC) : null;
            JsonPath?[] wrapped = new JsonPath?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapJsonPath(ptrs[i], owner);
            }

            return wrapped;
        }

        /// <summary>The value at <paramref name="ptr"/> as the Jsonb
        /// class the model gives its runtime type, owning it: the pointer is
        /// a value a MEOS function answered and nothing else releases. A value
        /// this layer already holds is read as another class by a C# cast,
        /// never wrapped again: two owners of one value release it twice.</summary>
        public static Jsonb? WrapJsonb(IntPtr ptr)
            => WrapJsonb(ptr, null);

        /// <summary>The value at <paramref name="ptr"/> as the Jsonb
        /// class the model gives its runtime type, owned by
        /// <paramref name="owner"/>, or by a new owner where none is
        /// given.</summary>
        internal static Jsonb? WrapJsonb(IntPtr ptr, MEOSHandle? owner)
        {
            if (ptr == IntPtr.Zero)
            {
                return null;
            }

            return new Jsonb(ptr, owner);
        }

        /// <summary>Every element of a C array of Jsonb pointers, wrapped.</summary>
        public static Jsonb?[] WrapJsonbArray(IntPtr[] ptrs)
        {
            Jsonb?[] wrapped = new Jsonb?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapJsonb(ptrs[i]);
            }

            return wrapped;
        }

        /// <summary>Every element of a C array of Jsonb values MEOS answers
        /// one after another in one block, wrapped: each element is an address
        /// inside the block, which is released once, with the C allocator's
        /// free, when no element holds it any more, so the elements share
        /// one owner of it.</summary>
        internal static Jsonb?[] WrapJsonbBlock(IntPtr[] ptrs)
        {
            MEOSHandle? owner = ptrs.Length > 0 && ptrs[0] != IntPtr.Zero
                ? new MEOSHandle(ptrs[0], MEOSHandle.FreeWithC) : null;
            Jsonb?[] wrapped = new Jsonb?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapJsonb(ptrs[i], owner);
            }

            return wrapped;
        }

        /// <summary>The value at <paramref name="ptr"/> as the MeosArray
        /// class the model gives its runtime type, owning it: the pointer is
        /// a value a MEOS function answered and nothing else releases. A value
        /// this layer already holds is read as another class by a C# cast,
        /// never wrapped again: two owners of one value release it twice.</summary>
        public static MeosArray? WrapMeosArray(IntPtr ptr)
            => WrapMeosArray(ptr, null);

        /// <summary>The value at <paramref name="ptr"/> as the MeosArray
        /// class the model gives its runtime type, owned by
        /// <paramref name="owner"/>, or by a new owner where none is
        /// given.</summary>
        internal static MeosArray? WrapMeosArray(IntPtr ptr, MEOSHandle? owner)
        {
            if (ptr == IntPtr.Zero)
            {
                return null;
            }

            return new MeosArray(ptr, owner);
        }

        /// <summary>Every element of a C array of MeosArray pointers, wrapped.</summary>
        public static MeosArray?[] WrapMeosArrayArray(IntPtr[] ptrs)
        {
            MeosArray?[] wrapped = new MeosArray?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapMeosArray(ptrs[i]);
            }

            return wrapped;
        }

        /// <summary>Every element of a C array of MeosArray values MEOS answers
        /// one after another in one block, wrapped: each element is an address
        /// inside the block, which is released once, with the C allocator's
        /// free, when no element holds it any more, so the elements share
        /// one owner of it.</summary>
        internal static MeosArray?[] WrapMeosArrayBlock(IntPtr[] ptrs)
        {
            MEOSHandle? owner = ptrs.Length > 0 && ptrs[0] != IntPtr.Zero
                ? new MEOSHandle(ptrs[0], MEOSHandle.FreeWithC) : null;
            MeosArray?[] wrapped = new MeosArray?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapMeosArray(ptrs[i], owner);
            }

            return wrapped;
        }

        /// <summary>The value at <paramref name="ptr"/> as the NDStats
        /// class the model gives its runtime type, owning it: the pointer is
        /// a value a MEOS function answered and nothing else releases. A value
        /// this layer already holds is read as another class by a C# cast,
        /// never wrapped again: two owners of one value release it twice.</summary>
        public static NDStats? WrapNDStats(IntPtr ptr)
            => WrapNDStats(ptr, null);

        /// <summary>The value at <paramref name="ptr"/> as the NDStats
        /// class the model gives its runtime type, owned by
        /// <paramref name="owner"/>, or by a new owner where none is
        /// given.</summary>
        internal static NDStats? WrapNDStats(IntPtr ptr, MEOSHandle? owner)
        {
            if (ptr == IntPtr.Zero)
            {
                return null;
            }

            return new NDStats(ptr, owner);
        }

        /// <summary>Every element of a C array of NDStats pointers, wrapped.</summary>
        public static NDStats?[] WrapNDStatsArray(IntPtr[] ptrs)
        {
            NDStats?[] wrapped = new NDStats?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapNDStats(ptrs[i]);
            }

            return wrapped;
        }

        /// <summary>Every element of a C array of NDStats values MEOS answers
        /// one after another in one block, wrapped: each element is an address
        /// inside the block, which is released once, with the C allocator's
        /// free, when no element holds it any more, so the elements share
        /// one owner of it.</summary>
        internal static NDStats?[] WrapNDStatsBlock(IntPtr[] ptrs)
        {
            MEOSHandle? owner = ptrs.Length > 0 && ptrs[0] != IntPtr.Zero
                ? new MEOSHandle(ptrs[0], MEOSHandle.FreeWithC) : null;
            NDStats?[] wrapped = new NDStats?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapNDStats(ptrs[i], owner);
            }

            return wrapped;
        }

        /// <summary>The value at <paramref name="ptr"/> as the NPoint
        /// class the model gives its runtime type, owning it: the pointer is
        /// a value a MEOS function answered and nothing else releases. A value
        /// this layer already holds is read as another class by a C# cast,
        /// never wrapped again: two owners of one value release it twice.</summary>
        public static NPoint? WrapNPoint(IntPtr ptr)
            => WrapNPoint(ptr, null);

        /// <summary>The value at <paramref name="ptr"/> as the NPoint
        /// class the model gives its runtime type, owned by
        /// <paramref name="owner"/>, or by a new owner where none is
        /// given.</summary>
        internal static NPoint? WrapNPoint(IntPtr ptr, MEOSHandle? owner)
        {
            if (ptr == IntPtr.Zero)
            {
                return null;
            }

            return new NPoint(ptr, owner);
        }

        /// <summary>Every element of a C array of NPoint pointers, wrapped.</summary>
        public static NPoint?[] WrapNPointArray(IntPtr[] ptrs)
        {
            NPoint?[] wrapped = new NPoint?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapNPoint(ptrs[i]);
            }

            return wrapped;
        }

        /// <summary>Every element of a C array of NPoint values MEOS answers
        /// one after another in one block, wrapped: each element is an address
        /// inside the block, which is released once, with the C allocator's
        /// free, when no element holds it any more, so the elements share
        /// one owner of it.</summary>
        internal static NPoint?[] WrapNPointBlock(IntPtr[] ptrs)
        {
            MEOSHandle? owner = ptrs.Length > 0 && ptrs[0] != IntPtr.Zero
                ? new MEOSHandle(ptrs[0], MEOSHandle.FreeWithC) : null;
            NPoint?[] wrapped = new NPoint?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapNPoint(ptrs[i], owner);
            }

            return wrapped;
        }

        /// <summary>The value at <paramref name="ptr"/> as the NSegment
        /// class the model gives its runtime type, owning it: the pointer is
        /// a value a MEOS function answered and nothing else releases. A value
        /// this layer already holds is read as another class by a C# cast,
        /// never wrapped again: two owners of one value release it twice.</summary>
        public static NSegment? WrapNSegment(IntPtr ptr)
            => WrapNSegment(ptr, null);

        /// <summary>The value at <paramref name="ptr"/> as the NSegment
        /// class the model gives its runtime type, owned by
        /// <paramref name="owner"/>, or by a new owner where none is
        /// given.</summary>
        internal static NSegment? WrapNSegment(IntPtr ptr, MEOSHandle? owner)
        {
            if (ptr == IntPtr.Zero)
            {
                return null;
            }

            return new NSegment(ptr, owner);
        }

        /// <summary>Every element of a C array of NSegment pointers, wrapped.</summary>
        public static NSegment?[] WrapNSegmentArray(IntPtr[] ptrs)
        {
            NSegment?[] wrapped = new NSegment?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapNSegment(ptrs[i]);
            }

            return wrapped;
        }

        /// <summary>Every element of a C array of NSegment values MEOS answers
        /// one after another in one block, wrapped: each element is an address
        /// inside the block, which is released once, with the C allocator's
        /// free, when no element holds it any more, so the elements share
        /// one owner of it.</summary>
        internal static NSegment?[] WrapNSegmentBlock(IntPtr[] ptrs)
        {
            MEOSHandle? owner = ptrs.Length > 0 && ptrs[0] != IntPtr.Zero
                ? new MEOSHandle(ptrs[0], MEOSHandle.FreeWithC) : null;
            NSegment?[] wrapped = new NSegment?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapNSegment(ptrs[i], owner);
            }

            return wrapped;
        }

        /// <summary>The value at <paramref name="ptr"/> as the PCSchema
        /// class the model gives its runtime type, owning it: the pointer is
        /// a value a MEOS function answered and nothing else releases. A value
        /// this layer already holds is read as another class by a C# cast,
        /// never wrapped again: two owners of one value release it twice.</summary>
        public static PCSchema? WrapPCSchema(IntPtr ptr)
            => WrapPCSchema(ptr, null);

        /// <summary>The value at <paramref name="ptr"/> as the PCSchema
        /// class the model gives its runtime type, owned by
        /// <paramref name="owner"/>, or by a new owner where none is
        /// given.</summary>
        internal static PCSchema? WrapPCSchema(IntPtr ptr, MEOSHandle? owner)
        {
            if (ptr == IntPtr.Zero)
            {
                return null;
            }

            return new PCSchema(ptr, owner);
        }

        /// <summary>Every element of a C array of PCSchema pointers, wrapped.</summary>
        public static PCSchema?[] WrapPCSchemaArray(IntPtr[] ptrs)
        {
            PCSchema?[] wrapped = new PCSchema?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapPCSchema(ptrs[i]);
            }

            return wrapped;
        }

        /// <summary>Every element of a C array of PCSchema values MEOS answers
        /// one after another in one block, wrapped: each element is an address
        /// inside the block, which is released once, with the C allocator's
        /// free, when no element holds it any more, so the elements share
        /// one owner of it.</summary>
        internal static PCSchema?[] WrapPCSchemaBlock(IntPtr[] ptrs)
        {
            MEOSHandle? owner = ptrs.Length > 0 && ptrs[0] != IntPtr.Zero
                ? new MEOSHandle(ptrs[0], MEOSHandle.FreeWithC) : null;
            PCSchema?[] wrapped = new PCSchema?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapPCSchema(ptrs[i], owner);
            }

            return wrapped;
        }

        /// <summary>The value at <paramref name="ptr"/> as the PCPatch
        /// class the model gives its runtime type, owning it: the pointer is
        /// a value a MEOS function answered and nothing else releases. A value
        /// this layer already holds is read as another class by a C# cast,
        /// never wrapped again: two owners of one value release it twice.</summary>
        public static PCPatch? WrapPCPatch(IntPtr ptr)
            => WrapPCPatch(ptr, null);

        /// <summary>The value at <paramref name="ptr"/> as the PCPatch
        /// class the model gives its runtime type, owned by
        /// <paramref name="owner"/>, or by a new owner where none is
        /// given.</summary>
        internal static PCPatch? WrapPCPatch(IntPtr ptr, MEOSHandle? owner)
        {
            if (ptr == IntPtr.Zero)
            {
                return null;
            }

            return new PCPatch(ptr, owner);
        }

        /// <summary>Every element of a C array of PCPatch pointers, wrapped.</summary>
        public static PCPatch?[] WrapPCPatchArray(IntPtr[] ptrs)
        {
            PCPatch?[] wrapped = new PCPatch?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapPCPatch(ptrs[i]);
            }

            return wrapped;
        }

        /// <summary>Every element of a C array of PCPatch values MEOS answers
        /// one after another in one block, wrapped: each element is an address
        /// inside the block, which is released once, with the C allocator's
        /// free, when no element holds it any more, so the elements share
        /// one owner of it.</summary>
        internal static PCPatch?[] WrapPCPatchBlock(IntPtr[] ptrs)
        {
            MEOSHandle? owner = ptrs.Length > 0 && ptrs[0] != IntPtr.Zero
                ? new MEOSHandle(ptrs[0], MEOSHandle.FreeWithC) : null;
            PCPatch?[] wrapped = new PCPatch?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapPCPatch(ptrs[i], owner);
            }

            return wrapped;
        }

        /// <summary>The value at <paramref name="ptr"/> as the PCPoint
        /// class the model gives its runtime type, owning it: the pointer is
        /// a value a MEOS function answered and nothing else releases. A value
        /// this layer already holds is read as another class by a C# cast,
        /// never wrapped again: two owners of one value release it twice.</summary>
        public static PCPoint? WrapPCPoint(IntPtr ptr)
            => WrapPCPoint(ptr, null);

        /// <summary>The value at <paramref name="ptr"/> as the PCPoint
        /// class the model gives its runtime type, owned by
        /// <paramref name="owner"/>, or by a new owner where none is
        /// given.</summary>
        internal static PCPoint? WrapPCPoint(IntPtr ptr, MEOSHandle? owner)
        {
            if (ptr == IntPtr.Zero)
            {
                return null;
            }

            return new PCPoint(ptr, owner);
        }

        /// <summary>Every element of a C array of PCPoint pointers, wrapped.</summary>
        public static PCPoint?[] WrapPCPointArray(IntPtr[] ptrs)
        {
            PCPoint?[] wrapped = new PCPoint?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapPCPoint(ptrs[i]);
            }

            return wrapped;
        }

        /// <summary>Every element of a C array of PCPoint values MEOS answers
        /// one after another in one block, wrapped: each element is an address
        /// inside the block, which is released once, with the C allocator's
        /// free, when no element holds it any more, so the elements share
        /// one owner of it.</summary>
        internal static PCPoint?[] WrapPCPointBlock(IntPtr[] ptrs)
        {
            MEOSHandle? owner = ptrs.Length > 0 && ptrs[0] != IntPtr.Zero
                ? new MEOSHandle(ptrs[0], MEOSHandle.FreeWithC) : null;
            PCPoint?[] wrapped = new PCPoint?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapPCPoint(ptrs[i], owner);
            }

            return wrapped;
        }

        /// <summary>The value at <paramref name="ptr"/> as the Pose
        /// class the model gives its runtime type, owning it: the pointer is
        /// a value a MEOS function answered and nothing else releases. A value
        /// this layer already holds is read as another class by a C# cast,
        /// never wrapped again: two owners of one value release it twice.</summary>
        public static Pose? WrapPose(IntPtr ptr)
            => WrapPose(ptr, null);

        /// <summary>The value at <paramref name="ptr"/> as the Pose
        /// class the model gives its runtime type, owned by
        /// <paramref name="owner"/>, or by a new owner where none is
        /// given.</summary>
        internal static Pose? WrapPose(IntPtr ptr, MEOSHandle? owner)
        {
            if (ptr == IntPtr.Zero)
            {
                return null;
            }

            return new Pose(ptr, owner);
        }

        /// <summary>Every element of a C array of Pose pointers, wrapped.</summary>
        public static Pose?[] WrapPoseArray(IntPtr[] ptrs)
        {
            Pose?[] wrapped = new Pose?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapPose(ptrs[i]);
            }

            return wrapped;
        }

        /// <summary>Every element of a C array of Pose values MEOS answers
        /// one after another in one block, wrapped: each element is an address
        /// inside the block, which is released once, with the C allocator's
        /// free, when no element holds it any more, so the elements share
        /// one owner of it.</summary>
        internal static Pose?[] WrapPoseBlock(IntPtr[] ptrs)
        {
            MEOSHandle? owner = ptrs.Length > 0 && ptrs[0] != IntPtr.Zero
                ? new MEOSHandle(ptrs[0], MEOSHandle.FreeWithC) : null;
            Pose?[] wrapped = new Pose?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapPose(ptrs[i], owner);
            }

            return wrapped;
        }

        /// <summary>The value at <paramref name="ptr"/> as the PoseChain
        /// class the model gives its runtime type, owning it: the pointer is
        /// a value a MEOS function answered and nothing else releases. A value
        /// this layer already holds is read as another class by a C# cast,
        /// never wrapped again: two owners of one value release it twice.</summary>
        public static PoseChain? WrapPoseChain(IntPtr ptr)
            => WrapPoseChain(ptr, null);

        /// <summary>The value at <paramref name="ptr"/> as the PoseChain
        /// class the model gives its runtime type, owned by
        /// <paramref name="owner"/>, or by a new owner where none is
        /// given.</summary>
        internal static PoseChain? WrapPoseChain(IntPtr ptr, MEOSHandle? owner)
        {
            if (ptr == IntPtr.Zero)
            {
                return null;
            }

            return new PoseChain(ptr, owner);
        }

        /// <summary>Every element of a C array of PoseChain pointers, wrapped.</summary>
        public static PoseChain?[] WrapPoseChainArray(IntPtr[] ptrs)
        {
            PoseChain?[] wrapped = new PoseChain?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapPoseChain(ptrs[i]);
            }

            return wrapped;
        }

        /// <summary>Every element of a C array of PoseChain values MEOS answers
        /// one after another in one block, wrapped: each element is an address
        /// inside the block, which is released once, with the C allocator's
        /// free, when no element holds it any more, so the elements share
        /// one owner of it.</summary>
        internal static PoseChain?[] WrapPoseChainBlock(IntPtr[] ptrs)
        {
            MEOSHandle? owner = ptrs.Length > 0 && ptrs[0] != IntPtr.Zero
                ? new MEOSHandle(ptrs[0], MEOSHandle.FreeWithC) : null;
            PoseChain?[] wrapped = new PoseChain?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapPoseChain(ptrs[i], owner);
            }

            return wrapped;
        }

        /// <summary>The value at <paramref name="ptr"/> as the RTree
        /// class the model gives its runtime type, owning it: the pointer is
        /// a value a MEOS function answered and nothing else releases. A value
        /// this layer already holds is read as another class by a C# cast,
        /// never wrapped again: two owners of one value release it twice.</summary>
        public static RTree? WrapRTree(IntPtr ptr)
            => WrapRTree(ptr, null);

        /// <summary>The value at <paramref name="ptr"/> as the RTree
        /// class the model gives its runtime type, owned by
        /// <paramref name="owner"/>, or by a new owner where none is
        /// given.</summary>
        internal static RTree? WrapRTree(IntPtr ptr, MEOSHandle? owner)
        {
            if (ptr == IntPtr.Zero)
            {
                return null;
            }

            return new RTree(ptr, owner);
        }

        /// <summary>Every element of a C array of RTree pointers, wrapped.</summary>
        public static RTree?[] WrapRTreeArray(IntPtr[] ptrs)
        {
            RTree?[] wrapped = new RTree?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapRTree(ptrs[i]);
            }

            return wrapped;
        }

        /// <summary>Every element of a C array of RTree values MEOS answers
        /// one after another in one block, wrapped: each element is an address
        /// inside the block, which is released once, with the C allocator's
        /// free, when no element holds it any more, so the elements share
        /// one owner of it.</summary>
        internal static RTree?[] WrapRTreeBlock(IntPtr[] ptrs)
        {
            MEOSHandle? owner = ptrs.Length > 0 && ptrs[0] != IntPtr.Zero
                ? new MEOSHandle(ptrs[0], MEOSHandle.FreeWithC) : null;
            RTree?[] wrapped = new RTree?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapRTree(ptrs[i], owner);
            }

            return wrapped;
        }

        /// <summary>The value at <paramref name="ptr"/> as the RTreeNNCursor
        /// class the model gives its runtime type, owning it: the pointer is
        /// a value a MEOS function answered and nothing else releases. A value
        /// this layer already holds is read as another class by a C# cast,
        /// never wrapped again: two owners of one value release it twice.</summary>
        public static RTreeNNCursor? WrapRTreeNNCursor(IntPtr ptr)
            => WrapRTreeNNCursor(ptr, null);

        /// <summary>The value at <paramref name="ptr"/> as the RTreeNNCursor
        /// class the model gives its runtime type, owned by
        /// <paramref name="owner"/>, or by a new owner where none is
        /// given.</summary>
        internal static RTreeNNCursor? WrapRTreeNNCursor(IntPtr ptr, MEOSHandle? owner)
        {
            if (ptr == IntPtr.Zero)
            {
                return null;
            }

            return new RTreeNNCursor(ptr, owner);
        }

        /// <summary>Every element of a C array of RTreeNNCursor pointers, wrapped.</summary>
        public static RTreeNNCursor?[] WrapRTreeNNCursorArray(IntPtr[] ptrs)
        {
            RTreeNNCursor?[] wrapped = new RTreeNNCursor?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapRTreeNNCursor(ptrs[i]);
            }

            return wrapped;
        }

        /// <summary>Every element of a C array of RTreeNNCursor values MEOS answers
        /// one after another in one block, wrapped: each element is an address
        /// inside the block, which is released once, with the C allocator's
        /// free, when no element holds it any more, so the elements share
        /// one owner of it.</summary>
        internal static RTreeNNCursor?[] WrapRTreeNNCursorBlock(IntPtr[] ptrs)
        {
            MEOSHandle? owner = ptrs.Length > 0 && ptrs[0] != IntPtr.Zero
                ? new MEOSHandle(ptrs[0], MEOSHandle.FreeWithC) : null;
            RTreeNNCursor?[] wrapped = new RTreeNNCursor?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapRTreeNNCursor(ptrs[i], owner);
            }

            return wrapped;
        }

        /// <summary>The value at <paramref name="ptr"/> as the RaQuet
        /// class the model gives its runtime type, owning it: the pointer is
        /// a value a MEOS function answered and nothing else releases. A value
        /// this layer already holds is read as another class by a C# cast,
        /// never wrapped again: two owners of one value release it twice.</summary>
        public static RaQuet? WrapRaQuet(IntPtr ptr)
            => WrapRaQuet(ptr, null);

        /// <summary>The value at <paramref name="ptr"/> as the RaQuet
        /// class the model gives its runtime type, owned by
        /// <paramref name="owner"/>, or by a new owner where none is
        /// given.</summary>
        internal static RaQuet? WrapRaQuet(IntPtr ptr, MEOSHandle? owner)
        {
            if (ptr == IntPtr.Zero)
            {
                return null;
            }

            return new RaQuet(ptr, owner);
        }

        /// <summary>Every element of a C array of RaQuet pointers, wrapped.</summary>
        public static RaQuet?[] WrapRaQuetArray(IntPtr[] ptrs)
        {
            RaQuet?[] wrapped = new RaQuet?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapRaQuet(ptrs[i]);
            }

            return wrapped;
        }

        /// <summary>Every element of a C array of RaQuet values MEOS answers
        /// one after another in one block, wrapped: each element is an address
        /// inside the block, which is released once, with the C allocator's
        /// free, when no element holds it any more, so the elements share
        /// one owner of it.</summary>
        internal static RaQuet?[] WrapRaQuetBlock(IntPtr[] ptrs)
        {
            MEOSHandle? owner = ptrs.Length > 0 && ptrs[0] != IntPtr.Zero
                ? new MEOSHandle(ptrs[0], MEOSHandle.FreeWithC) : null;
            RaQuet?[] wrapped = new RaQuet?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapRaQuet(ptrs[i], owner);
            }

            return wrapped;
        }

        /// <summary>The value at <paramref name="ptr"/> as the Raster
        /// class the model gives its runtime type, owning it: the pointer is
        /// a value a MEOS function answered and nothing else releases. A value
        /// this layer already holds is read as another class by a C# cast,
        /// never wrapped again: two owners of one value release it twice.</summary>
        public static Raster? WrapRaster(IntPtr ptr)
            => WrapRaster(ptr, null);

        /// <summary>The value at <paramref name="ptr"/> as the Raster
        /// class the model gives its runtime type, owned by
        /// <paramref name="owner"/>, or by a new owner where none is
        /// given.</summary>
        internal static Raster? WrapRaster(IntPtr ptr, MEOSHandle? owner)
        {
            if (ptr == IntPtr.Zero)
            {
                return null;
            }

            return new Raster(ptr, owner);
        }

        /// <summary>Every element of a C array of Raster pointers, wrapped.</summary>
        public static Raster?[] WrapRasterArray(IntPtr[] ptrs)
        {
            Raster?[] wrapped = new Raster?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapRaster(ptrs[i]);
            }

            return wrapped;
        }

        /// <summary>Every element of a C array of Raster values MEOS answers
        /// one after another in one block, wrapped: each element is an address
        /// inside the block, which is released once, with the C allocator's
        /// free, when no element holds it any more, so the elements share
        /// one owner of it.</summary>
        internal static Raster?[] WrapRasterBlock(IntPtr[] ptrs)
        {
            MEOSHandle? owner = ptrs.Length > 0 && ptrs[0] != IntPtr.Zero
                ? new MEOSHandle(ptrs[0], MEOSHandle.FreeWithC) : null;
            Raster?[] wrapped = new Raster?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapRaster(ptrs[i], owner);
            }

            return wrapped;
        }

        /// <summary>The value at <paramref name="ptr"/> as the SPNNCursor
        /// class the model gives its runtime type, owning it: the pointer is
        /// a value a MEOS function answered and nothing else releases. A value
        /// this layer already holds is read as another class by a C# cast,
        /// never wrapped again: two owners of one value release it twice.</summary>
        public static SPNNCursor? WrapSPNNCursor(IntPtr ptr)
            => WrapSPNNCursor(ptr, null);

        /// <summary>The value at <paramref name="ptr"/> as the SPNNCursor
        /// class the model gives its runtime type, owned by
        /// <paramref name="owner"/>, or by a new owner where none is
        /// given.</summary>
        internal static SPNNCursor? WrapSPNNCursor(IntPtr ptr, MEOSHandle? owner)
        {
            if (ptr == IntPtr.Zero)
            {
                return null;
            }

            return new SPNNCursor(ptr, owner);
        }

        /// <summary>Every element of a C array of SPNNCursor pointers, wrapped.</summary>
        public static SPNNCursor?[] WrapSPNNCursorArray(IntPtr[] ptrs)
        {
            SPNNCursor?[] wrapped = new SPNNCursor?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapSPNNCursor(ptrs[i]);
            }

            return wrapped;
        }

        /// <summary>Every element of a C array of SPNNCursor values MEOS answers
        /// one after another in one block, wrapped: each element is an address
        /// inside the block, which is released once, with the C allocator's
        /// free, when no element holds it any more, so the elements share
        /// one owner of it.</summary>
        internal static SPNNCursor?[] WrapSPNNCursorBlock(IntPtr[] ptrs)
        {
            MEOSHandle? owner = ptrs.Length > 0 && ptrs[0] != IntPtr.Zero
                ? new MEOSHandle(ptrs[0], MEOSHandle.FreeWithC) : null;
            SPNNCursor?[] wrapped = new SPNNCursor?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapSPNNCursor(ptrs[i], owner);
            }

            return wrapped;
        }

        /// <summary>The value at <paramref name="ptr"/> as the SPTree
        /// class the model gives its runtime type, owning it: the pointer is
        /// a value a MEOS function answered and nothing else releases. A value
        /// this layer already holds is read as another class by a C# cast,
        /// never wrapped again: two owners of one value release it twice.</summary>
        public static SPTree? WrapSPTree(IntPtr ptr)
            => WrapSPTree(ptr, null);

        /// <summary>The value at <paramref name="ptr"/> as the SPTree
        /// class the model gives its runtime type, owned by
        /// <paramref name="owner"/>, or by a new owner where none is
        /// given.</summary>
        internal static SPTree? WrapSPTree(IntPtr ptr, MEOSHandle? owner)
        {
            if (ptr == IntPtr.Zero)
            {
                return null;
            }

            return new SPTree(ptr, owner);
        }

        /// <summary>Every element of a C array of SPTree pointers, wrapped.</summary>
        public static SPTree?[] WrapSPTreeArray(IntPtr[] ptrs)
        {
            SPTree?[] wrapped = new SPTree?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapSPTree(ptrs[i]);
            }

            return wrapped;
        }

        /// <summary>Every element of a C array of SPTree values MEOS answers
        /// one after another in one block, wrapped: each element is an address
        /// inside the block, which is released once, with the C allocator's
        /// free, when no element holds it any more, so the elements share
        /// one owner of it.</summary>
        internal static SPTree?[] WrapSPTreeBlock(IntPtr[] ptrs)
        {
            MEOSHandle? owner = ptrs.Length > 0 && ptrs[0] != IntPtr.Zero
                ? new MEOSHandle(ptrs[0], MEOSHandle.FreeWithC) : null;
            SPTree?[] wrapped = new SPTree?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapSPTree(ptrs[i], owner);
            }

            return wrapped;
        }

        /// <summary>The value at <paramref name="ptr"/> as the STBox
        /// class the model gives its runtime type, owning it: the pointer is
        /// a value a MEOS function answered and nothing else releases. A value
        /// this layer already holds is read as another class by a C# cast,
        /// never wrapped again: two owners of one value release it twice.</summary>
        public static STBox? WrapSTBox(IntPtr ptr)
            => WrapSTBox(ptr, null);

        /// <summary>The value at <paramref name="ptr"/> as the STBox
        /// class the model gives its runtime type, owned by
        /// <paramref name="owner"/>, or by a new owner where none is
        /// given.</summary>
        internal static STBox? WrapSTBox(IntPtr ptr, MEOSHandle? owner)
        {
            if (ptr == IntPtr.Zero)
            {
                return null;
            }

            return new STBox(ptr, owner);
        }

        /// <summary>Every element of a C array of STBox pointers, wrapped.</summary>
        public static STBox?[] WrapSTBoxArray(IntPtr[] ptrs)
        {
            STBox?[] wrapped = new STBox?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapSTBox(ptrs[i]);
            }

            return wrapped;
        }

        /// <summary>Every element of a C array of STBox values MEOS answers
        /// one after another in one block, wrapped: each element is an address
        /// inside the block, which is released once, with the C allocator's
        /// free, when no element holds it any more, so the elements share
        /// one owner of it.</summary>
        internal static STBox?[] WrapSTBoxBlock(IntPtr[] ptrs)
        {
            MEOSHandle? owner = ptrs.Length > 0 && ptrs[0] != IntPtr.Zero
                ? new MEOSHandle(ptrs[0], MEOSHandle.FreeWithC) : null;
            STBox?[] wrapped = new STBox?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapSTBox(ptrs[i], owner);
            }

            return wrapped;
        }

        /// <summary>The value at <paramref name="ptr"/> as the Set
        /// class the model gives its runtime type, owning it: the pointer is
        /// a value a MEOS function answered and nothing else releases. A value
        /// this layer already holds is read as another class by a C# cast,
        /// never wrapped again: two owners of one value release it twice.</summary>
        public static Set? WrapSet(IntPtr ptr)
            => WrapSet(ptr, null);

        /// <summary>The value at <paramref name="ptr"/> as the Set
        /// class the model gives its runtime type, owned by
        /// <paramref name="owner"/>, or by a new owner where none is
        /// given.</summary>
        internal static Set? WrapSet(IntPtr ptr, MEOSHandle? owner)
        {
            if (ptr == IntPtr.Zero)
            {
                return null;
            }

            // Set.settype, at byte 4
            return Marshal.ReadByte(ptr, 4) switch
            {
                5 => new DateSet(ptr, owner),  // T_DATESET
                12 => new FloatSet(ptr, owner),  // T_FLOATSET
                18 => new IntSet(ptr, owner),  // T_INTSET
                22 => new BigIntSet(ptr, owner),  // T_BIGINTSET
                32 => new TextSet(ptr, owner),  // T_TEXTSET
                38 => new TsTzSet(ptr, owner),  // T_TSTZSET
                43 => new GeomSet(ptr, owner),  // T_GEOMSET
                45 => new GeogSet(ptr, owner),  // T_GEOGSET
                49 => new NPointSet(ptr, owner),  // T_NPOINTSET
                55 => new PoseSet(ptr, owner),  // T_POSESET
                58 => new CBufferSet(ptr, owner),  // T_CBUFFERSET
                65 => new JsonbSet(ptr, owner),  // T_JSONBSET
                69 => new H3IndexSet(ptr, owner),  // T_H3INDEXSET
                72 => new QuadbinSet(ptr, owner),  // T_QUADBINSET
                75 => new PCPointSet(ptr, owner),  // T_PCPOINTSET
                78 => new PCPatchSet(ptr, owner),  // T_PCPATCHSET
                83 => new PoseChainSet(ptr, owner),  // T_POSECHAINSET
                86 => new S2CellSet(ptr, owner),  // T_S2CELLSET
                _ => new Set(ptr, owner),
            };
        }

        /// <summary>Every element of a C array of Set pointers, wrapped.</summary>
        public static Set?[] WrapSetArray(IntPtr[] ptrs)
        {
            Set?[] wrapped = new Set?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapSet(ptrs[i]);
            }

            return wrapped;
        }

        /// <summary>Every element of a C array of Set values MEOS answers
        /// one after another in one block, wrapped: each element is an address
        /// inside the block, which is released once, with the C allocator's
        /// free, when no element holds it any more, so the elements share
        /// one owner of it.</summary>
        internal static Set?[] WrapSetBlock(IntPtr[] ptrs)
        {
            MEOSHandle? owner = ptrs.Length > 0 && ptrs[0] != IntPtr.Zero
                ? new MEOSHandle(ptrs[0], MEOSHandle.FreeWithC) : null;
            Set?[] wrapped = new Set?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapSet(ptrs[i], owner);
            }

            return wrapped;
        }

        /// <summary>The value at <paramref name="ptr"/> as the SkipList
        /// class the model gives its runtime type, owning it: the pointer is
        /// a value a MEOS function answered and nothing else releases. A value
        /// this layer already holds is read as another class by a C# cast,
        /// never wrapped again: two owners of one value release it twice.</summary>
        public static SkipList? WrapSkipList(IntPtr ptr)
            => WrapSkipList(ptr, null);

        /// <summary>The value at <paramref name="ptr"/> as the SkipList
        /// class the model gives its runtime type, owned by
        /// <paramref name="owner"/>, or by a new owner where none is
        /// given.</summary>
        internal static SkipList? WrapSkipList(IntPtr ptr, MEOSHandle? owner)
        {
            if (ptr == IntPtr.Zero)
            {
                return null;
            }

            return new SkipList(ptr, owner);
        }

        /// <summary>Every element of a C array of SkipList pointers, wrapped.</summary>
        public static SkipList?[] WrapSkipListArray(IntPtr[] ptrs)
        {
            SkipList?[] wrapped = new SkipList?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapSkipList(ptrs[i]);
            }

            return wrapped;
        }

        /// <summary>Every element of a C array of SkipList values MEOS answers
        /// one after another in one block, wrapped: each element is an address
        /// inside the block, which is released once, with the C allocator's
        /// free, when no element holds it any more, so the elements share
        /// one owner of it.</summary>
        internal static SkipList?[] WrapSkipListBlock(IntPtr[] ptrs)
        {
            MEOSHandle? owner = ptrs.Length > 0 && ptrs[0] != IntPtr.Zero
                ? new MEOSHandle(ptrs[0], MEOSHandle.FreeWithC) : null;
            SkipList?[] wrapped = new SkipList?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapSkipList(ptrs[i], owner);
            }

            return wrapped;
        }

        /// <summary>The value at <paramref name="ptr"/> as the Span
        /// class the model gives its runtime type, owning it: the pointer is
        /// a value a MEOS function answered and nothing else releases. A value
        /// this layer already holds is read as another class by a C# cast,
        /// never wrapped again: two owners of one value release it twice.</summary>
        public static Span? WrapSpan(IntPtr ptr)
            => WrapSpan(ptr, null);

        /// <summary>The value at <paramref name="ptr"/> as the Span
        /// class the model gives its runtime type, owned by
        /// <paramref name="owner"/>, or by a new owner where none is
        /// given.</summary>
        internal static Span? WrapSpan(IntPtr ptr, MEOSHandle? owner)
        {
            if (ptr == IntPtr.Zero)
            {
                return null;
            }

            // Span.spantype, at byte 0
            return Marshal.ReadByte(ptr, 0) switch
            {
                6 => new DateSpan(ptr, owner),  // T_DATESPAN
                13 => new FloatSpan(ptr, owner),  // T_FLOATSPAN
                19 => new IntSpan(ptr, owner),  // T_INTSPAN
                23 => new BigIntSpan(ptr, owner),  // T_BIGINTSPAN
                39 => new TsTzSpan(ptr, owner),  // T_TSTZSPAN
                _ => new Span(ptr, owner),
            };
        }

        /// <summary>Every element of a C array of Span pointers, wrapped.</summary>
        public static Span?[] WrapSpanArray(IntPtr[] ptrs)
        {
            Span?[] wrapped = new Span?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapSpan(ptrs[i]);
            }

            return wrapped;
        }

        /// <summary>Every element of a C array of Span values MEOS answers
        /// one after another in one block, wrapped: each element is an address
        /// inside the block, which is released once, with the C allocator's
        /// free, when no element holds it any more, so the elements share
        /// one owner of it.</summary>
        internal static Span?[] WrapSpanBlock(IntPtr[] ptrs)
        {
            MEOSHandle? owner = ptrs.Length > 0 && ptrs[0] != IntPtr.Zero
                ? new MEOSHandle(ptrs[0], MEOSHandle.FreeWithC) : null;
            Span?[] wrapped = new Span?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapSpan(ptrs[i], owner);
            }

            return wrapped;
        }

        /// <summary>The value at <paramref name="ptr"/> as the SpanSet
        /// class the model gives its runtime type, owning it: the pointer is
        /// a value a MEOS function answered and nothing else releases. A value
        /// this layer already holds is read as another class by a C# cast,
        /// never wrapped again: two owners of one value release it twice.</summary>
        public static SpanSet? WrapSpanSet(IntPtr ptr)
            => WrapSpanSet(ptr, null);

        /// <summary>The value at <paramref name="ptr"/> as the SpanSet
        /// class the model gives its runtime type, owned by
        /// <paramref name="owner"/>, or by a new owner where none is
        /// given.</summary>
        internal static SpanSet? WrapSpanSet(IntPtr ptr, MEOSHandle? owner)
        {
            if (ptr == IntPtr.Zero)
            {
                return null;
            }

            // SpanSet.spansettype, at byte 4
            return Marshal.ReadByte(ptr, 4) switch
            {
                7 => new DateSpanSet(ptr, owner),  // T_DATESPANSET
                14 => new FloatSpanSet(ptr, owner),  // T_FLOATSPANSET
                20 => new IntSpanSet(ptr, owner),  // T_INTSPANSET
                24 => new BigIntSpanSet(ptr, owner),  // T_BIGINTSPANSET
                40 => new TsTzSpanSet(ptr, owner),  // T_TSTZSPANSET
                _ => new SpanSet(ptr, owner),
            };
        }

        /// <summary>Every element of a C array of SpanSet pointers, wrapped.</summary>
        public static SpanSet?[] WrapSpanSetArray(IntPtr[] ptrs)
        {
            SpanSet?[] wrapped = new SpanSet?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapSpanSet(ptrs[i]);
            }

            return wrapped;
        }

        /// <summary>Every element of a C array of SpanSet values MEOS answers
        /// one after another in one block, wrapped: each element is an address
        /// inside the block, which is released once, with the C allocator's
        /// free, when no element holds it any more, so the elements share
        /// one owner of it.</summary>
        internal static SpanSet?[] WrapSpanSetBlock(IntPtr[] ptrs)
        {
            MEOSHandle? owner = ptrs.Length > 0 && ptrs[0] != IntPtr.Zero
                ? new MEOSHandle(ptrs[0], MEOSHandle.FreeWithC) : null;
            SpanSet?[] wrapped = new SpanSet?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapSpanSet(ptrs[i], owner);
            }

            return wrapped;
        }

        /// <summary>The value at <paramref name="ptr"/> as the SpanStats
        /// class the model gives its runtime type, owning it: the pointer is
        /// a value a MEOS function answered and nothing else releases. A value
        /// this layer already holds is read as another class by a C# cast,
        /// never wrapped again: two owners of one value release it twice.</summary>
        public static SpanStats? WrapSpanStats(IntPtr ptr)
            => WrapSpanStats(ptr, null);

        /// <summary>The value at <paramref name="ptr"/> as the SpanStats
        /// class the model gives its runtime type, owned by
        /// <paramref name="owner"/>, or by a new owner where none is
        /// given.</summary>
        internal static SpanStats? WrapSpanStats(IntPtr ptr, MEOSHandle? owner)
        {
            if (ptr == IntPtr.Zero)
            {
                return null;
            }

            return new SpanStats(ptr, owner);
        }

        /// <summary>Every element of a C array of SpanStats pointers, wrapped.</summary>
        public static SpanStats?[] WrapSpanStatsArray(IntPtr[] ptrs)
        {
            SpanStats?[] wrapped = new SpanStats?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapSpanStats(ptrs[i]);
            }

            return wrapped;
        }

        /// <summary>Every element of a C array of SpanStats values MEOS answers
        /// one after another in one block, wrapped: each element is an address
        /// inside the block, which is released once, with the C allocator's
        /// free, when no element holds it any more, so the elements share
        /// one owner of it.</summary>
        internal static SpanStats?[] WrapSpanStatsBlock(IntPtr[] ptrs)
        {
            MEOSHandle? owner = ptrs.Length > 0 && ptrs[0] != IntPtr.Zero
                ? new MEOSHandle(ptrs[0], MEOSHandle.FreeWithC) : null;
            SpanStats?[] wrapped = new SpanStats?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapSpanStats(ptrs[i], owner);
            }

            return wrapped;
        }

        /// <summary>The value at <paramref name="ptr"/> as the TBox
        /// class the model gives its runtime type, owning it: the pointer is
        /// a value a MEOS function answered and nothing else releases. A value
        /// this layer already holds is read as another class by a C# cast,
        /// never wrapped again: two owners of one value release it twice.</summary>
        public static TBox? WrapTBox(IntPtr ptr)
            => WrapTBox(ptr, null);

        /// <summary>The value at <paramref name="ptr"/> as the TBox
        /// class the model gives its runtime type, owned by
        /// <paramref name="owner"/>, or by a new owner where none is
        /// given.</summary>
        internal static TBox? WrapTBox(IntPtr ptr, MEOSHandle? owner)
        {
            if (ptr == IntPtr.Zero)
            {
                return null;
            }

            return new TBox(ptr, owner);
        }

        /// <summary>Every element of a C array of TBox pointers, wrapped.</summary>
        public static TBox?[] WrapTBoxArray(IntPtr[] ptrs)
        {
            TBox?[] wrapped = new TBox?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapTBox(ptrs[i]);
            }

            return wrapped;
        }

        /// <summary>Every element of a C array of TBox values MEOS answers
        /// one after another in one block, wrapped: each element is an address
        /// inside the block, which is released once, with the C allocator's
        /// free, when no element holds it any more, so the elements share
        /// one owner of it.</summary>
        internal static TBox?[] WrapTBoxBlock(IntPtr[] ptrs)
        {
            MEOSHandle? owner = ptrs.Length > 0 && ptrs[0] != IntPtr.Zero
                ? new MEOSHandle(ptrs[0], MEOSHandle.FreeWithC) : null;
            TBox?[] wrapped = new TBox?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapTBox(ptrs[i], owner);
            }

            return wrapped;
        }

        /// <summary>The value at <paramref name="ptr"/> as the TPCBox
        /// class the model gives its runtime type, owning it: the pointer is
        /// a value a MEOS function answered and nothing else releases. A value
        /// this layer already holds is read as another class by a C# cast,
        /// never wrapped again: two owners of one value release it twice.</summary>
        public static TPCBox? WrapTPCBox(IntPtr ptr)
            => WrapTPCBox(ptr, null);

        /// <summary>The value at <paramref name="ptr"/> as the TPCBox
        /// class the model gives its runtime type, owned by
        /// <paramref name="owner"/>, or by a new owner where none is
        /// given.</summary>
        internal static TPCBox? WrapTPCBox(IntPtr ptr, MEOSHandle? owner)
        {
            if (ptr == IntPtr.Zero)
            {
                return null;
            }

            return new TPCBox(ptr, owner);
        }

        /// <summary>Every element of a C array of TPCBox pointers, wrapped.</summary>
        public static TPCBox?[] WrapTPCBoxArray(IntPtr[] ptrs)
        {
            TPCBox?[] wrapped = new TPCBox?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapTPCBox(ptrs[i]);
            }

            return wrapped;
        }

        /// <summary>Every element of a C array of TPCBox values MEOS answers
        /// one after another in one block, wrapped: each element is an address
        /// inside the block, which is released once, with the C allocator's
        /// free, when no element holds it any more, so the elements share
        /// one owner of it.</summary>
        internal static TPCBox?[] WrapTPCBoxBlock(IntPtr[] ptrs)
        {
            MEOSHandle? owner = ptrs.Length > 0 && ptrs[0] != IntPtr.Zero
                ? new MEOSHandle(ptrs[0], MEOSHandle.FreeWithC) : null;
            TPCBox?[] wrapped = new TPCBox?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapTPCBox(ptrs[i], owner);
            }

            return wrapped;
        }

        /// <summary>The value at <paramref name="ptr"/> as the Temporal
        /// class the model gives its runtime type, owning it: the pointer is
        /// a value a MEOS function answered and nothing else releases. A value
        /// this layer already holds is read as another class by a C# cast,
        /// never wrapped again: two owners of one value release it twice.</summary>
        public static Temporal? WrapTemporal(IntPtr ptr)
            => WrapTemporal(ptr, null);

        /// <summary>The value at <paramref name="ptr"/> as the Temporal
        /// class the model gives its runtime type, owned by
        /// <paramref name="owner"/>, or by a new owner where none is
        /// given.</summary>
        internal static Temporal? WrapTemporal(IntPtr ptr, MEOSHandle? owner)
        {
            if (ptr == IntPtr.Zero)
            {
                return null;
            }

            // Temporal.temptype, at byte 4
            return Marshal.ReadByte(ptr, 4) switch
            {
                26 => WrapTBoolSubtype(ptr, owner),  // T_TBOOL
                33 => WrapTFloatSubtype(ptr, owner),  // T_TFLOAT
                35 => WrapTIntSubtype(ptr, owner),  // T_TINT
                41 => WrapTTextSubtype(ptr, owner),  // T_TTEXT
                46 => WrapTGeomPointSubtype(ptr, owner),  // T_TGEOMPOINT
                47 => WrapTGeogPointSubtype(ptr, owner),  // T_TGEOGPOINT
                51 => WrapTNPointSubtype(ptr, owner),  // T_TNPOINT
                56 => WrapTPoseSubtype(ptr, owner),  // T_TPOSE
                59 => WrapTCBufferSubtype(ptr, owner),  // T_TCBUFFER
                60 => WrapTGeometrySubtype(ptr, owner),  // T_TGEOMETRY
                61 => WrapTGeographySubtype(ptr, owner),  // T_TGEOGRAPHY
                62 => WrapTRGeometrySubtype(ptr, owner),  // T_TRGEOMETRY
                66 => WrapTJsonbSubtype(ptr, owner),  // T_TJSONB
                67 => WrapTBigIntSubtype(ptr, owner),  // T_TBIGINT
                70 => WrapTH3IndexSubtype(ptr, owner),  // T_TH3INDEX
                73 => WrapTQuadbinSubtype(ptr, owner),  // T_TQUADBIN
                76 => WrapTPCPointSubtype(ptr, owner),  // T_TPCPOINT
                79 => WrapTPCPatchSubtype(ptr, owner),  // T_TPCPATCH
                84 => WrapTPoseChainSubtype(ptr, owner),  // T_TPOSECHAIN
                87 => WrapTS2CellSubtype(ptr, owner),  // T_TS2CELL
                _ => new Temporal(ptr, owner),
            };
        }

        /// <summary>Every element of a C array of Temporal pointers, wrapped.</summary>
        public static Temporal?[] WrapTemporalArray(IntPtr[] ptrs)
        {
            Temporal?[] wrapped = new Temporal?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapTemporal(ptrs[i]);
            }

            return wrapped;
        }

        /// <summary>Every element of a C array of Temporal values MEOS answers
        /// one after another in one block, wrapped: each element is an address
        /// inside the block, which is released once, with the C allocator's
        /// free, when no element holds it any more, so the elements share
        /// one owner of it.</summary>
        internal static Temporal?[] WrapTemporalBlock(IntPtr[] ptrs)
        {
            MEOSHandle? owner = ptrs.Length > 0 && ptrs[0] != IntPtr.Zero
                ? new MEOSHandle(ptrs[0], MEOSHandle.FreeWithC) : null;
            Temporal?[] wrapped = new Temporal?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapTemporal(ptrs[i], owner);
            }

            return wrapped;
        }

        /// <summary>The concrete TBigInt class for the template subtype
        /// at byte 5.</summary>
        private static TBigInt WrapTBigIntSubtype(IntPtr ptr, MEOSHandle? owner)
            => Marshal.ReadByte(ptr, 5) switch
            {
                1 => new TBigIntInst(ptr, owner),
                2 => new TBigIntSeq(ptr, owner),
                3 => new TBigIntSeqSet(ptr, owner),
                _ => new TBigInt(ptr, owner),
            };

        /// <summary>The concrete TBool class for the template subtype
        /// at byte 5.</summary>
        private static TBool WrapTBoolSubtype(IntPtr ptr, MEOSHandle? owner)
            => Marshal.ReadByte(ptr, 5) switch
            {
                1 => new TBoolInst(ptr, owner),
                2 => new TBoolSeq(ptr, owner),
                3 => new TBoolSeqSet(ptr, owner),
                _ => new TBool(ptr, owner),
            };

        /// <summary>The concrete TCBuffer class for the template subtype
        /// at byte 5.</summary>
        private static TCBuffer WrapTCBufferSubtype(IntPtr ptr, MEOSHandle? owner)
            => Marshal.ReadByte(ptr, 5) switch
            {
                1 => new TCBufferInst(ptr, owner),
                2 => new TCBufferSeq(ptr, owner),
                3 => new TCBufferSeqSet(ptr, owner),
                _ => new TCBuffer(ptr, owner),
            };

        /// <summary>The concrete TFloat class for the template subtype
        /// at byte 5.</summary>
        private static TFloat WrapTFloatSubtype(IntPtr ptr, MEOSHandle? owner)
            => Marshal.ReadByte(ptr, 5) switch
            {
                1 => new TFloatInst(ptr, owner),
                2 => new TFloatSeq(ptr, owner),
                3 => new TFloatSeqSet(ptr, owner),
                _ => new TFloat(ptr, owner),
            };

        /// <summary>The concrete TGeogPoint class for the template subtype
        /// at byte 5.</summary>
        private static TGeogPoint WrapTGeogPointSubtype(IntPtr ptr, MEOSHandle? owner)
            => Marshal.ReadByte(ptr, 5) switch
            {
                1 => new TGeogPointInst(ptr, owner),
                2 => new TGeogPointSeq(ptr, owner),
                3 => new TGeogPointSeqSet(ptr, owner),
                _ => new TGeogPoint(ptr, owner),
            };

        /// <summary>The concrete TGeography class for the template subtype
        /// at byte 5.</summary>
        private static TGeography WrapTGeographySubtype(IntPtr ptr, MEOSHandle? owner)
            => Marshal.ReadByte(ptr, 5) switch
            {
                1 => new TGeographyInst(ptr, owner),
                2 => new TGeographySeq(ptr, owner),
                3 => new TGeographySeqSet(ptr, owner),
                _ => new TGeography(ptr, owner),
            };

        /// <summary>The concrete TGeomPoint class for the template subtype
        /// at byte 5.</summary>
        private static TGeomPoint WrapTGeomPointSubtype(IntPtr ptr, MEOSHandle? owner)
            => Marshal.ReadByte(ptr, 5) switch
            {
                1 => new TGeomPointInst(ptr, owner),
                2 => new TGeomPointSeq(ptr, owner),
                3 => new TGeomPointSeqSet(ptr, owner),
                _ => new TGeomPoint(ptr, owner),
            };

        /// <summary>The concrete TGeometry class for the template subtype
        /// at byte 5.</summary>
        private static TGeometry WrapTGeometrySubtype(IntPtr ptr, MEOSHandle? owner)
            => Marshal.ReadByte(ptr, 5) switch
            {
                1 => new TGeometryInst(ptr, owner),
                2 => new TGeometrySeq(ptr, owner),
                3 => new TGeometrySeqSet(ptr, owner),
                _ => new TGeometry(ptr, owner),
            };

        /// <summary>The concrete TH3Index class for the template subtype
        /// at byte 5.</summary>
        private static TH3Index WrapTH3IndexSubtype(IntPtr ptr, MEOSHandle? owner)
            => Marshal.ReadByte(ptr, 5) switch
            {
                1 => new TH3IndexInst(ptr, owner),
                2 => new TH3IndexSeq(ptr, owner),
                3 => new TH3IndexSeqSet(ptr, owner),
                _ => new TH3Index(ptr, owner),
            };

        /// <summary>The concrete TInt class for the template subtype
        /// at byte 5.</summary>
        private static TInt WrapTIntSubtype(IntPtr ptr, MEOSHandle? owner)
            => Marshal.ReadByte(ptr, 5) switch
            {
                1 => new TIntInst(ptr, owner),
                2 => new TIntSeq(ptr, owner),
                3 => new TIntSeqSet(ptr, owner),
                _ => new TInt(ptr, owner),
            };

        /// <summary>The concrete TJsonb class for the template subtype
        /// at byte 5.</summary>
        private static TJsonb WrapTJsonbSubtype(IntPtr ptr, MEOSHandle? owner)
            => Marshal.ReadByte(ptr, 5) switch
            {
                1 => new TJsonbInst(ptr, owner),
                2 => new TJsonbSeq(ptr, owner),
                3 => new TJsonbSeqSet(ptr, owner),
                _ => new TJsonb(ptr, owner),
            };

        /// <summary>The concrete TNPoint class for the template subtype
        /// at byte 5.</summary>
        private static TNPoint WrapTNPointSubtype(IntPtr ptr, MEOSHandle? owner)
            => Marshal.ReadByte(ptr, 5) switch
            {
                1 => new TNPointInst(ptr, owner),
                2 => new TNPointSeq(ptr, owner),
                3 => new TNPointSeqSet(ptr, owner),
                _ => new TNPoint(ptr, owner),
            };

        /// <summary>The concrete TPCPatch class for the template subtype
        /// at byte 5.</summary>
        private static TPCPatch WrapTPCPatchSubtype(IntPtr ptr, MEOSHandle? owner)
            => Marshal.ReadByte(ptr, 5) switch
            {
                1 => new TPCPatchInst(ptr, owner),
                2 => new TPCPatchSeq(ptr, owner),
                3 => new TPCPatchSeqSet(ptr, owner),
                _ => new TPCPatch(ptr, owner),
            };

        /// <summary>The concrete TPCPoint class for the template subtype
        /// at byte 5.</summary>
        private static TPCPoint WrapTPCPointSubtype(IntPtr ptr, MEOSHandle? owner)
            => Marshal.ReadByte(ptr, 5) switch
            {
                1 => new TPCPointInst(ptr, owner),
                2 => new TPCPointSeq(ptr, owner),
                3 => new TPCPointSeqSet(ptr, owner),
                _ => new TPCPoint(ptr, owner),
            };

        /// <summary>The concrete TPose class for the template subtype
        /// at byte 5.</summary>
        private static TPose WrapTPoseSubtype(IntPtr ptr, MEOSHandle? owner)
            => Marshal.ReadByte(ptr, 5) switch
            {
                1 => new TPoseInst(ptr, owner),
                2 => new TPoseSeq(ptr, owner),
                3 => new TPoseSeqSet(ptr, owner),
                _ => new TPose(ptr, owner),
            };

        /// <summary>The concrete TPoseChain class for the template subtype
        /// at byte 5.</summary>
        private static TPoseChain WrapTPoseChainSubtype(IntPtr ptr, MEOSHandle? owner)
            => Marshal.ReadByte(ptr, 5) switch
            {
                1 => new TPoseChainInst(ptr, owner),
                2 => new TPoseChainSeq(ptr, owner),
                3 => new TPoseChainSeqSet(ptr, owner),
                _ => new TPoseChain(ptr, owner),
            };

        /// <summary>The concrete TQuadbin class for the template subtype
        /// at byte 5.</summary>
        private static TQuadbin WrapTQuadbinSubtype(IntPtr ptr, MEOSHandle? owner)
            => Marshal.ReadByte(ptr, 5) switch
            {
                1 => new TQuadbinInst(ptr, owner),
                2 => new TQuadbinSeq(ptr, owner),
                3 => new TQuadbinSeqSet(ptr, owner),
                _ => new TQuadbin(ptr, owner),
            };

        /// <summary>The concrete TRGeometry class for the template subtype
        /// at byte 5.</summary>
        private static TRGeometry WrapTRGeometrySubtype(IntPtr ptr, MEOSHandle? owner)
            => Marshal.ReadByte(ptr, 5) switch
            {
                1 => new TRGeometryInst(ptr, owner),
                2 => new TRGeometrySeq(ptr, owner),
                3 => new TRGeometrySeqSet(ptr, owner),
                _ => new TRGeometry(ptr, owner),
            };

        /// <summary>The concrete TS2Cell class for the template subtype
        /// at byte 5.</summary>
        private static TS2Cell WrapTS2CellSubtype(IntPtr ptr, MEOSHandle? owner)
            => Marshal.ReadByte(ptr, 5) switch
            {
                1 => new TS2CellInst(ptr, owner),
                2 => new TS2CellSeq(ptr, owner),
                3 => new TS2CellSeqSet(ptr, owner),
                _ => new TS2Cell(ptr, owner),
            };

        /// <summary>The concrete TText class for the template subtype
        /// at byte 5.</summary>
        private static TText WrapTTextSubtype(IntPtr ptr, MEOSHandle? owner)
            => Marshal.ReadByte(ptr, 5) switch
            {
                1 => new TTextInst(ptr, owner),
                2 => new TTextSeq(ptr, owner),
                3 => new TTextSeqSet(ptr, owner),
                _ => new TText(ptr, owner),
            };

        /// <summary>The value at <paramref name="ptr"/> as the TemporalStats
        /// class the model gives its runtime type, owning it: the pointer is
        /// a value a MEOS function answered and nothing else releases. A value
        /// this layer already holds is read as another class by a C# cast,
        /// never wrapped again: two owners of one value release it twice.</summary>
        public static TemporalStats? WrapTemporalStats(IntPtr ptr)
            => WrapTemporalStats(ptr, null);

        /// <summary>The value at <paramref name="ptr"/> as the TemporalStats
        /// class the model gives its runtime type, owned by
        /// <paramref name="owner"/>, or by a new owner where none is
        /// given.</summary>
        internal static TemporalStats? WrapTemporalStats(IntPtr ptr, MEOSHandle? owner)
        {
            if (ptr == IntPtr.Zero)
            {
                return null;
            }

            return new TemporalStats(ptr, owner);
        }

        /// <summary>Every element of a C array of TemporalStats pointers, wrapped.</summary>
        public static TemporalStats?[] WrapTemporalStatsArray(IntPtr[] ptrs)
        {
            TemporalStats?[] wrapped = new TemporalStats?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapTemporalStats(ptrs[i]);
            }

            return wrapped;
        }

        /// <summary>Every element of a C array of TemporalStats values MEOS answers
        /// one after another in one block, wrapped: each element is an address
        /// inside the block, which is released once, with the C allocator's
        /// free, when no element holds it any more, so the elements share
        /// one owner of it.</summary>
        internal static TemporalStats?[] WrapTemporalStatsBlock(IntPtr[] ptrs)
        {
            MEOSHandle? owner = ptrs.Length > 0 && ptrs[0] != IntPtr.Zero
                ? new MEOSHandle(ptrs[0], MEOSHandle.FreeWithC) : null;
            TemporalStats?[] wrapped = new TemporalStats?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapTemporalStats(ptrs[i], owner);
            }

            return wrapped;
        }

        /// <summary>The value at <paramref name="ptr"/> as the Text
        /// class the model gives its runtime type, owning it: the pointer is
        /// a value a MEOS function answered and nothing else releases. A value
        /// this layer already holds is read as another class by a C# cast,
        /// never wrapped again: two owners of one value release it twice.</summary>
        public static Text? WrapText(IntPtr ptr)
            => WrapText(ptr, null);

        /// <summary>The value at <paramref name="ptr"/> as the Text
        /// class the model gives its runtime type, owned by
        /// <paramref name="owner"/>, or by a new owner where none is
        /// given.</summary>
        internal static Text? WrapText(IntPtr ptr, MEOSHandle? owner)
        {
            if (ptr == IntPtr.Zero)
            {
                return null;
            }

            return new Text(ptr, owner);
        }

        /// <summary>Every element of a C array of Text pointers, wrapped.</summary>
        public static Text?[] WrapTextArray(IntPtr[] ptrs)
        {
            Text?[] wrapped = new Text?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapText(ptrs[i]);
            }

            return wrapped;
        }

        /// <summary>Every element of a C array of Text values MEOS answers
        /// one after another in one block, wrapped: each element is an address
        /// inside the block, which is released once, with the C allocator's
        /// free, when no element holds it any more, so the elements share
        /// one owner of it.</summary>
        internal static Text?[] WrapTextBlock(IntPtr[] ptrs)
        {
            MEOSHandle? owner = ptrs.Length > 0 && ptrs[0] != IntPtr.Zero
                ? new MEOSHandle(ptrs[0], MEOSHandle.FreeWithC) : null;
            Text?[] wrapped = new Text?[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {
                wrapped[i] = WrapText(ptrs[i], owner);
            }

            return wrapped;
        }

    }
}
