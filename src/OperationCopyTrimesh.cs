// (c) 2025 Roland Boon

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BoonOrg.Commands;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;
using BoonOrg.Geometry;
using BoonOrg.Geometry.Logic;
using BoonOrg.Identification;
using BoonOrg.Storage;

namespace BoonOrg.Horn.Addin
{
    internal sealed class OperationCopyTrimesh : Operation, IExecuteWithCommandExecuter
    {
        private readonly IEnumerable<ISurfaceCopy> m_surfaceCopiers;
        private readonly IDocumentServer m_documentServer;

        public OperationCopyTrimesh(IParameterCollection parameters,
            IEnumerable<ISurfaceCopy> surfaceCopiers,
            IDocumentServer documentServer) : base(parameters)
        {
            m_surfaceCopiers = surfaceCopiers;
            m_documentServer = documentServer;
        }

        public bool Execute(ICommandExecuter commandExecuter)
        {
            var document = m_documentServer.Document;
            var container = document.Get<IIdentifiableContainer>();

            // Mandatory parameters
            if (!Parameters.GetString(@"trimesh", out var trimeshName) ||
                !Parameters.GetString(@"copy", out var copyName))
            {
                return false;
            }

            var geometryContainer = document.Get<IGeometryContainer>();
            if (geometryContainer?.Get(trimeshName) is not ITrimesh trimesh)
            {
                return false;
            }

            var surfaceCopy = m_surfaceCopiers.FirstOrDefault(c => c.Supports(trimesh));
            var copiedTrimesh = surfaceCopy.Execute(trimesh, copyName);

            geometryContainer.AddOrReplaceGeometry(copiedTrimesh);
            return true;
        }
    }
}
