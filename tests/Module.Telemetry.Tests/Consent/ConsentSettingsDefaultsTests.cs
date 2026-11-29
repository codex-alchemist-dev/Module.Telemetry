using Cdax.Telemetry.Consent;

namespace Cdax.Telemetry.Tests.Consent;

public class ConsentSettingsDefaultsTests
{
    [Fact]
    public void Shipped_defaults_are_the_safest_documented_values()
    {
        var settings = ConsentSettings.Default;

        Assert.Equal(ConsentMode.Ask, settings.Mode);
        Assert.Equal(ScreenshotMode.Off, settings.Screenshot);
        Assert.Empty(settings.RedactionExtraPatterns);
        Assert.Equal(string.Empty, settings.IssueRepo);
        Assert.Equal(20, settings.IssuesPerDay);
    }

    [Fact]
    public void Every_key_is_in_the_cdax_telemetry_namespace_and_unique()
    {
        var keys = ConsentSettingKeys.All;

        Assert.All(keys, key => Assert.StartsWith("cdax.telemetry.", key, StringComparison.Ordinal));
        Assert.Equal(keys.Count, keys.Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public void Validating_the_defaults_against_themselves_passes_with_no_approvals()
    {
        var result = ConsentSettingsValidator.Validate(ConsentSettings.Default, null);

        Assert.True(result.IsValid);
        Assert.Empty(result.RequiresOwnerApproval);
    }
}
