// A small page inside the pane ("dockable": true) with progress and cancel.
const [run, cancel, select] = ["#run", "#cancel", "#select"].map((id) => document.querySelector(id));
const bar = document.querySelector("progress");
const status = document.querySelector("#status");
let found = [];
let abort = null;

run.addEventListener("click", async () => {
  abort = new AbortController();
  run.disabled = true;
  cancel.hidden = bar.hidden = false;
  select.hidden = true;
  bar.value = 0;
  status.className = "muted";
  status.textContent = "Collecting…";
  try {
    const result = await window.AT.invoke("examples.marks.FindMissingMarks", null, {
      signal: abort.signal, // → the CancellationToken of the command
      onProgress: ({ fraction, message }) => {
        bar.value = fraction;
        status.textContent = message ?? "";
      },
    });
    found = result.ElementIds;
    status.textContent = `${found.length} of ${result.Checked} elements have no mark.`;
    select.hidden = found.length === 0;
  } catch (error) {
    status.className = abort.signal.aborted ? "muted" : "error";
    status.textContent = abort.signal.aborted ? "Cancelled." : error.message;
  } finally {
    run.disabled = false;
    cancel.hidden = bar.hidden = true;
  }
});

cancel.addEventListener("click", () => abort?.abort());

select.addEventListener("click", async () => {
  try {
    await window.AT.invoke("SelectionInRevit", { elementIds: found });
  } catch (error) {
    status.className = "error";
    status.textContent = error.message;
  }
});
