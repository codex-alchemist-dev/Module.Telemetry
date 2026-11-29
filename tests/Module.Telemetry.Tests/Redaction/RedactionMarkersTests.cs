using Cdax.Telemetry.Redaction;

namespace Cdax.Telemetry.Tests.Redaction;

public class RedactionMarkersTests
{
    [Fact]
    public void Truncated_marker_carries_the_dropped_count()
    {
        Assert.Equal("<truncated:17>", RedactionMarkers.Truncated(17));
    }

    [Fact]
    public void Redaction_counts_none_is_all_zero()
    {
        var none = RedactionCounts.None;

        Assert.Equal(0, none.Pattern + none.Exact + none.Structural + none.Truncated);
    }
}
