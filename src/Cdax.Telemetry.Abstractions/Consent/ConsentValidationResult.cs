namespace Cdax.Telemetry.Consent;

/// <summary>
/// The outcome of validating a proposed <see cref="ConsentSettings"/>. Problems refuse the save and are written for
/// the person who made the change. Keys in <see cref="RequiresOwnerApproval"/> are accepted but held until the owner
/// approves them (doc 03, Tier 2).
/// </summary>
/// <param name="Problems">Every refusal found, in key order. Empty when the settings are valid.</param>
/// <param name="RequiresOwnerApproval">Keys whose proposed value moves into an owner-gated state.</param>
public sealed record ConsentValidationResult(IReadOnlyList<string> Problems, IReadOnlyList<string> RequiresOwnerApproval)
{
    /// <summary>True when nothing refuses the save. Approval holds do not make the result invalid.</summary>
    public bool IsValid => Problems.Count == 0;
}
