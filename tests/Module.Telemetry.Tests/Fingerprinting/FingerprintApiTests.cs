using System.Text.RegularExpressions;
using Cdax.Telemetry.Fingerprinting;

namespace Cdax.Telemetry.Tests.Fingerprinting;

public class FingerprintApiTests
{
    private static readonly Regex _format = new("^fp1:[0-9a-f]{32}$", RegexOptions.CultureInvariant);

    private static FingerprintFrame Frame(string module, string type, string method, bool app = true) =>
        new(module, type, method, app);

    [Fact]
    public void Compute_returns_prefix_and_32_lowercase_hex_characters()
    {
        var input = new FingerprintInput("E42", "System.InvalidOperationException", [Frame("App", "App.Service", "Run")], null);

        Assert.Matches(_format, Fingerprint.Compute(input));
    }

    [Fact]
    public void Same_input_gives_the_same_fingerprint_every_time()
    {
        var input = new FingerprintInput("E42", "T", [Frame("App", "App.Service", "Run")], null);

        Assert.Equal(Fingerprint.Compute(input), Fingerprint.Compute(input));
    }

    [Fact]
    public void Message_is_ignored_when_an_error_code_is_present()
    {
        var first = new FingerprintInput("E42", "T", [Frame("App", "App.Service", "Run")], "order 17 failed");
        var second = new FingerprintInput("E42", "T", [Frame("App", "App.Service", "Run")], "order 99 failed");

        Assert.Equal(Fingerprint.Compute(first), Fingerprint.Compute(second));
    }

    [Fact]
    public void Without_an_error_code_the_numbers_guids_and_paths_in_the_message_do_not_split_the_group()
    {
        var first = new FingerprintInput(null, "T", [Frame("App", "App.Service", "Run")],
            "Failed for 17 at C:\\Users\\alice\\data.db id 3f2504e0-4f89-11d3-9a0c-0305e82c3301");
        var second = new FingerprintInput(null, "T", [Frame("App", "App.Service", "Run")],
            "Failed for 99 at C:\\Users\\bob\\other.db id 9b1deb4d-3b7d-4bad-9bdd-2b0d7b3dcb6d");

        Assert.Equal(Fingerprint.Compute(first), Fingerprint.Compute(second));
    }

    [Fact]
    public void Only_the_first_line_of_the_message_is_hashed()
    {
        var one = new FingerprintInput(null, "T", [Frame("App", "App.Service", "Run")], "boom\nstack detail A");
        var two = new FingerprintInput(null, "T", [Frame("App", "App.Service", "Run")], "boom\nstack detail B");

        Assert.Equal(Fingerprint.Compute(one), Fingerprint.Compute(two));
    }

    [Fact]
    public void Only_app_frames_are_used_when_present()
    {
        var withLibrary = new FingerprintInput("E1", "T",
            [Frame("App", "App.Service", "Run"), Frame("System", "System.Net.Http", "Send", app: false)], null);
        var withoutLibrary = new FingerprintInput("E1", "T", [Frame("App", "App.Service", "Run")], null);

        Assert.Equal(Fingerprint.Compute(withLibrary), Fingerprint.Compute(withoutLibrary));
    }

    [Fact]
    public void Only_the_first_five_app_frames_count()
    {
        var six = Enumerable.Range(1, 6).Select(i => Frame("App", "App.S" + i, "M")).ToArray();
        var five = six.Take(5).ToArray();

        Assert.Equal(
            Fingerprint.Compute(new FingerprintInput("E", "T", six, null)),
            Fingerprint.Compute(new FingerprintInput("E", "T", five, null)));
    }

    [Fact]
    public void Compiler_generated_names_map_to_source_names()
    {
        Assert.Equal("Save", Fingerprint.NormaliseMethod("<Save>d__4.MoveNext"));
        Assert.Equal("Helper", Fingerprint.NormaliseMethod("<Outer>g__Helper|2_0"));
        Assert.Equal("Owner.lambda", Fingerprint.NormaliseMethod("<Owner>b__3_1"));
        Assert.Equal("List", Fingerprint.NormaliseType("List`1"));
    }

    [Fact]
    public void Canonical_input_starts_with_the_prefix_and_ends_each_line()
    {
        var canonical = Fingerprint.CanonicalInput(new FingerprintInput("E42", "T", [Frame("App", "App.Service", "Run")], null));

        Assert.StartsWith(Fingerprint.Prefix + "\n", canonical, StringComparison.Ordinal);
        Assert.EndsWith("\n", canonical, StringComparison.Ordinal);
        Assert.Contains("App|App.Service|Run\n", canonical, StringComparison.Ordinal);
    }
}
