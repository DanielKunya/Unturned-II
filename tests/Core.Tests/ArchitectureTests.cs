using System.Reflection;

namespace Core.Tests;

public class ArchitectureTests
{
    [Fact]
    public void Core_does_not_reference_Godot()
    {
        string coreAssemblyPath = Path.Combine(AppContext.BaseDirectory, "Core.dll");
        Assembly core = Assembly.LoadFrom(coreAssemblyPath);
        string[] godotReferences = core
            .GetReferencedAssemblies()
            .Where(reference => reference.Name!.StartsWith("Godot", StringComparison.Ordinal))
            .Select(reference => reference.Name!)
            .ToArray();
        Assert.Empty(godotReferences);
    }
}