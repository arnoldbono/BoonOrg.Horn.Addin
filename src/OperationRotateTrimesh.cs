// (c) 2025 Roland Boon

using System;
using System.Linq;
using BoonOrg.Commands;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;
using BoonOrg.Geometry;
using BoonOrg.Geometry.Services;
using BoonOrg.Identification;
using BoonOrg.Storage;

namespace BoonOrg.Horn.Addin
{
    internal sealed class OperationRotateTrimesh : Operation, IExecuteWithCommandExecuter
    {
        private readonly IRotatorAndTranslator m_rotatorAndTranslator;
        private readonly ITrimeshPropertyNormalsService m_trimeshPropertyNormalsService;
        private readonly IDocumentServer m_documentServer;

        public OperationRotateTrimesh(IParameterCollection parameters,
            IRotatorAndTranslator rotatorAndTranslator,
            ITrimeshPropertyNormalsService trimeshPropertyNormalsService,
            IDocumentServer documentServer) : base(parameters)
        {
            m_rotatorAndTranslator = rotatorAndTranslator;
            m_trimeshPropertyNormalsService = trimeshPropertyNormalsService;
            m_documentServer = documentServer;
        }

        public bool Execute(ICommandExecuter commandExecuter)
        {
            var document = m_documentServer.Document;
            var container = document.Get<IIdentifiableContainer>();

            // Mandatory parameters
            if (!Parameters.GetString(@"trimesh", out var trimeshName) ||
                !Parameters.Get(@"center", container, out IPoint center))
            {
                return false;
            }

            var geometryContainer = document.Get<IGeometryContainer>();
            if (geometryContainer?.Get(trimeshName) is not ITrimesh trimesh)
            {
                return false;
            }

            Parameters.Get(@"angleX", container, out double angleX);
            Parameters.Get(@"angleY", container, out double angleY);
            Parameters.Get(@"angleZ", container, out double angleZ);

            angleX = Math.PI * angleX / 180.0;
            angleY = Math.PI * angleY / 180.0;
            angleZ = Math.PI * angleZ / 180.0;

            m_rotatorAndTranslator.InverseTranslate(trimesh, center);
            if (trimesh.Normals is null || !trimesh.Normals.Any())
            {
                trimesh.Add(m_trimeshPropertyNormalsService.GetNormals(trimesh));
            }
            if (angleX != 0.0)
            {
                m_rotatorAndTranslator.RotateX(trimesh, Math.Cos(angleX), Math.Sin(angleX));
            }
            if (angleY != 0.0)
            {
                m_rotatorAndTranslator.RotateY(trimesh, Math.Cos(angleY), Math.Sin(angleY));
            }
            if (angleZ != 0.0)
            {
                m_rotatorAndTranslator.RotateZ(trimesh, Math.Cos(angleZ), Math.Sin(angleZ));
            }
            m_rotatorAndTranslator.Translate(trimesh, center);

            return true;
        }
    }
}
