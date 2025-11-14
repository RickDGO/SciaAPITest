using System;

using OpenAPIAndADMDemo.Infrastructure;
using OpenAPIAndADMDemo.Configuration;


namespace OpenAPIAndADMDemo
{
    class ApiSetup
    {
        private static SciaEnvironmentManager _environmentManager;
        private static SciaAssemblyResolver _assemblyResolver;
        private static void InitializeInfrastructure()
        {
            _environmentManager = new SciaEnvironmentManager(ModelConstants.SciaVersion);
            _assemblyResolver = new SciaAssemblyResolver(_environmentManager.SciaEngineerFullPath);
            _assemblyResolver.Initialize();
        }

        public static void Setup()
        {
            InitializeInfrastructure();
            SciaProcessManager.KillOrphanRuns();
            _environmentManager.DeleteTemp();
        }

        public static SCIA.OpenAPI.Environment CreateEnvironment() => new SCIA.OpenAPI.Environment(
            _environmentManager.SciaEngineerFullPath,
            _environmentManager.AppLogPath,
            ModelConstants.ApplicationVersion
        );
    }

    class Program
    {
        static void Main(string[] args)
        {
            Run();
        }
        static void Run()
        {
            ApiSetup.Setup();
            using (var env = ApiSetup.CreateEnvironment())
            {
                Console.WriteLine("Succes");
            }
        }
    }
}
