// (c) 2025 Roland Boon

using System;

using BoonOrg.Identification;
using BoonOrg.Geometry;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

namespace BoonOrg.Horn.Addin
{
    internal sealed class OperationAddHorn : Operation
    {
        private readonly Func<IHorn3D> m_hornFunc;

        public OperationAddHorn(IParameterCollection parameters,
            Func<IHorn3D> hornFunc) : base(parameters)
        {
            m_hornFunc = hornFunc;
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.GetString(@"name", out string name) ||
                !Parameters.Get(@"radius1", container, out double radius1) ||
                !Parameters.Get(@"radius2", container, out double radius2) ||
                !Parameters.Get(@"center", container, out IPoint center))
            {
                return false;
            }

            // Find optional parameters.
            double height = 1.0;
            double angle1 = 0.0;
            double angle2 = 0.0;

            if (!GetOptionalParameter(@"height", container, ref height) ||
                !GetOptionalParameter(@"angle1", container, ref angle1) ||
                !GetOptionalParameter(@"angle2", container, ref angle2))
            {
                return false;
            }

            var horn = container.FindByName<IHorn3D>(name);
            if (horn != null)
            {
                container.Remove(horn);
            }

            horn = m_hornFunc();
            horn.Identification.Rename(name);
            horn.Origin = center;
            horn.Height = height;
            horn.RadiusMouth = radius1;
            horn.RadiusExhaust = radius2;
            horn.AngleMouth = angle1;
            horn.AngleExhaust = angle2;

            container.Add(horn);
            return true;
        }

        private bool GetOptionalParameter(string parameterName, IIdentifiableContainer container, ref double value)
        {
            IParameter parameter = Parameters.GetParameter(parameterName);
            return parameter == null || Parameters.Get(parameter, container, out value);
        }
    }
}
