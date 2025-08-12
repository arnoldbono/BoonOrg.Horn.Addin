// (c) 2025 Roland Boon

using System.Reflection.Metadata;
using BoonOrg.Commands;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;
using BoonOrg.Geometry;
using BoonOrg.Identification;
using BoonOrg.Storage;

namespace BoonOrg.Horn.Addin
{
    internal sealed class OperationHornToTrimesh : Operation, IExecuteWithCommandExecuter
    {
        private readonly IHornToTrimeshConverter m_converter;
        private readonly IDocumentServer m_documentServer;

        public OperationHornToTrimesh(IParameterCollection parameters,
            IHornToTrimeshConverter converter,
            IDocumentServer documentServer) : base(parameters)
        {
            m_converter = converter;
            m_documentServer = documentServer;
        }

        public bool Execute(ICommandExecuter commandExecuter)
        {
            var document = m_documentServer.Document;
            var container = document.Get<IIdentifiableContainer>();

            // Mandatory parameters
            if (!Parameters.GetIdentifiable(@"horn", container, out IHorn3D horn) ||
                !Parameters.GetString(@"name", out var name))
            {
                return false;
            }

            // Optional parameters
            if (!Parameters.GetInt(@"n", out var n) || n < 1)
            {
                n = 10;
            }
            if (!Parameters.GetInt(@"m", out var m) || m < 1)
            {
                m = 10;
            }
            Parameters.GetBool(@"reverseNormals", out var reverseNormals);

            var trimesh = m_converter.Convert(horn, name, n, m, reverseNormals);

            var geometryContainer = document.Get<IGeometryContainer>();
            geometryContainer.AddOrReplaceGeometry(trimesh);

            return true;
        }
    }
}
