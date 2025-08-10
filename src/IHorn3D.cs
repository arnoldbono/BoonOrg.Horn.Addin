// (c) 2025 Roland Boon

using BoonOrg.Geometry;

using BoonOrg.Identification;

namespace BoonOrg.Horn.Addin
{
    public interface IHorn3D : IIdentifiable
    {
        IPoint Origin { get; set; }

        double Height { get; set; }

        double RadiusMouth { get; set; }

        double RadiusExhaust { get; set; }

        double AngleMouth { get; set; }

        double AngleExhaust { get; set; }
    }
}
