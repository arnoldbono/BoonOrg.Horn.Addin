// (c) 2025 Roland Boon

using System;
using BoonOrg.Commands;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;
using BoonOrg.Geometry;
using BoonOrg.Geometry.Visualization;
using BoonOrg.Identification;
using BoonOrg.Storage;

namespace BoonOrg.Horn.Addin
{
    internal sealed class OperationSetTrimeshMaterial : Operation, IExecuteWithCommandExecuter
    {
        private readonly IDocumentServer m_documentServer;

        public OperationSetTrimeshMaterial(IParameterCollection parameters,
            IDocumentServer documentServer) : base(parameters)
        {
            m_documentServer = documentServer;
        }

        public bool Execute(ICommandExecuter commandExecuter)
        {
            var document = m_documentServer.Document;
            var container = document.Get<IIdentifiableContainer>();

            // Mandatory parameters
            if (!Parameters.GetString(@"trimesh", out var trimeshName) ||
                !Parameters.GetString(@"material", out var materialName))
            {
                return false;
            }


            var geometryContainer = document.Get<IGeometryContainer>();
            if (geometryContainer?.Get(trimeshName) is not ITrimesh trimesh)
            {
                return false;
            }

            var material = container.FindByName<IMaterial>(materialName);
            if (material == null)
            {
                return false;
            }

            trimesh.Material = materialName;
            return true;
        }
    }
}
