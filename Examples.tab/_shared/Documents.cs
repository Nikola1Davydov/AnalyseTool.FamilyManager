using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace Examples.Shared;

/// <summary>
/// Helpers of the tab: every button of Examples.tab compiles with the C# in _shared\.
/// Keep commands (IRevitTask) out of here — each button would register its own copy of them.
/// </summary>
internal static class Documents
{
    /// <summary>The open project, or an error the user understands: a thrown message is what they see.</summary>
    public static Document ActiveDocument(this UIApplication app) =>
        app.ActiveUIDocument?.Document ?? throw new InvalidOperationException("Open a project first.");
}
