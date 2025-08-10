// (c) 2023 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Geometry;

namespace BoonOrg.Horn.Addin
{
    internal sealed class Horn3D : IHorn3D
    {
        private readonly IIdentity m_identity;

        public IPoint Origin { get; set; }

        public double Height { get; set; } = 1.0;

        public double RadiusMouth { get; set; } = 0.1;

        public double RadiusExhaust { get; set; } = 0.0;

        public double AngleMouth { get; set; } = 1.0;

        public double AngleExhaust { get; set; } = 0.0;

        public IIdentity Identification => m_identity;

        public Horn3D(IIdentity identity, IPoint origin)
        {
            m_identity = identity;
            Origin = origin;
        }
    }
}
