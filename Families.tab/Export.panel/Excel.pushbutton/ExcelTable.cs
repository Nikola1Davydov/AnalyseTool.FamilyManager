using System.IO;
using System.IO.Compression;
using System.Security;
using System.Text;

namespace AnalyseTool.FamilyManager.Excel;

/// <summary>
/// Writes one table into an .xlsx file: a zip of a few small XML files. Enough for a list, so the button needs no
/// library. Copy this file to your own button and pass your columns and rows. A cell is a text or a number.
/// </summary>
internal static class ExcelTable
{
    private const string Main = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
    private const string Relations = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
    private const string Package = "http://schemas.openxmlformats.org/package/2006";
    private const string Types = "application/vnd.openxmlformats-officedocument.spreadsheetml";

    /// <summary>The longest text a cell of Excel holds.</summary>
    private const int LongestText = 32767;

    /// <param name="path">The file; an existing one is replaced.</param>
    /// <param name="name">Name of the sheet and of the table: letters only.</param>
    /// <param name="columns">Titles, each one only once, and widths in characters.</param>
    /// <param name="rows">One array per row, in the order of the columns.</param>
    public static void Write(string path, string name, IReadOnlyList<(string Title, int Width)> columns, IEnumerable<object[]> rows)
    {
        using var zip = new ZipArchive(File.Create(path), ZipArchiveMode.Create);

        Add(zip, "[Content_Types].xml",
            $"""
             <Types xmlns="{Package}/content-types">
             <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
             <Override PartName="/xl/workbook.xml" ContentType="{Types}.sheet.main+xml"/>
             <Override PartName="/xl/worksheets/sheet1.xml" ContentType="{Types}.worksheet+xml"/>
             <Override PartName="/xl/tables/table1.xml" ContentType="{Types}.table+xml"/>
             </Types>
             """);
        Add(zip, "_rels/.rels", Relation("officeDocument", "xl/workbook.xml"));
        Add(zip, "xl/_rels/workbook.xml.rels", Relation("worksheet", "worksheets/sheet1.xml"));
        Add(zip, "xl/worksheets/_rels/sheet1.xml.rels", Relation("table", "../tables/table1.xml"));
        Add(zip, "xl/workbook.xml",
            $"""<workbook xmlns="{Main}" xmlns:r="{Relations}"><sheets><sheet name="{name}" sheetId="1" r:id="rId1"/></sheets></workbook>""");

        var last = 1;
        using (var sheet = Open(zip, "xl/worksheets/sheet1.xml"))
        {
            // The first row stays in view
            sheet.Write($"""<worksheet xmlns="{Main}" xmlns:r="{Relations}"><sheetViews><sheetView workbookViewId="0">""");
            sheet.Write("""<pane ySplit="1" topLeftCell="A2" activePane="bottomLeft" state="frozen"/></sheetView></sheetViews><cols>""");
            for (var i = 0; i < columns.Count; i++)
            {
                sheet.Write($"""<col min="{i + 1}" max="{i + 1}" width="{columns[i].Width}" customWidth="1"/>""");
            }

            sheet.Write("</cols><sheetData>");
            WriteRow(sheet, 1, columns.Select(column => (object)column.Title));
            foreach (var row in rows)
            {
                WriteRow(sheet, ++last, row);
            }

            sheet.Write("""</sheetData><tableParts count="1"><tablePart r:id="rId1"/></tableParts></worksheet>""");
        }

        // A table has at least one row under its titles, even when there is nothing to list
        var area = $"A1:{Letter(columns.Count - 1)}{Math.Max(last, 2)}";
        var titles = string.Concat(columns.Select((column, i) => $"""<tableColumn id="{i + 1}" name="{Text(column.Title)}"/>"""));
        Add(zip, "xl/tables/table1.xml",
            $"""
             <table xmlns="{Main}" id="1" name="{name}" displayName="{name}" ref="{area}">
             <autoFilter ref="{area}"/><tableColumns count="{columns.Count}">{titles}</tableColumns>
             <tableStyleInfo name="TableStyleMedium2" showRowStripes="1"/></table>
             """);
    }

    private static void WriteRow(StreamWriter sheet, int number, IEnumerable<object> cells)
    {
        sheet.Write($"""<row r="{number}">""");
        var column = 0;
        foreach (var cell in cells)
        {
            var at = $"{Letter(column++)}{number}";
            sheet.Write(cell is int or long or double
                ? FormattableString.Invariant($"""<c r="{at}"><v>{cell}</v></c>""")
                : $"""<c r="{at}" t="inlineStr"><is><t xml:space="preserve">{Text(cell.ToString() ?? "")}</t></is></c>""");
        }

        sheet.Write("</row>");
    }

    /// <summary>A name in Revit may hold characters that XML does not allow: one of them would make the file unreadable.</summary>
    private static string Text(string text)
    {
        var valid = new StringBuilder(text.Length);
        foreach (var rune in text.EnumerateRunes())
        {
            if (valid.Length + rune.Utf16SequenceLength > LongestText)
            {
                break;
            }

            if (rune.Value is >= 0x20 and not 0xFFFE and not 0xFFFF or '\t' or '\n' or '\r')
            {
                valid.Append(rune.ToString());
            }
        }

        return SecurityElement.Escape(valid.ToString());
    }

    /// <summary>0 is A. Up to 26 columns.</summary>
    private static char Letter(int column) => (char)('A' + column);

    private static string Relation(string type, string target) =>
        $"""<Relationships xmlns="{Package}/relationships"><Relationship Id="rId1" Type="{Relations}/{type}" Target="{target}"/></Relationships>""";

    private static StreamWriter Open(ZipArchive zip, string part)
    {
        var writer = new StreamWriter(zip.CreateEntry(part).Open(), new UTF8Encoding(false));
        writer.Write("""<?xml version="1.0" encoding="UTF-8" standalone="yes"?>""");
        return writer;
    }

    private static void Add(ZipArchive zip, string part, string xml)
    {
        using var writer = Open(zip, part);
        writer.Write(xml);
    }
}
