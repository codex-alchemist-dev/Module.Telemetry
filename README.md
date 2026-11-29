# Module.Telemetry

Crash and telemetry logic for .NET: client capture, consent modes and settings, fingerprinting,
issue grouping, and field redaction. Pure logic and contracts only, with no third-party package
dependencies. Providers (transport, GitHub issue filing, storage) are not in this repository; a
consumer supplies them through its own modules.

Namespace `Cdax.Telemetry`, assembly `Cdax.Telemetry`, package `Module.Telemetry`.
Targets net10.0 (LTS) and net11.0 (stable); net12.0 is an advisory preview build behind `IncludeNet12`.

## Contents

- `Capture`: ring buffer, client capture record, runtime client info, crash sentinel (unclean-exit detection).
- `Consent`: consent modes (off, ask, auto), settings with defaults, validation, change records.
- `Fingerprinting`: stable fingerprint over the redacted fields (`fp1` form).
- `Grouping`: group status and transitions, release version, issue body text.
- `Redaction`: redaction rule set (v1), exact-value redaction, residual scan markers.

## Usage

Each example below is also a test in `tests/Module.Telemetry.Tests/UsageExampleTests.cs`, so it compiles and runs.

### Redact a field before it leaves the device

```csharp
using Cdax.Telemetry.Redaction;

var redactor = new Redactor(exactValues: ["hunter2-secret"]);
RedactionResult result = redactor.Redact(RedactionClass.FreeText, "token hunter2-secret opened C:\\Users\\alice\\notes.txt");
// result.Text has the secret and the user name replaced by markers; result.Counts says how many.
```

Every outbound string goes through `Redact` with the class that fits it: `Safe`, `Identifier` or `FreeText`.
`Never` replaces the whole field and does not read its text.

### Capture a crash record

```csharp
using Cdax.Telemetry.Capture;

var clientInfo = new RuntimeClientInfoProvider("0.1.0", [new ModuleInfo("Module.Telemetry", "0.1.0")]);
var capture = new ClientCapture(new Redactor(), clientInfo);

CaptureRecord record = capture.Capture(exception, errorCode: "E42", logs: [], capturedAt: DateTimeOffset.UtcNow);
```

`RuntimeClientInfoProvider` sorts the module list, so the output does not depend on the caller's order.
It records no host name, user name or address.

### Keep the most recent log lines

```csharp
using Cdax.Telemetry.Capture;

var buffer = new RingBuffer<string>(capacity: 2);
buffer.Add("first");
buffer.Add("second");
buffer.Add("third");
// buffer.Snapshot() is ["second", "third"]; buffer.DroppedCount is 1.
```

### Fingerprint a failure for grouping

```csharp
using Cdax.Telemetry.Fingerprinting;

var input = new FingerprintInput("E42", "System.InvalidOperationException",
    [new FingerprintFrame("App", "App.Service", "Run", App: true)], Message: null);
string fingerprint = Fingerprint.Compute(input); // "fp1:" plus 32 lowercase hex characters
```

The same failure gives the same fingerprint on every machine. Messages are ignored when an error code is
present, and numbers, GUIDs and paths are normalised when it is not. Changing the algorithm needs a new
prefix, because existing groups are keyed by these strings.

### Group an occurrence and decide whether to file

```csharp
using Cdax.Telemetry.Fingerprinting;
using Cdax.Telemetry.Grouping;

var occurrence = new Occurrence(input, Version: "0.1.0", DeviceClass: "desktop", OsFamily: "windows", DeviceFingerprintHint: null);
GroupUpdate update = GroupTransition.Apply(existing: null, occurrence, new FilingPolicy(IssuesPerDay: 20, IssuesFiledToday: 0), now);
// update.Actions holds FileIssue; update.State is what to store for the next occurrence.
```

`GroupTransition` is pure: the caller supplies the stored state, the budget and the clock, and stores the result.

### Validate a consent change

```csharp
using Cdax.Telemetry.Consent;

var proposed = ConsentSettings.Default with { Mode = ConsentMode.Auto };
ConsentValidationResult result = ConsentSettingsValidator.Validate(proposed, current: ConsentSettings.Default);
// result.IsValid is true. result.RequiresOwnerApproval contains ConsentSettingKeys.Mode, so the owner must approve.
```

Validation refuses a bad save with messages written for the person who made it. A value that moves toward
the safer side never needs approval. Validation never throws for bad values.

### Decide what the device does with a report

```csharp
using Cdax.Telemetry.Consent;

ConsentAction action = ConsentDecision.Decide(ConsentSettings.Default, crashReportExists: true);
// ConsentAction.PromptPerson in ask mode: the report stays queued and the dialog is shown.
```

## Build and test

    dotnet build Module.Telemetry.slnx -c Release
    dotnet test tests/Module.Telemetry.Tests/Module.Telemetry.Tests.csproj -c Release
    dotnet format Module.Telemetry.slnx --verify-no-changes

Requires the .NET 11 SDK (pinned in `global.json`) and the .NET 10 runtime to run the net10.0 tests.
Tests use in-memory fakes only; no database, network or clock beyond the injected fakes.

## Consumer notes

- Setting keys are `cdax.telemetry.*` (see `ConsentSettingKeys`). A host that stored older keys should map them on read.
- Bazaar consumes this module as a git submodule at `external/Module.Telemetry`.
- Design: the crash pipeline (capture, on-device redaction, consent, ingestion and grouping rules) is in
  Bazaar design doc 43. This module carries the pure logic; the consumer owns the wire types and filing.

## Not included

- Ingestion (validation and mapping of wire crash reports) stays with the consumer that owns the wire types.
- Transport sinks and the GitHub App issue filer stay with the consumer.
- Diagnosis (model-based explanation) and NPU diagnosis are product features and are not in this library.

## Licence

AGPL-3.0-only. See `LICENSE`.
