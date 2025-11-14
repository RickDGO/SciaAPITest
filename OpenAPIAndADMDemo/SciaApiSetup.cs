using OpenAPIAndADMDemo.Configuration;
using OpenAPIAndADMDemo.Infrastructure;
using System;

namespace BamSciaAPIBuilder
{
    public class SciaApiSetup : IDisposable
    {
        // Infrastructure components
        private static SciaEnvironmentManager _environmentManager;
        private static SciaAssemblyResolver _assemblyResolver;
        public readonly SCIA.OpenAPI.Environment _environment; // Fixed type to SCIA.OpenAPI.Environment

        public SciaApiSetup()
        {
            _environmentManager = new SciaEnvironmentManager(ModelConstants.SciaVersion);
            _assemblyResolver = new SciaAssemblyResolver(_environmentManager.SciaEngineerFullPath);
            _assemblyResolver.Initialize();
            // Clean up any orphan processes
            SciaProcessManager.KillOrphanRuns();

            // Clean up temp directory
            _environmentManager.DeleteTemp();
            _environment = new SCIA.OpenAPI.Environment( // Fixed initialization to match corrected type
                _environmentManager.SciaEngineerFullPath,
                _environmentManager.AppLogPath,
                ModelConstants.ApplicationVersion
            );
        }

        public void Dispose()
        {
            _assemblyResolver?.Cleanup();
            _environment?.Dispose();
        }
    }
}
