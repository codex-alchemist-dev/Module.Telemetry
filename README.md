# Module.Telemetry

Crash and telemetry logic for .NET 11: client capture, consent modes and settings, fingerprinting,
issue grouping, and field redaction. Pure logic and contracts only, with no third-party package
dependencies. Providers (transport, GitHub issue filing, storage) are not in this repository; a
consumer supplies them through its own modules.

Namespace `Cdax.Telemetry`, assembly `Cdax.Telemetry`, package `Module.Telemetry`.

## Contents

- `Capture`: ring buffer, client capture record, runtime client info, crash sentinel (unclean-exit detection).
- `Consent`: consent modes (off, ask, auto), settings with defaults, validation, change records.
- `Fingerprinting`: stable fingerprint over the redacted fields (`fp1` form).
- `Grouping`: group status and transitions, release version, issue body text.
- `Redaction`: redaction rule set (v1), exact-value redaction, residual scan markers.

## Build and test

    dotnet build Module.Telemetry.slnx -c Release
    dotnet test tests/Module.Telemetry.Tests/Module.Telemetry.Tests.csproj -c Release
    dotnet format Module.Telemetry.slnx --verify-no-changes

Requires the .NET 11 SDK (pinned in `global.json`). Tests use in-memory fakes only; no database,
network or clock beyond the injected fakes.

## Not included

- Ingestion (validation and mapping of wire crash reports) stays with the consumer that owns the wire types.
- Transport sinks and the GitHub App issue filer stay with the consumer.

## Licence

AGPL-3.0-only. See `LICENSE`.
