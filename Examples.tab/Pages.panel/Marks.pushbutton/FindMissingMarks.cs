using AnalyseTool.Sdk;
using Autodesk.Revit.DB;
using Examples.Shared;

namespace Examples.Marks;

/// <summary>
/// Long work: many short visits to Revit instead of one long one. Between two of them Revit stays usable, the progress
/// reaches the page (IProgressAware) and Cancel takes effect.
/// </summary>
[RevitCommand(
    Description = "Finds the elements of the model whose Mark is empty. Read-only; reports progress and can be cancelled. " +
                  "Cost: reads one parameter of every element.",
    ReadOnly = true,
    OutputType = typeof(MissingMarks))]
public sealed class FindMissingMarks : IRevitTask, IProgressAware
{
    private const int ChunkSize = 500;

    /// <summary>Set by AnalyseTool before the command runs; null when nobody listens.</summary>
    public IProgress<ProgressInfo>? Progress { get; set; }

    public async Task<object?> ExecuteAsync(IRevitContext context, CancellationToken cancellationToken)
    {
        var ids = await context.RunInRevitAsync(app => new FilteredElementCollector(app.ActiveDocument())
            .WhereElementIsNotElementType()
            .Where(element => element.Category?.CategoryType == CategoryType.Model)
            .Select(element => element.Id)
            .ToList());

        var missing = new List<long>();
        for (var done = 0; done < ids.Count; done += ChunkSize)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var chunk = ids.Skip(done).Take(ChunkSize).ToList();
            // Only ids survive between two visits: the user may delete an element, or switch the document, meanwhile
            missing.AddRange(await context.RunInRevitAsync(app => WithoutMark(app.ActiveDocument(), chunk)));
            var checkedCount = Math.Min(done + ChunkSize, ids.Count);
            Progress?.Report(new ProgressInfo(checkedCount / (double)ids.Count, $"{checkedCount} of {ids.Count}"));
        }

        return new MissingMarks(ids.Count, missing);
    }

    private static List<long> WithoutMark(Document document, IEnumerable<ElementId> ids) => ids
        .Where(id => document.GetElement(id)?.get_Parameter(BuiltInParameter.ALL_MODEL_MARK) is { } mark && string.IsNullOrWhiteSpace(mark.AsString()))
        .Select(id => id.Value)
        .ToList();
}

public sealed record MissingMarks(int Checked, IReadOnlyList<long> ElementIds);
