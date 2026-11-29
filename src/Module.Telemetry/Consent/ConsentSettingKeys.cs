namespace Cdax.Telemetry.Consent;

/// <summary>
/// Registry keys for the generic crash-report settings. The registry is owned by the host and is not part of this
/// package; these names are what it stores. Product-specific keys (for example a diagnosis feature) belong to the product.
/// </summary>
public static class ConsentSettingKeys
{
    /// <summary>Crash-report consent mode: off, ask or auto. Off is the floor.</summary>
    public const string Mode = "cdax.telemetry.mode";
    /// <summary>Whether a screenshot may accompany a crash report.</summary>
    public const string Screenshot = "cdax.telemetry.screenshot";
    /// <summary>Extra redaction patterns the operator adds to the built-in rule set.</summary>
    public const string RedactionExtraPatterns = "cdax.telemetry.redaction_extra_patterns";
    /// <summary>How many recent log lines a crash report may include.</summary>
    public const string LogLines = "cdax.telemetry.log_lines";
    /// <summary>Days a crash report is kept before it is deleted.</summary>
    public const string RetentionDays = "cdax.telemetry.retention_days";
    /// <summary>Days a screenshot is kept before it is deleted.</summary>
    public const string ScreenshotRetentionDays = "cdax.telemetry.screenshot_retention_days";
    /// <summary>Days an unsent crash report may wait in the local queue.</summary>
    public const string LocalQueueDays = "cdax.telemetry.local_queue_days";
    /// <summary>Repository that receives filed issues, in owner/name form.</summary>
    public const string IssueRepo = "cdax.telemetry.issue_repo";
    /// <summary>Upper bound on issues filed per day.</summary>
    public const string IssuesPerDay = "cdax.telemetry.issues_per_day";

    /// <summary>Every key in this model, in declaration order.</summary>
    public static IReadOnlyList<string> All { get; } =
    [
        Mode,
        Screenshot,
        RedactionExtraPatterns,
        LogLines,
        RetentionDays,
        ScreenshotRetentionDays,
        LocalQueueDays,
        IssueRepo,
        IssuesPerDay,
    ];
}
