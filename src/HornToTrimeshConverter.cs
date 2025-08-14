// (c) 2025 Roland Boon

using System;

using BoonOrg.Geometry;
using BoonOrg.Geometry.Creators;
using BoonOrg.Geometry.Logic;
using Bfcs.MathObjects;

namespace BoonOrg.Horn.Addin
{
    internal sealed class HornToTrimeshConverter : IHornToTrimeshConverter
    {
        private readonly IVectorCreator m_vectorCreator;
        private readonly IPointCreator m_pointCreator;
        private readonly IVectorLogic m_vectorLogic;
        private readonly Func<IBezierCurve> m_bezierCurveFunc;
        private readonly ITrimeshCreator m_trimeshCreator;

        public HornToTrimeshConverter(IVectorCreator vectorCreator,
            IPointCreator pointCreator,
            IVectorLogic vectorLogic,
            Func<IBezierCurve> bezierCurveFunc,
            ITrimeshCreator trimeshCreator)
        {
            m_vectorCreator = vectorCreator;
            m_pointCreator = pointCreator;
            m_vectorLogic = vectorLogic;
            m_trimeshCreator = trimeshCreator;
            m_bezierCurveFunc = bezierCurveFunc;
        }

        public ITrimesh Convert(IHorn3D horn, string name, int n, int m, bool reverseNormals)
        {
            var origin = horn.Origin;

            var angle1 = Math.PI * horn.AngleMouth / 180.0;
            var angle2 = Math.PI * horn.AngleExhaust / 180.0;

            // Create the control points for the Bezier curve.
            // The first point is at the mouth, the last point is at the exhaust.
            // The two middle points are calculated based on the angles and the lengths.
            // The first middle point is offset from the mouth, the second middle point is offset from the exhaust.
            // The offsets are calculated based on the length of the horn and the angles.
            // The length is divided by 3 to create a smooth curve.
            var y = origin.Y;
            var mouth = m_pointCreator.Create(origin.X + horn.RadiusMouth, y, origin.Z);
            var exhaust = m_pointCreator.Create(origin.X + horn.RadiusExhaust, y, origin.Z + horn.Height);
            var length = Math.Sqrt(Math.Pow(horn.Height, 2) + Math.Pow(horn.RadiusExhaust - horn.RadiusMouth, 2));
            var mul = length / 3.0;
            var sp1 = m_pointCreator.Create(mouth.X + mul * Math.Cos(angle1), y, mouth.Z + mul * Math.Sin(angle1));
            var sp2 = m_pointCreator.Create(exhaust.X - mul * Math.Sin(angle2), y, exhaust.Z - mul * Math.Cos(angle2));

            var bezier = m_bezierCurveFunc();
            bezier.SetControlPoint(0, mouth);
            bezier.SetControlPoint(1, sp1);
            bezier.SetControlPoint(2, sp2);
            bezier.SetControlPoint(3, exhaust);

            var rm = horn.RadiusMouth;
            var re = horn.RadiusExhaust;

            var indices = new int[n * m];
            var index = 0;

            for (int i = 0; i < n; ++i)
            {
                double t = (double)i / (n - 1);

                var point = bezier.ComputePoint(t);
                var tangent = bezier.ComputeDerivative(t);
                // The y coordinate of the tangent is zero because the bezier curve is the y = 0 plane.
                var normal = m_vectorCreator.Create(-tangent.Z, 0.0, tangent.X);
                normal.Normalize();

                for (int j = 0; j < m; ++j)
                {
                    double v = 2.0 * Math.PI * (double)j / (m - 1);

                    // Rotate the point and normal around the z-axis.
                    var vertex = m_pointCreator.Create(point.X * Math.Cos(v),
                            point.X * Math.Sin(v), point.Z);
                    var normalAtVertex = m_vectorCreator.Create(normal.X * Math.Cos(v),
                            normal.X * Math.Sin(v), normal.Z);
                    if (reverseNormals)
                    {
                        normalAtVertex.Scale(-1.0); // Reverse the normal direction
                    }

                    // Note that 'vertex' may coincide with an existing vertex. In that case,
                    // AddVertex will return the index of the existing vertex instead of creating a new one.
                    // Collapsed triangles will be handled later, see AddTriangle.
                    indices[index++] = m_trimeshCreator.AddVertex(vertex, normalAtVertex);
                }
            }

            for (int i = 1; i < n; ++i)
            {
                for (int j = 1; j < m; ++j)
                {
                    AddTriangle(
                        indices[(i - 1) * m + (j - 1)],
                        indices[(i - 1) * m + j],
                        indices[i * m + (j - 1)],
                        false);
                    AddTriangle(
                        indices[(i - 1) * m + j],
                        indices[i * m + j],
                        indices[i * m + (j - 1)],
                        false);
                }
            }

            return m_trimeshCreator.Create(name);
        }

        private void AddTriangle(int i1, int i2, int i3, bool reverseNormals)
        {
            if (i1 == i2 || i2 == i3 || i1 == i3)
            {
                return; // Avoid degenerate triangles
            }

            if (reverseNormals)
            {
                m_trimeshCreator.AddTriangle(i1, i2, i3);
            } 
            else
            {
                m_trimeshCreator.AddTriangle(i1, i3, i2);
            }
        }
    }
}
