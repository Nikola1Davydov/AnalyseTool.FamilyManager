// No C# in this button: the page only uses commands AnalyseTool has already.
// Their results have camelCase names; those of your own C# keep the names you gave them.
const status = document.querySelector("#status");
const table = document.querySelector("table");

function fail(error) {
  status.className = "error";
  status.textContent = error.message;
}

async function load() {
  const warnings = (await window.AT.invoke("GetWarningsInRevit")) ?? [];
  const groups = new Map();
  for (const { warningDescription, failingElements } of warnings) {
    const group = groups.get(warningDescription) ?? { count: 0, elements: [] };
    group.count++;
    group.elements.push(...failingElements);
    groups.set(warningDescription, group);
  }

  status.textContent = warnings.length ? `${warnings.length} warnings of ${groups.size} kinds. A click selects the elements.` : "No warnings.";
  table.hidden = groups.size === 0;
  const rows = [...groups].sort((a, b) => b[1].count - a[1].count).map(([text, group]) => {
    const row = document.createElement("tr");
    row.append(
      Object.assign(document.createElement("td"), { textContent: text }),
      Object.assign(document.createElement("td"), { textContent: group.count, className: "number" }),
    );
    row.addEventListener("click", () => window.AT.invoke("SelectionInRevit", { elementIds: [...new Set(group.elements)] }).catch(fail));
    return row;
  });
  table.tBodies[0].replaceChildren(...rows);
}

load().catch(fail);
