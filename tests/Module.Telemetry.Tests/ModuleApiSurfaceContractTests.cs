using System.Reflection;
using Cdax.Telemetry.Grouping;
using Cdax.Testing.ModuleContracts;

namespace Cdax.Telemetry.Tests;

/// <summary>The Cdax.Telemetry.Abstractions public API contract (doc 49 section 8).</summary>
public sealed class CdaxTelemetryAbstractionsApiContract : ModuleApiSurfaceContractTests
{
    protected override Assembly ModuleAssembly => typeof(GroupStatus).Assembly;

    protected override ModuleApiVersion ApiVersion => new(1, 0, 0);

    protected override string SnapshotPath => ModuleContractPaths.ApiSnapshot("Cdax.Telemetry.Abstractions");
}
