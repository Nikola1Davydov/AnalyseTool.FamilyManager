using AnalyseTool.FamilyManager.Shared;
using Newtonsoft.Json;

namespace AnalyseTool.FamilyManager
{
    // What the commands of this button return: named records, declared through RevitCommandAttribute.OutputType.

    /// <summary>A rendered thumbnail for an on-disk library file.</summary>
    public sealed record LibraryPreviewResult(
        [property: JsonProperty("path")] string Path,
        [property: JsonProperty("dataUri")] string? DataUri);

    /// <summary>The library listing. <see cref="Count"/> is redundant with the list and kept because the
    /// palette reads it directly.</summary>
    public sealed record LibraryFamiliesResult(
        [property: JsonProperty("count")] int Count,
        [property: JsonProperty("families")] IReadOnlyList<LibraryFamily> Families);

    /// <summary>Outcome of loading a batch of .rfa files.</summary>
    public sealed record LoadFamiliesResult(
        [property: JsonProperty("ok")] bool Ok,
        [property: JsonProperty("loaded")] int Loaded,
        [property: JsonProperty("failed")] int Failed,
        [property: JsonProperty("warnings")] IReadOnlyList<TransactionWarning> Warnings);

    /// <summary>Outcome of starting interactive placement. Interactive: it returns once the user has
    /// finished or cancelled, so it means nothing to an unattended caller.</summary>
    public sealed record PlaceInstanceResult(
        [property: JsonProperty("ok")] bool Ok,
        [property: JsonProperty("error")] string? Error,
        [property: JsonProperty("warnings")] IReadOnlyList<TransactionWarning> Warnings);
}
