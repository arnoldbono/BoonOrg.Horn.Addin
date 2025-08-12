// (c) 2025 Roland Boon

using System;
using BoonOrg.Commands;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;
using BoonOrg.Geometry;
using BoonOrg.Identification;
using BoonOrg.Storage;

namespace BoonOrg.Horn.Addin
{
    internal sealed class OperationTranslateTrimesh : Operation, IExecuteWithCommandExecuter
    {
        private readonly IRotatorAndTranslator m_rotatorAndTranslator;
        private readonly IDocumentServer m_documentServer;

        public OperationTranslateTrimesh(IParameterCollection parameters,
            IRotatorAndTranslator rotatorAndTranslator,
            IDocumentServer documentServer) : base(parameters)
        {
            m_rotatorAndTranslator = rotatorAndTranslator;
            m_documentServer = documentServer;
        }

        public bool Execute(ICommandExecuter commandExecuter)
        {
            var document = m_documentServer.Document;
            var container = document.Get<IIdentifiableContainer>();

            // Mandatory parameters
            if (!Parameters.GetString(@"trimesh", out var trimeshName) ||
                !Parameters.Get(@"translation", container, out IVector translation))
            {
                return false;
            }

            var geometryContainer = document.Get<IGeometryContainer>();
            if (geometryContainer?.Get(trimeshName) is not ITrimesh trimesh)
            {
                return false;
            }

            Parameters.Get(@"length", container, out double length);

            if (length != 0.0)
            {
                translation.Normalize();
                translation.Scale(length);
            }

            m_rotatorAndTranslator.Translate(trimesh, translation);

            return true;
        }
    }
}
