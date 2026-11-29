namespace Cdax.Telemetry.Consent;

/// <summary>
/// Registry keys for the crash-report settings (doc 43 section 7.3). The registry itself is owned by doc 03 and is
/// not part of this package; these names are what it stores.
/// </summary>
public static class ConsentSettingKeys
{
    /// <summary>Crash-report consent mode: off, ask or auto. Off is the floor.</summary>
    public const string Mode = "telemetry.crash.mode";
    /// <summary>Whether a screenshot may accompany a crash report.</summary>
    public const string Screenshot = "telemetry.crash.screenshot";
    /// <summary>Extra redaction patterns the operator adds to the built-in rule set.</summary>
    public const string RedactionExtraPatterns = "telemetry.crash.redaction_extra_patterns";
    /// <summary>How many recent log lines a crash report may include.</summary>
    public const string LogLines = "telemetry.crash.log_lines";
    /// <summary>Days a crash report is kept before it is deleted.</summary>
    public const string RetentionDays = "telemetry.crash.retention_days";
    /// <summary>Days a screenshot is kept before it is deleted.</summary>
    public const string ScreenshotRetentionDays = "telemetry.crash.screenshot_retention_days";
    /// <summary>Days an unsent crash report may wait in the local queue.</summary>
    public const string LocalQueueDays = "telemetry.crash.local_queue_days";
    /// <summary>Repository that receives filed issues, in owner/name form.</summary>
    public const string IssueRepo = "telemetry.crash.issue_repo";
    /// <summary>Upper bound on issues filed per day.</summary>
    public const string IssuesPerDay = "telemetry.crash.issues_per_day";
    /// <summary>Whether an automatic diagnosis is produced for a crash report.</summary>
    public const string Diagnosis = "telemetry.crash.diagnosis";
    /// <summary>Model used to produce a diagnosis, when diagnosis is enabled.</summary>
    public const string DiagnosisModel = "telemetry.crash.diagnosis_model";
    /// <summary>Whether the diagnosis is posted to the filed issue.</summary>
    public const string IssueDiagnosisPost = "telemetry.crash.issue_diagnosis_post";
    /// <summary>Whether diagnosis runs on a local NPU when one is available.</summary>
    public const string NpuDiagnosis = "telemetry.crash.npu_diagnosis";

    /// <summary>Every key in this model, in the order of doc 43 section 7.3.</summary>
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
        Diagnosis,
        DiagnosisModel,
        IssueDiagnosisPost,
        NpuDiagnosis,
    ];
}
