namespace Cdax.Telemetry.Consent;

/// <summary>
/// The generic crash-report settings for one installation, with the documented defaults. Plain data: the
/// validator checks combinations and the decision function reads the mode.
/// </summary>
/// <remarks>
/// The floors (redaction always on, no undeclared panes in screenshots, no screenshots to GitHub, and the rest) have
/// no fields here on purpose, so no setting can loosen them.
/// </remarks>
public sealed record ConsentSettings
{
    /// <summary>The installation mode. Default <see cref="ConsentMode.Ask"/>.</summary>
    public ConsentMode Mode { get; init; } = ConsentMode.Ask;

    /// <summary>Screenshot attachment. Default <see cref="ScreenshotMode.Off"/>.</summary>
    public ScreenshotMode Screenshot { get; init; } = ScreenshotMode.Off;

    /// <summary>Extra redaction patterns, added to the built-in rules. Default empty.</summary>
    public IReadOnlyList<string> RedactionExtraPatterns { get; init; } = [];

    /// <summary>Log lines included per report, 0 to 500. Default 200.</summary>
    public int LogLines { get; init; } = 200;

    /// <summary>Days a report is kept on the server, 1 to 365. Default 90.</summary>
    public int RetentionDays { get; init; } = 90;

    /// <summary>Days a screenshot is kept, 1 to 90 and at most <see cref="RetentionDays"/>. Default 30.</summary>
    public int ScreenshotRetentionDays { get; init; } = 30;

    /// <summary>Days an unsent report stays in the local queue, 1 to 30. Default 14.</summary>
    public int LocalQueueDays { get; init; } = 14;

    /// <summary>The GitHub repository for filed issues, as <c>owner/name</c>. Empty means filing is off. Default empty.</summary>
    public string IssueRepo { get; init; } = string.Empty;

    /// <summary>Issues filed per day, 0 to 200. Default 20.</summary>
    public int IssuesPerDay { get; init; } = 20;

    /// <summary>The shipped defaults.</summary>
    public static ConsentSettings Default { get; } = new();
}
