using AnalyseTool.Sdk.Testing;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;

namespace Examples.ModelTests;

/// <summary>
/// Model tests check the open model as unit tests check code. They run from the Tests tab of the pane, or over MCP, and
/// never change the model: only a repair the user starts does. The folder has to end in .tests.
/// </summary>
public sealed class ExampleSuite : IModelTestSuite
{
    // Runs at every load, without a model: only declare here, collect inside the lambdas
    public void Define(ISuite s)
    {
        s.Name("Examples").Trait("Discipline", "ARC");

        // A rule. A failure is an Error unless Severity says otherwise: red, has to be fixed
        s.Elements<Room>()
            .Where(room => room.Area > 0)
            .Parameter(BuiltInParameter.ROOM_NUMBER).NotEmpty().Unique()
            .Id("rooms-number");

        // The same for an attribute of less weight, with a repair that writes one value
        s.Elements(BuiltInCategory.OST_Doors)
            .Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS).NotEmpty()
            .FixValue("to be checked")
            .Id("doors-comment").Severity(TestSeverity.Info);

        // Lengths are feet inside Revit: 700.Mm() converts
        s.Elements(BuiltInCategory.OST_Doors)
            .TypeParameter(BuiltInParameter.DOOR_WIDTH).InRange(700.Mm(), 2500.Mm())
            .Id("doors-width").Severity(TestSeverity.Warning);

        // Code per element, with a repair of its own
        s.Elements<Room>()
            .Check("Room is placed", (room, m) => m.Assert.True(room.Location is not null, "The room is in the schedule, but not in the model."))
            .Fix("Delete the room", room => room.Document.Delete(room.Id))
            .Id("rooms-placed").Severity(TestSeverity.Warning);

        // Code for the whole model
        s.Test("Few warnings", m =>
        {
            var count = m.Document.GetWarnings().Count;
            m.Assert.True(count <= 100, $"The model has {count} warnings, 100 are allowed.");
        }).Id("few-warnings").Severity(TestSeverity.Info);
    }
}
