using AnalyseTool.FamilyManager.Shared;
using Newtonsoft.Json;

namespace AnalyseTool.FamilyManager
{
    // Result types for the Families commands that used to return anonymous objects. Named so they can be
    // declared through RevitCommandAttribute.OutputType: a caller (an MCP agent, a pipeline validator)
    // then reads what comes back instead of inferring it from the description.
    //
    // Every property spells its camelCase JSON name out. The wire is written by Newtonsoft, which uses
    // declared names by default, while the published schema is generated with Web defaults (camelCase) —
    // leave the attribute off and the schema quietly misnames what it describes.

    /// <summary>A rendered family thumbnail. <see cref="DataUri"/> is null when none could be produced.</summary>
    public sealed record FamilyPreviewResult(
        [property: JsonProperty("id")] long Id,
        [property: JsonProperty("dataUri")] string? DataUri);

    /// <summary>Outcome of a purge, shared by the family and the type variants — same counts, same
    /// meaning, and a caller that handles one handles the other.</summary>
    public sealed record PurgeResult(
        [property: JsonProperty("ok")] bool Ok,
        [property: JsonProperty("deleted")] int Deleted,
        [property: JsonProperty("failed")] int Failed,
        [property: JsonProperty("warnings")] IReadOnlyList<TransactionWarning> Warnings);
}
