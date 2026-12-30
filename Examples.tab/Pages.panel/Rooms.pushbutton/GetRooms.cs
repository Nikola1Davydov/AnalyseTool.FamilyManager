using AnalyseTool.Sdk;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Examples.Shared;

namespace Examples.Rooms;

/// <summary>The data of the page. The page reads the result with the names of the C# properties: Rooms, Number, Area…</summary>
[RevitCommand(
    Description = "Lists the placed rooms of the active document: id, number, name, level and area in m². Read-only.",
    ReadOnly = true,
    OutputType = typeof(RoomList))]
public sealed class GetRooms : IRevitTask
{
    public Task<object?> ExecuteAsync(IRevitContext context, CancellationToken cancellationToken) =>
        context.RunInRevitAsync<object?>(app =>
        {
            var document = app.ActiveDocument();
            var rooms = new FilteredElementCollector(document)
                .OfCategory(BuiltInCategory.OST_Rooms)
                .WhereElementIsNotElementType()
                .OfType<Room>()
                .Where(room => room.Area > 0)
                .Select(room => new RoomRow(
                    room.Id.Value,
                    room.Number,
                    room.get_Parameter(BuiltInParameter.ROOM_NAME)?.AsString() ?? "",
                    room.Level?.Name ?? "",
                    // Revit measures in feet inside: convert before a number leaves it
                    Math.Round(UnitUtils.ConvertFromInternalUnits(room.Area, UnitTypeId.SquareMeters), 2)))
                .OrderBy(room => room.Number, StringComparer.OrdinalIgnoreCase)
                .ToList();
            return new RoomList(document.Title, rooms);
        });
}

public sealed record RoomList(string Project, IReadOnlyList<RoomRow> Rooms);

public sealed record RoomRow(long Id, string Number, string Name, string Level, double Area);
