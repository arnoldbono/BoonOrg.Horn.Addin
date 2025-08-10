// (c) 2025 Roland Boon

using BoonOrg.Registrations;

namespace BoonOrg.Horn.Addin
{
    public class ModuleRegistration : IModuleRegistration
    {
        public string Application => @"BoonOrg.Horn";

        public string[] ModuleDependencies =>
            [
                @"BoonOrg.Core"
            ];

        public string Module => Application;

        public void Register(ITypeRegistrar registrar)
        {
            // registrar.RegisterType<TrimeshExporter_glTF, ITrimeshExporter>();
        }

        public void PostRegistration(IResolver resolver)
        {
        }
    }
}
