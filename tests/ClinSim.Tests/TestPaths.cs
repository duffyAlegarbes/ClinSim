namespace ClinSim.Tests;

internal static class TestPaths
{
    /// <summary>The app's wwwroot, found by walking up from the test output to ClinSim.csproj.</summary>
    public static string Wwwroot
    {
        get
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "ClinSim.csproj")))
                dir = dir.Parent;
            Assert.NotNull(dir);
            return Path.Combine(dir!.FullName, "wwwroot");
        }
    }
}
