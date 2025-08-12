// (c) 2025 Roland Boon

using BoonOrg.Geometry;

namespace BoonOrg.Horn.Addin
{
    public interface IHornToTrimeshConverter
    {
        ITrimesh Convert(IHorn3D horn, string name, int n, int m, bool reverseNormals);
    }
}