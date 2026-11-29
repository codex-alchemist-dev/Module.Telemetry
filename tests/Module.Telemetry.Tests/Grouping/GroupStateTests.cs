using Cdax.Telemetry.Grouping;

namespace Cdax.Telemetry.Tests.Grouping;

public class GroupStateTests
{
    private static readonly DateTimeOffset _now = new(2026, 11, 29, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Create_starts_open_with_one_seen_version_and_no_issue()
    {
        var state = GroupState.Create("fp1:abc", "0.1.0", _now);

        Assert.Equal(GroupStatus.Open, state.Status);
        Assert.Null(state.IssueNumber);
        Assert.False(state.IssueClosed);
        Assert.Equal("0.1.0", state.FirstSeenVersion);
        Assert.Equal("0.1.0", state.LastSeenVersion);
        Assert.Equal(_now, state.FirstSeenAt);
    }

    [Fact]
    public void WithIssueNumber_records_the_number_and_clears_a_closed_flag()
    {
        var closed = GroupState.Create("fp1:abc", "0.1.0", _now).WithIssueClosed(null);

        var filed = closed.WithIssueNumber(42);

        Assert.Equal(42, filed.IssueNumber);
        Assert.False(filed.IssueClosed);
    }

    [Fact]
    public void WithIssueClosed_keeps_the_fixed_version_and_rejects_a_bad_one()
    {
        var state = GroupState.Create("fp1:abc", "0.1.0", _now).WithIssueNumber(7);

        var closed = state.WithIssueClosed("0.2.0");

        Assert.True(closed.IssueClosed);
        Assert.Equal("0.2.0", closed.FixedInVersion);
        Assert.Throws<FormatException>(() => state.WithIssueClosed("not-a-version"));
    }

    [Fact]
    public void WithIssueDeleted_clears_the_issue_so_the_next_occurrence_files_again()
    {
        var deleted = GroupState.Create("fp1:abc", "0.1.0", _now)
            .WithIssueNumber(7)
            .WithIssueClosed("0.2.0")
            .WithIssueDeleted();

        Assert.Null(deleted.IssueNumber);
        Assert.False(deleted.IssueClosed);
        Assert.Null(deleted.FixedInVersion);
    }

    [Theory]
    [InlineData(0, 20, true)]
    [InlineData(19, 20, true)]
    [InlineData(20, 20, false)]
    [InlineData(25, 20, false)]
    public void Filing_policy_has_budget_only_below_the_daily_limit(int filedToday, int limit, bool expected)
    {
        Assert.Equal(expected, new FilingPolicy(limit, filedToday).HasBudget);
    }
}
