using Cdax.Telemetry.Capture;
using Cdax.Telemetry.Consent;
using Cdax.Telemetry.Fingerprinting;
using Cdax.Telemetry.Grouping;
using Cdax.Telemetry.Redaction;

namespace Cdax.Telemetry.Tests;

// These tests run the same calls as the examples in README.md, so the README cannot drift from working code.
public class UsageExampleTests
{
    private static readonly DateTimeOffset _now = new(2026, 11, 29, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Redact_a_field_before_it_leaves_the_device()
    {
        var redactor = new Redactor(["hunter2-secret"]);

        var result = redactor.Redact(RedactionClass.FreeText, "token hunter2-secret opened C:\\Users\\alice\\notes.txt");

        Assert.DoesNotContain("hunter2-secret", result.Text, StringComparison.Ordinal);
        Assert.DoesNotContain("alice", result.Text, StringComparison.Ordinal);
    }

    [Fact]
    public void Capture_a_crash_record_with_the_app_version_and_device_info()
    {
        var clientInfo = new RuntimeClientInfoProvider("0.1.0", [new ModuleInfo("Module.Telemetry", "0.1.0")]);
        var capture = new ClientCapture(new Redactor(), clientInfo);

        var record = capture.Capture(new InvalidOperationException("save failed"), "E42", [], _now);

        Assert.Contains("InvalidOperationException", record.ExceptionType, StringComparison.Ordinal);
        Assert.Equal("E42", record.ErrorCode);
    }

    [Fact]
    public void Keep_the_most_recent_log_lines_in_a_ring_buffer()
    {
        var buffer = new RingBuffer<string>(2);

        buffer.Add("first");
        buffer.Add("second");
        buffer.Add("third");

        Assert.Equal(["second", "third"], buffer.Snapshot());
        Assert.Equal(1, buffer.DroppedCount);
    }

    [Fact]
    public void Compute_a_stable_fingerprint_for_grouping()
    {
        var input = new FingerprintInput("E42", "System.InvalidOperationException",
            [new FingerprintFrame("App", "App.Service", "Run", App: true)], null);

        var fingerprint = Fingerprint.Compute(input);

        Assert.StartsWith("fp1:", fingerprint, StringComparison.Ordinal);
        Assert.Equal(fingerprint, Fingerprint.Compute(input));
    }

    [Fact]
    public void Group_an_occurrence_and_file_an_issue_when_the_budget_allows()
    {
        var occurrence = new Occurrence(
            new FingerprintInput("E42", "System.InvalidOperationException",
                [new FingerprintFrame("App", "App.Service", "Run", App: true)], null),
            "0.1.0", "desktop", "windows", null);

        var update = GroupTransition.Apply(null, occurrence, new FilingPolicy(IssuesPerDay: 20, IssuesFiledToday: 0), _now);

        Assert.Contains(update.Actions, action => action is FileIssue);
        Assert.Equal(1, update.State.OccurrenceCount);
    }

    [Fact]
    public void Validate_a_consent_change_and_see_which_keys_need_owner_approval()
    {
        var proposed = ConsentSettings.Default with { Mode = ConsentMode.Auto };

        var result = ConsentSettingsValidator.Validate(proposed, ConsentSettings.Default);

        Assert.True(result.IsValid);
        Assert.Contains(ConsentSettingKeys.Mode, result.RequiresOwnerApproval);
    }

    [Fact]
    public void Ask_mode_keeps_a_report_queued_and_prompts_the_person()
    {
        var action = ConsentDecision.Decide(ConsentSettings.Default, crashReportExists: true);

        Assert.Equal(ConsentAction.PromptPerson, action);
    }
}
