using System.ComponentModel;
using AnalyseTool.Sdk;
using Autodesk.Revit.DB;
using Examples.Shared;

namespace Examples.Select;

/// <summary>
/// One command behind three buttons: each bundle.json gives it other "args". The buttons Windows and Walls have no C#
/// at all — their "command" is the full name of this one, examples.doors.SelectCategory.
/// </summary>
[RevitCommand(
    Description = "Selects all elements of a category in the active view. Changes the selection, not the model.",
    ReadOnly = true,
    InputType = typeof(Input),
    OutputType = typeof(SelectCategoryResult))]
public sealed class SelectCategory : IRevitTask
{
    public Task<object?> ExecuteAsync(IRevitContext context, CancellationToken cancellationToken)
    {
        var name = context.Payload.As<Input>()?.Category;
        if (!Enum.TryParse<BuiltInCategory>(name, out var category))
        {
            throw new ArgumentException($"'{name}' is not a built-in category, e.g. OST_Doors.");
        }

        return context.RunInRevitAsync<object?>(app =>
        {
            var document = app.ActiveDocument();
            var ids = new FilteredElementCollector(document, document.ActiveView.Id)
                .OfCategory(category)
                .WhereElementIsNotElementType()
                .ToElementIds();
            app.ActiveUIDocument.Selection.SetElementIds(ids);
            return new SelectCategoryResult(ids.Count);
        });
    }

    public sealed record Input
    {
        [Description("A Revit built-in category, e.g. OST_Doors.")]
        public string? Category { get; init; }
    }
}

public sealed record SelectCategoryResult(int Selected);
