// The bridge to Revit. AnalyseTool puts `window.AT` into every page of an extension — in a window and in the
// pane alike — and that is the ENTIRE contract: this file only gives it types.

export type ProgressInfo = { fraction: number; message?: string | null };

export type InvokeOptions = {
  /** Called for each progress report of a command that implements IProgressAware. */
  onProgress?: (progress: ProgressInfo) => void;
  /** Cancels the command: its CancellationToken in C#. */
  signal?: AbortSignal;
};

declare global {
  interface Window {
    AT?: { invoke<T>(command: string, payload?: unknown, options?: InvokeOptions): Promise<T> };
  }
}

/**
 * Runs a command and gives its result; a failed command rejects with its message.
 * Three kinds of names: AnalyseTool's own ("SelectionInRevit"), `manager("…")` and `palette("…")`.
 */
export function invoke<T = unknown>(command: string, payload: unknown = null, options?: InvokeOptions): Promise<T> {
  if (!window.AT) return Promise.reject(new Error("Open this page from AnalyseTool in Revit."));
  return window.AT.invoke<T>(command, payload, options);
}

// A button folder is an extension of its own, and its id comes from the folders: Families.tab + Manager.pushbutton
// = "families.manager". Rename a folder and its commands get another name — change it here.

/** A command of the button Manager — the palette calls them too: a page may call any button's commands. */
export const manager = (command: string) => `families.manager.${command}`;

/** A command of the button Palette. */
export const palette = (command: string) => `families.palette.${command}`;
