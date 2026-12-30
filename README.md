# Family Manager and examples for AnalyseTool

Two things in one repository, for [AnalyseTool](https://github.com/Nikola1Davydov/AnalyzeTool) 2.2 or later and Revit
2025, 2026 and 2027:

- **Family Manager** — a real tool: browse, check, rename and clean up the families of a project, place them from a
  palette, load them from library folders.
- **Examples** — one small button for every kind of button AnalyseTool can run. Copy the one closest to yours.

It is also an example of sharing: a bureau can keep its own buttons in a repository like this one, and everybody adds
them with one link.

## Install

In the AnalyseTool pane, add buttons from GitHub and paste a link:

| Link | What you get |
| --- | --- |
| `https://github.com/Nikola1Davydov/AnalyseTool.FamilyManager` | Family Manager and the examples |
| `https://github.com/Nikola1Davydov/AnalyseTool.FamilyManager/tree/main/Families.tab` | only Family Manager |

The example `excel-export` needs its DLLs, which are not in `main`: build it, or take the branch `stable` once a version
is published. AnalyseTool shows when there is a new version. Buttons from GitHub only run; to change one, copy its folder (see below).

**Coming from version 0.1?** Remove the old extension `analysetool.family-manager` first. AnalyseTool 2 does not read
its update address, so it will not offer this version by itself. Saved quick filters, naming rules and library folders
do not move over.

## Which example shows what

| I want… | Look at |
| --- | --- |
| a command without an interface; the result is shown | [`Count`](Examples.tab/Commands.panel/Count.pushbutton) |
| a command with input, without writing a page: the pane builds the form | [`Comment`](Examples.tab/Commands.panel/Comment.pushbutton) |
| to change the model as one undo step | [`Comment`](Examples.tab/Commands.panel/Comment.pushbutton) |
| a button only in the pane, not on the ribbon (`"ribbon": false`) | [`Comment`](Examples.tab/Commands.panel/Comment.pushbutton) |
| a menu with several buttons, and one command behind all of them (`args`) | [`Select`](Examples.tab/Commands.panel/Select.pulldown) |
| a page in a window, plain HTML and JavaScript, with its own C# | [`Rooms`](Examples.tab/Pages.panel/Rooms.pushbutton) |
| a page inside the pane; progress and cancel | [`Marks`](Examples.tab/Pages.panel/Marks.pushbutton) |
| a page without any C#: it uses the commands of AnalyseTool | [`Warnings`](Examples.tab/Pages.panel/Warnings.pushbutton) |
| to use a library (`lib\*.dll`), and an icon of my own | [`QR`](Examples.tab/More.panel/QR.pushbutton) |
| a button that is one file: a built-in command with arguments | [`Statistics`](Examples.tab/More.panel/Statistics.pushbutton) |
| C# shared by all buttons of a tab | [`_shared`](Examples.tab/_shared) |
| to check a model: rules, severity, repairs | [`examples.tests`](examples.tests) |
| NuGet packages with dependencies: a compiled DLL | [`excel-export`](excel-export) |
| a page with a framework: Vue, TypeScript, Vite, one app for two buttons | [`Families.tab`](Families.tab) and [`ui`](ui) |
| to publish my buttons for others | [`build/stage.sh`](build/stage.sh) and the [workflow](.github/workflows) |

## Make one of them yours

1. Copy the folder of the button, e.g. `Count.pushbutton`, into a panel of a tab of yours:
   `%LOCALAPPDATA%\AnalyseTool\extensions\<Your tab>.tab\<Your panel>.panel\`.
2. Copy the files of `Examples.tab\_shared\` into `<Your tab>.tab\_shared\` — the examples use them.
3. A page calls its commands by the full name `<tab>.<button>.<Class>`: change `examples.rooms.GetRooms` in `page.js`
   to the names of your folders. In a `bundle.json` the class name is enough.
4. Save. AnalyseTool compiles and reloads the button; nothing to install, no restart.

The complete guide for authors comes with AnalyseTool: every folder it creates has an `AGENTS.md` that points to it, and
an AI agent connected over MCP gets it with `GetAuthoringGuide`.

## With an AI agent

The commands are visible over MCP as soon as the buttons are there. Naming suggestions by a language model, part of
version 0.1, are gone from the pages: an agent such as Claude or Codex reads the families and renames them through the
same commands.

## Build

```
build/stage.sh out                            # everything that "stable" holds (Git Bash on Windows)
cd ui && npm ci && npm run build              # the pages of Family Manager: commit the dist folders with the change
dotnet build excel-export -p:RevitVersion=2026
dotnet build check -p:RevitVersion=2027       # compile all buttons and tests against one Revit year
```

The buttons themselves need no build. To work on them, clone the repository and copy or link
`Families.tab` and `Examples.tab` into `%LOCALAPPDATA%\AnalyseTool\extensions\`.

To publish, push a tag `v*`: the workflow builds everything and puts it on `stable`.

## License

Apache-2.0, see [LICENSE](LICENSE). `QRCoder.dll` and ClosedXML are under the MIT license.
