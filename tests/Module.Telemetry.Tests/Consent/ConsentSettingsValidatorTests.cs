using Cdax.Telemetry.Consent;

namespace Cdax.Telemetry.Tests.Consent;

public class ConsentSettingsValidatorTests
{
    private static ConsentValidationResult Validate(ConsentSettings proposed, ConsentSettings? current = null) =>
        ConsentSettingsValidator.Validate(proposed, current);

    [Fact]
    public void Auto_with_screenshot_ask_is_refused()
    {
        var result = Validate(ConsentSettings.Default with { Mode = ConsentMode.Auto, Screenshot = ScreenshotMode.Ask });

        Assert.False(result.IsValid);
        Assert.Contains(result.Problems, p => p.Contains("no person is present", StringComparison.Ordinal));
    }

    [Fact]
    public void Auto_with_screenshot_allowed_or_off_is_not_refused_by_that_rule()
    {
        var allowed = Validate(ConsentSettings.Default with { Mode = ConsentMode.Auto, Screenshot = ScreenshotMode.Allowed }, current: ConsentSettings.Default with { Mode = ConsentMode.Auto });
        var off = Validate(ConsentSettings.Default with { Mode = ConsentMode.Auto, Screenshot = ScreenshotMode.Off }, current: ConsentSettings.Default with { Mode = ConsentMode.Auto });

        Assert.True(allowed.IsValid);
        Assert.True(off.IsValid);
    }

    [Fact]
    public void Issue_repo_with_mode_off_is_refused()
    {
        var result = Validate(ConsentSettings.Default with { Mode = ConsentMode.Off, IssueRepo = "owner/name" });

        Assert.False(result.IsValid);
        Assert.Contains(result.Problems, p => p.Contains("must be empty when", StringComparison.Ordinal));
    }

    [Fact]
    public void Issue_repo_with_mode_ask_or_auto_is_allowed()
    {
        var ask = Validate(ConsentSettings.Default with { IssueRepo = "owner/name" }, current: ConsentSettings.Default);
        var auto = Validate(ConsentSettings.Default with { Mode = ConsentMode.Auto, IssueRepo = "owner/name" }, current: ConsentSettings.Default);

        Assert.True(ask.IsValid);
        Assert.True(auto.IsValid);
    }

    [Theory]
    [InlineData("owner")]
    [InlineData("owner/name/extra")]
    [InlineData("/name")]
    [InlineData("owner/")]
    [InlineData("own er/name")]
    [InlineData("owner/name ")]
    public void Malformed_issue_repo_is_refused(string repo)
    {
        var result = Validate(ConsentSettings.Default with { IssueRepo = repo });

        Assert.False(result.IsValid);
        Assert.Contains(result.Problems, p => p.StartsWith(ConsentSettingKeys.IssueRepo, StringComparison.Ordinal));
    }

    [Fact]
    public void Issue_repo_part_longer_than_100_is_refused()
    {
        var longName = new string('a', 101);

        var result = Validate(ConsentSettings.Default with { IssueRepo = $"owner/{longName}" });

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Issue_repo_part_of_100_characters_is_accepted()
    {
        var name = new string('a', 100);

        var result = Validate(ConsentSettings.Default with { IssueRepo = $"owner/{name}" }, current: ConsentSettings.Default);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Screenshot_retention_above_retention_is_refused()
    {
        var result = Validate(ConsentSettings.Default with { RetentionDays = 20, ScreenshotRetentionDays = 30 });

        Assert.False(result.IsValid);
        Assert.Contains(result.Problems, p => p.StartsWith(ConsentSettingKeys.ScreenshotRetentionDays, StringComparison.Ordinal));
    }

    [Fact]
    public void Screenshot_retention_equal_to_retention_is_accepted()
    {
        var result = Validate(ConsentSettings.Default with { RetentionDays = 30, ScreenshotRetentionDays = 30 });

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(ConsentSettingKeys.LogLines, 0, true)]
    [InlineData(ConsentSettingKeys.LogLines, 500, true)]
    [InlineData(ConsentSettingKeys.LogLines, -1, false)]
    [InlineData(ConsentSettingKeys.LogLines, 501, false)]
    [InlineData(ConsentSettingKeys.RetentionDays, 1, true)]
    [InlineData(ConsentSettingKeys.RetentionDays, 0, false)]
    [InlineData(ConsentSettingKeys.RetentionDays, 365, true)]
    [InlineData(ConsentSettingKeys.RetentionDays, 366, false)]
    [InlineData(ConsentSettingKeys.ScreenshotRetentionDays, 90, true)]
    [InlineData(ConsentSettingKeys.ScreenshotRetentionDays, 91, false)]
    [InlineData(ConsentSettingKeys.LocalQueueDays, 1, true)]
    [InlineData(ConsentSettingKeys.LocalQueueDays, 30, true)]
    [InlineData(ConsentSettingKeys.LocalQueueDays, 31, false)]
    [InlineData(ConsentSettingKeys.IssuesPerDay, 0, true)]
    [InlineData(ConsentSettingKeys.IssuesPerDay, 200, true)]
    [InlineData(ConsentSettingKeys.IssuesPerDay, 201, false)]
    public void Integer_ranges_are_enforced_at_both_ends(string key, int value, bool valid)
    {
        var proposed = key switch
        {
            ConsentSettingKeys.LogLines => ConsentSettings.Default with { LogLines = value },
            ConsentSettingKeys.RetentionDays => ConsentSettings.Default with { RetentionDays = value, ScreenshotRetentionDays = Math.Min(30, value) },
            ConsentSettingKeys.ScreenshotRetentionDays => ConsentSettings.Default with { RetentionDays = 90, ScreenshotRetentionDays = value },
            ConsentSettingKeys.LocalQueueDays => ConsentSettings.Default with { LocalQueueDays = value },
            ConsentSettingKeys.IssuesPerDay => ConsentSettings.Default with { IssuesPerDay = value },
            _ => throw new InvalidOperationException(key),
        };

        var result = Validate(proposed, current: ConsentSettings.Default);

        Assert.Equal(valid, result.IsValid);
        if (!valid)
        {
            Assert.Contains(result.Problems, p => p.StartsWith(key, StringComparison.Ordinal));
        }
    }

    [Fact]
    public void Undefined_enum_value_is_refused_without_throwing()
    {
        var result = Validate(ConsentSettings.Default with { Mode = (ConsentMode)42 });

        Assert.False(result.IsValid);
        Assert.Contains(result.Problems, p => p.StartsWith(ConsentSettingKeys.Mode, StringComparison.Ordinal));
    }

    [Fact]
    public void Extra_patterns_must_be_a_non_null_list_of_unique_non_blank_entries()
    {
        Assert.False(Validate(ConsentSettings.Default with { RedactionExtraPatterns = null! }).IsValid);
        Assert.False(Validate(ConsentSettings.Default with { RedactionExtraPatterns = [" "] }).IsValid);
        Assert.False(Validate(ConsentSettings.Default with { RedactionExtraPatterns = ["internal-host", "internal-host"] }).IsValid);
        Assert.True(Validate(ConsentSettings.Default with { RedactionExtraPatterns = ["internal-host", "project-codename"] }).IsValid);
    }

    [Fact]
    public void Extra_patterns_never_need_approval()
    {
        var result = Validate(ConsentSettings.Default with { RedactionExtraPatterns = ["internal-host"] }, current: ConsentSettings.Default);

        Assert.True(result.IsValid);
        Assert.Empty(result.RequiresOwnerApproval);
    }

    [Fact]
    public void Every_problem_is_reported_together()
    {
        var proposed = ConsentSettings.Default with
        {
            Mode = ConsentMode.Auto,
            Screenshot = ScreenshotMode.Ask,
            LogLines = 900,
            IssueRepo = "bad repo",
        };

        var result = Validate(proposed, current: ConsentSettings.Default);

        Assert.False(result.IsValid);
        Assert.Equal(3, result.Problems.Count);
    }

    [Fact]
    public void Problems_are_listed_in_check_order_and_none_is_null()
    {
        var result = Validate(ConsentSettings.Default with { LogLines = 900, IssueRepo = "x" });

        Assert.All(result.Problems, p => Assert.False(string.IsNullOrWhiteSpace(p)));
        Assert.StartsWith(ConsentSettingKeys.LogLines, result.Problems[0], StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(ConsentMode.Ask, ConsentMode.Auto, true)]
    [InlineData(ConsentMode.Off, ConsentMode.Auto, true)]
    [InlineData(ConsentMode.Auto, ConsentMode.Auto, false)]
    [InlineData(ConsentMode.Auto, ConsentMode.Ask, false)]
    [InlineData(ConsentMode.Auto, ConsentMode.Off, false)]
    [InlineData(ConsentMode.Ask, ConsentMode.Off, false)]
    public void Mode_approval_is_needed_only_when_moving_into_auto(ConsentMode from, ConsentMode to, bool approval)
    {
        var result = Validate(ConsentSettings.Default with { Mode = to }, current: ConsentSettings.Default with { Mode = from, Screenshot = ScreenshotMode.Off });

        Assert.Equal(approval, result.RequiresOwnerApproval.Contains(ConsentSettingKeys.Mode));
    }

    [Fact]
    public void Approval_is_judged_against_the_current_value_not_the_defaults()
    {
        var current = ConsentSettings.Default with { Mode = ConsentMode.Auto };

        var result = Validate(ConsentSettings.Default with { Mode = ConsentMode.Auto }, current: current);

        Assert.DoesNotContain(ConsentSettingKeys.Mode, result.RequiresOwnerApproval);
    }

    [Fact]
    public void Null_current_is_treated_as_the_defaults()
    {
        var result = Validate(ConsentSettings.Default with { Mode = ConsentMode.Auto }, current: null);

        Assert.Contains(ConsentSettingKeys.Mode, result.RequiresOwnerApproval);
    }

    [Fact]
    public void Screenshot_allowed_needs_approval_only_when_it_changes()
    {
        var entering = Validate(ConsentSettings.Default with { Screenshot = ScreenshotMode.Allowed }, current: ConsentSettings.Default);
        var already = Validate(ConsentSettings.Default with { Screenshot = ScreenshotMode.Allowed }, current: ConsentSettings.Default with { Screenshot = ScreenshotMode.Allowed });
        var leaving = Validate(ConsentSettings.Default with { Screenshot = ScreenshotMode.Ask }, current: ConsentSettings.Default with { Screenshot = ScreenshotMode.Allowed });

        Assert.Contains(ConsentSettingKeys.Screenshot, entering.RequiresOwnerApproval);
        Assert.DoesNotContain(ConsentSettingKeys.Screenshot, already.RequiresOwnerApproval);
        Assert.DoesNotContain(ConsentSettingKeys.Screenshot, leaving.RequiresOwnerApproval);
    }

    [Theory]
    [InlineData(90, 90, false)]
    [InlineData(91, 90, true)]
    [InlineData(120, 100, true)]
    [InlineData(120, 120, false)]
    [InlineData(95, 120, false)]
    public void Retention_above_90_needs_approval_only_when_it_rises(int proposed, int current, bool approval)
    {
        var result = Validate(
            ConsentSettings.Default with { RetentionDays = proposed },
            current: ConsentSettings.Default with { RetentionDays = current });

        Assert.Equal(approval, result.RequiresOwnerApproval.Contains(ConsentSettingKeys.RetentionDays));
    }

    [Theory]
    [InlineData(30, 30, false)]
    [InlineData(31, 30, true)]
    [InlineData(20, 40, false)]
    public void Screenshot_retention_above_30_needs_approval_only_when_it_rises(int proposed, int current, bool approval)
    {
        var result = Validate(
            ConsentSettings.Default with { ScreenshotRetentionDays = proposed, RetentionDays = 90 },
            current: ConsentSettings.Default with { ScreenshotRetentionDays = current, RetentionDays = 90 });

        Assert.Equal(approval, result.RequiresOwnerApproval.Contains(ConsentSettingKeys.ScreenshotRetentionDays));
    }

    [Fact]
    public void Issue_repo_needs_approval_when_set_or_changed_but_not_when_cleared()
    {
        var set = Validate(ConsentSettings.Default with { IssueRepo = "owner/name" }, current: ConsentSettings.Default);
        var changed = Validate(ConsentSettings.Default with { IssueRepo = "owner/other" }, current: ConsentSettings.Default with { IssueRepo = "owner/name" });
        var same = Validate(ConsentSettings.Default with { IssueRepo = "owner/name" }, current: ConsentSettings.Default with { IssueRepo = "owner/name" });
        var cleared = Validate(ConsentSettings.Default with { IssueRepo = string.Empty }, current: ConsentSettings.Default with { IssueRepo = "owner/name" });

        Assert.Contains(ConsentSettingKeys.IssueRepo, set.RequiresOwnerApproval);
        Assert.Contains(ConsentSettingKeys.IssueRepo, changed.RequiresOwnerApproval);
        Assert.DoesNotContain(ConsentSettingKeys.IssueRepo, same.RequiresOwnerApproval);
        Assert.Empty(cleared.RequiresOwnerApproval);
    }
}
