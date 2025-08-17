// (c) 2025 Roland Boon

using BoonOrg.Functions;
using BoonOrg.Registrations;

namespace BoonOrg.Horn.Addin
{
    public class ModuleRegistration : IModuleRegistration
    {
        public string Application => @"BoonOrg.Horn";

        public string[] ModuleDependencies =>
            [
                @"BoonOrg.Core",
                @"BoonOrg.Bfcs",
            ];

        public string Module => Application;

        public void Register(ITypeRegistrar registrar)
        {
            registrar.RegisterType<Horn3D, IHorn3D>();
            registrar.RegisterType<HornToTrimeshConverter, IHornToTrimeshConverter>();
            registrar.RegisterType<OperationAddHorn>();
            registrar.RegisterType<OperationHornToTrimesh>();
            registrar.RegisterType<OperationRotateTrimesh>();
            registrar.RegisterType<OperationTranslateTrimesh>();
            registrar.RegisterType<OperationCopyTrimesh>();
            registrar.RegisterType<OperationSetTrimeshMaterial>();
        }

        public void PostRegistration(IResolver resolver)
        {
            var registrar = resolver.Resolve<IFunctionCallRegistrar>();
            registrar.Add<OperationAddHorn>(@"AddHorn");
            registrar.Add<OperationHornToTrimesh>(@"HornToTrimesh");
            registrar.Add<OperationRotateTrimesh>(@"RotateTrimesh");
            registrar.Add<OperationTranslateTrimesh>(@"TranslateTrimesh");
            registrar.Add<OperationCopyTrimesh>(@"CopyTrimesh");
            registrar.Add<OperationSetTrimeshMaterial>(@"SetTrimeshMaterial");
        }
    }
}
