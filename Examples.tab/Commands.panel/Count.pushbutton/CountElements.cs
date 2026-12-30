using AnalyseTool.Sdk;
using Autodesk.Revit.DB;
using Examples.Shared;

namespace Examples.Count;

/// <summary>The smallest useful button: one class, no page, no input. What it returns is shown to the user.</summary>
[RevitCommand(
    Description = "Counts the walls, doors, windows and rooms of the active document. Read-only and cheap.",
    ReadOnly = true,
    OutputType = typeof(ElementCounts))]
public sealed class CountElements : IRevitTask
{
    public Task<object?> ExecuteAsync(IRevitContext context, CancellationToken cancellationToken) =>
        // The Revit API is touched only inside RunInRevitAsync
        context.RunInRevitAsync<object?>(app =>
        {
            var document = app.ActiveDocument();
            return new ElementCounts(
                Count(document, BuiltInCategory.OST_Walls),
                Count(document, BuiltInCategory.OST_Doors),
                Count(document, BuiltInCategory.OST_Windows),
                Count(document, BuiltInCategory.OST_Rooms));
        });

    private static int Count(Document document, BuiltInCategory category) =>
        new FilteredElementCollector(document).OfCategory(category).WhereElementIsNotElementType().GetElementCount();
}

public sealed record ElementCounts(int Walls, int Doors, int Windows, int Rooms);
