#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The dimension schema a point cloud value is read through. Every pcpoint and pcpatch accessor takes one, and the process-global cache answers it for a pcid. MEOS registers it in no enum, so it names no temptype.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class PCSchema : Value
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by an owner that releases nothing
        /// where none is given: the catalog states no release of it.</summary>
        internal PCSchema(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? MEOSHandle.Unreleased(ptr)) { }

        public static void Clear()
            => Meos.MeosPcSchemaClear();

        public static string? Compression(uint pcid)
            => Meos.MeosPcSchemaCompression(pcid);

        public static PCSchema? FromDims(uint pcid, int srid, string compression, PCDimensionSpec[] dims)
        {
            var _dimsStrings = new List<IntPtr>();
            IntPtr _dims = PCDimensionSpec.ToBlock(dims, _dimsStrings);

            try
            {
                return MEOSFactory.WrapPCSchema(Meos.MeosPcSchemaFromDims(pcid, srid, compression, _dims, dims.Length));
            }
            finally
            {
                foreach (IntPtr _string in _dimsStrings)
                {
                    Marshal.FreeCoTaskMem(_string);
                }
                Marshal.FreeHGlobal(_dims);
            }
        }

        public static PCSchema? Get(uint pcid)
            => MEOSFactory.WrapPCSchema(Meos.MeosPcSchema(pcid));

        public static int NDims(uint pcid)
            => Meos.MeosPcSchemaNdims(pcid);

        public static void Register(uint pcid, PCSchema schema)
        {
            using var _held = MEOSHold.Of(schema);

            Meos.MeosPcSchemaRegister(pcid, schema.Ptr);
        }

        public static bool RegisterDims(uint pcid, int srid, string compression, PCDimensionSpec[] dims)
        {
            var _dimsStrings = new List<IntPtr>();
            IntPtr _dims = PCDimensionSpec.ToBlock(dims, _dimsStrings);

            try
            {
                return Meos.MeosPcSchemaRegisterDims(pcid, srid, compression, _dims, dims.Length);
            }
            finally
            {
                foreach (IntPtr _string in _dimsStrings)
                {
                    Marshal.FreeCoTaskMem(_string);
                }
                Marshal.FreeHGlobal(_dims);
            }
        }

        public static void RegisterXml(uint pcid, PCSchema schema, string xml_text)
        {
            using var _held = MEOSHold.Of(schema);

            Meos.MeosPcSchemaRegisterXml(pcid, schema.Ptr, xml_text);
        }

        public static int SRID(uint pcid)
            => Meos.MeosPcSchemaSrid(pcid);

        public static string? Xml(uint pcid)
            => Meos.MeosPcSchemaXml(pcid);

    }
}
