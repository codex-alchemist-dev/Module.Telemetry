using Cdax.Telemetry.Capture;

namespace Cdax.Telemetry.Tests.Capture;

public class RuntimeClientInfoProviderTests
{
    [Fact]
    public void Modules_are_sorted_by_name_then_version_whatever_the_caller_order()
    {
        var provider = new RuntimeClientInfoProvider("1.0.0",
        [
            new ModuleInfo("Zeta", "1.0.0"),
            new ModuleInfo("Alpha", "2.0.0"),
            new ModuleInfo("Alpha", "1.0.0"),
        ]);

        var modules = provider.Current().Modules;

        Assert.Equal(["Alpha 1.0.0", "Alpha 2.0.0", "Zeta 1.0.0"], modules.Select(m => m.Name + " " + m.Version));
    }

    [Fact]
    public void Current_reports_the_app_version_and_runtime_device_fields()
    {
        var info = new RuntimeClientInfoProvider("0.1.0", []).Current();

        Assert.Equal("0.1.0", info.AppVersion);
        Assert.False(string.IsNullOrWhiteSpace(info.Device.OsDescription));
        Assert.StartsWith(".NET", info.Device.RuntimeDescription, StringComparison.Ordinal);
        Assert.Equal(info.Device.Architecture, info.Device.Architecture.ToLowerInvariant());
    }

    [Fact]
    public void Empty_app_version_is_rejected()
    {
        Assert.Throws<ArgumentException>(() => new RuntimeClientInfoProvider(string.Empty, []));
    }
}
