// A page without a framework. AT.invoke runs a command and gives its result:
// examples.rooms.GetRooms is the C# next to this file, SelectionInRevit belongs to AnalyseTool itself.
const status = document.querySelector("#status");
const table = document.querySelector("table");

function fail(error) {
  status.className = "error";
  status.textContent = error.message;
}

async function load() {
  const result = await window.AT.invoke("examples.rooms.GetRooms");
  status.textContent = `${result.Project} · ${result.Rooms.length} rooms`;
  table.hidden = result.Rooms.length === 0;
  const rows = result.Rooms.map((room) => {
    const row = document.createElement("tr");
    for (const value of [room.Number, room.Name, room.Level, room.Area.toFixed(2)]) {
      // textContent, never innerHTML: a room name may contain anything
      row.append(Object.assign(document.createElement("td"), { textContent: value }));
    }
    row.lastChild.className = "number";
    row.addEventListener("click", () => window.AT.invoke("SelectionInRevit", { elementIds: [room.Id] }).catch(fail));
    return row;
  });
  table.tBodies[0].replaceChildren(...rows);
}

load().catch(fail);
