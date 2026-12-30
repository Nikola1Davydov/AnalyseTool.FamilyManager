using System.ComponentModel;
using AnalyseTool.Sdk;
using Autodesk.Revit.DB;
using Examples.Shared;

namespace Examples.Comment;

/// <summary>
/// A command with input, and no page: AnalyseTool builds the form in the pane from <see cref="Input"/> — text, number,
/// switch, list. The ribbon has no place for a form, so bundle.json keeps the button in the pane ("ribbon": false).
/// It also shows a change of the model: one RunInRevitAsync with one transaction is one step of Undo.
/// </summary>
[RevitCommand(
    Description = "MODIFIES the model: writes a text into the Comments parameter of the selected elements, as one undo step. " +
                  "Returns how many were written and how many have no writable Comments.",
    Destructive = true,
    InputType = typeof(Input),
    OutputType = typeof(WriteCommentResult))]
public sealed class WriteComment : IRevitTask
{
    public Task<object?> ExecuteAsync(IRevitContext context, CancellationToken cancellationToken)
    {
        var input = context.Payload.As<Input>() ?? new Input();
        if (string.IsNullOrWhiteSpace(input.Text) && input.Mode != CommentMode.Replace)
        {
            throw new ArgumentException("Type the text to add.");
        }

        return context.RunInRevitAsync<object?>(app =>
        {
            var document = app.ActiveDocument();
            var selected = app.ActiveUIDocument.Selection.GetElementIds();
            if (selected.Count == 0)
            {
                throw new InvalidOperationException("Select elements first.");
            }

            var written = 0;
            var skipped = 0;
            using var transaction = new Transaction(document, "Examples: write comment");
            transaction.Start();
            foreach (var id in selected)
            {
                var parameter = document.GetElement(id)?.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
                if (parameter is null || parameter.IsReadOnly)
                {
                    skipped++;
                    continue;
                }

                var text = Combine(parameter.AsString() ?? "", input);
                if (parameter.Set(input.UpperCase ? text.ToUpperInvariant() : text))
                {
                    written++;
                }
                else
                {
                    skipped++;
                }
            }

            transaction.Commit();
            return new WriteCommentResult(written, skipped);
        });
    }

    private static string Combine(string current, Input input) => input.Mode switch
    {
        CommentMode.Before => $"{input.Text} {current}".Trim(),
        CommentMode.After => $"{current} {input.Text}".Trim(),
        _ => input.Text ?? ""
    };

    /// <summary>One property is one field of the form; its description is the hint below the field.</summary>
    public sealed record Input
    {
        [Description("The text to write.")]
        public string? Text { get; init; }

        [Description("What happens to a comment that is there already.")]
        public CommentMode Mode { get; init; } = CommentMode.Replace;

        [Description("Write everything in capital letters.")]
        public bool UpperCase { get; init; }
    }
}

public enum CommentMode
{
    Replace,
    Before,
    After
}

public sealed record WriteCommentResult(int Written, int Skipped);
