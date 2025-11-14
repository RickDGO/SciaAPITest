using OpenAPIAndADMDemo.Configuration;
using OpenAPIAndADMDemo.Infrastructure;
using System;

namespace BamSciaAPIBuilder
{
    public class SciaApiSetup: IDisposable
    {
        // Infrastructure components
        public readonly SciaEnvironmentManager _environmentManager;
        public readonly SciaAssemblyResolver _assemblyResolver;

        public SciaApiSetup()
        {
            _environmentManager = new SciaEnvironmentManager(ModelConstants.SciaVersion);
            _assemblyResolver = new SciaAssemblyResolver(_environmentManager.SciaEngineerFullPath);
            _assemblyResolver.Initialize();


            SciaProcessManager.KillOrphanRuns();
            using (SCIA.OpenAPI.Environment env = new SCIA.OpenAPI.Environment(
                _environmentManager.SciaEngineerFullPath,
                _environmentManager.AppLogPath,
                ModelConstants.ApplicationVersion
            ))
            {
                Console.WriteLine("SCIA OpenAPI Environment initialized.");
            }
        }

        public void Dispose()
        {
            _assemblyResolver?.Cleanup();
        }
    }
}
