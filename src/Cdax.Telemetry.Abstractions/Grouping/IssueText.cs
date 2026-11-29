namespace Cdax.Telemetry.Grouping;

/// <summary>The title and body of a crash issue.</summary>
/// <param name="Title">The issue title.</param>
/// <param name="Body">The issue body in Markdown.</param>
public sealed record IssueText(string Title, string Body);
