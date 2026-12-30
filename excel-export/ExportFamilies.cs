using System.ComponentModel;
using System.IO;
using AnalyseTool.Sdk;
using Autodesk.Revit.DB;
using ClosedXML.Excel;
using Microsoft.Win32;

namespace AnalyseTool.FamilyManager.Excel;

/// <summary>
/// Writes the families of the project into an Excel file. The button asks for the file; an AI client may pass the path.
/// Three steps: ask and read inside Revit, write the file outside — a slow disk never blocks Revit.
/// </summary>
[RevitCommand(
    Description = "Writes the loadable families of the active document (category, family, type, placed instances) into an .xlsx file. " +
                  "Pass a full path, else a dialog asks the user. Does not change the model. Returns { Path, Rows }; Path is null when the user cancelled.",
    InputType = typeof(Input),
    OutputType = typeof(ExportResult))]
public sealed class ExportFamilies : IRevitTask
{
    public async Task<object?> ExecuteAsync(IRevitContext context, CancellationToken cancellationToken)
    {
        var path = context.Payload.As<Input>()?.Path;
        if (path is not null && (!Path.IsPathFullyQualified(path) || !path.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase)))
        {
            throw new ArgumentException("Path has to be a full path that ends in .xlsx.");
        }

        var rows = await context.RunInRevitAsync(app =>
        {
            var document = app.ActiveUIDocument?.Document ?? throw new InvalidOperationException("Open a project first.");
            path ??= AskForPath(document.Title);
            return path is null ? [] : Read(document);
        });
        if (path is null)
        {
            return new ExportResult(null, 0);
        }

        cancellationToken.ThrowIfCancellationRequested();
        await Task.Run(() => Write(path, rows), cancellationToken);
        return new ExportResult(path, rows.Count);
    }

    private static string? AskForPath(string title)
    {
        var dialog = new SaveFileDialog
        {
            Title = "Families to Excel",
            Filter = "Excel|*.xlsx",
            FileName = $"{Path.GetFileNameWithoutExtension(title)} families.xlsx"
        };
        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }

    private static List<Row> Read(Document document)
    {
        var placed = new FilteredElementCollector(document)
            .OfClass(typeof(FamilyInstance))
            .GroupBy(instance => instance.GetTypeId())
            .ToDictionary(group => group.Key, group => group.Count());
        return new FilteredElementCollector(document)
            .OfClass(typeof(FamilySymbol))
            .Cast<FamilySymbol>()
            .Select(type => new Row(type.Category?.Name ?? "", type.FamilyName, type.Name, placed.GetValueOrDefault(type.Id)))
            .OrderBy(row => row.Category).ThenBy(row => row.Family).ThenBy(row => row.Type)
            .ToList();
    }

    internal static void Write(string path, IReadOnlyList<Row> rows)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.AddWorksheet("Families");
        sheet.Cell(1, 1).InsertTable(rows, "Families");
        // Fixed widths: fitting them to the content measures fonts, which is slow for thousands of rows
        foreach (var (column, width) in new[] { (1, 28), (2, 40), (3, 40), (4, 12) })
        {
            sheet.Column(column).Width = width;
        }

        sheet.SheetView.FreezeRows(1);
        workbook.SaveAs(path);
    }

    internal sealed record Row(string Category, string Family, string Type, int Placed);

    public sealed record Input
    {
        [Description("Full path of the .xlsx file to write; an existing one is replaced. Without it a dialog asks.")]
        public string? Path { get; init; }
    }
}

public sealed record ExportResult(string? Path, int Rows);
