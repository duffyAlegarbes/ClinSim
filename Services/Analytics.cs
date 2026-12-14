using System.Globalization;
using System.IO.Compression;
using System.Security;
using System.Text;
using ClinSim.Models;

namespace ClinSim.Services;

/// <summary>One question over a class. <see cref="Discrimination"/> is null with fewer than <see cref="Analytics.MinForDiscrimination"/> students.</summary>
public sealed record ItemStats(QuizItem Item, int Answered, double Difficulty, double? Discrimination, IReadOnlyList<int> Chosen, int Blank)
{
    /// <summary>
    /// Plain reading of the two numbers. The cut-offs are common classroom rules of thumb (difficulty 0.20 to 0.80,
    /// discrimination from 0.20). TODO(faculty): confirm the cut-offs the school uses.
    /// </summary>
    public string Advice =>
        Discrimination < 0 ? "Check the key: weaker students did better on it."
        : Difficulty < 0.2 ? "Very hard. Check the wording and the key."
        : Difficulty > 0.8 ? "Very easy."
        : Discrimination is < 0.2 ? "Does not separate stronger from weaker students well."
        : "Good.";
}

/// <summary>How often something was missed or done wrong in a case.</summary>
public sealed record MissCount(string Text, int Count, int Of);

public sealed record CaseStats(IReadOnlyList<MissCount> MissedObjectives, IReadOnlyList<MissCount> MissedActions, IReadOnlyList<MissCount> CriticalErrors);

/// <summary>Item and case analysis (Batch 2, Phase 25). Pure arithmetic over first attempts.</summary>
public static class Analytics
{
    /// <summary>Below this the upper and lower groups are one or two students, and the index means nothing.</summary>
    public const int MinForDiscrimination = 8;
    /// <summary>The upper and lower groups: 27% of the class each (Kelley, 1939).</summary>
    public const double GroupShare = 0.27;

    /// <summary>
    /// Difficulty index: the share that answered right. Discrimination index: that share in the upper group minus the
    /// share in the lower group, by total score. Students with the same score keep the order of the list.
    /// </summary>
    public static List<ItemStats> Items(IReadOnlyList<QuizItem> items, IReadOnlyList<ResultRow> rows)
    {
        var graded = rows.Where(r => r.Result != null).OrderByDescending(r => r.Score).ToList();
        var group = Math.Max(1, (int)Math.Round(graded.Count * GroupShare, MidpointRounding.AwayFromZero));
        return items.Select(item =>
        {
            ItemResult? Of(ResultRow r) => r.Result!.Items.FirstOrDefault(i => i.Id == item.Id);
            double Share(IEnumerable<ResultRow> part) => part.Average(r => Of(r)?.Right == true ? 1.0 : 0.0);
            return new ItemStats(item, graded.Count,
                graded.Count == 0 ? 0 : Share(graded),
                graded.Count < MinForDiscrimination ? null : Share(graded.Take(group)) - Share(graded.TakeLast(group)),
                item.Options.Select((_, o) => graded.Count(r => Of(r)?.Chosen.Contains(o) == true)).ToList(),
                graded.Count(r => (Of(r)?.Chosen.Count ?? 0) == 0));
        }).ToList();
    }

    /// <summary>The objectives, expected actions and safety rules students missed most, worst first.</summary>
    public static CaseStats Case(CaseKey key, IReadOnlyList<ResultRow> rows)
    {
        var graded = rows.Where(r => r.Result != null).ToList();
        string Label(string id) => key.Labels.GetValueOrDefault(id, id);
        List<MissCount> Rank(IEnumerable<(string Text, int Count)> x) =>
            x.Where(m => m.Count > 0).OrderByDescending(m => m.Count).Select(m => new MissCount(m.Text, m.Count, graded.Count)).ToList();

        var objectives = key.Objectives.Select(o => (o.Text, graded.Count(r => r.Result!.Objectives.FirstOrDefault(x => x.Id == o.Id)?.Met != true)));
        var actions = key.Objectives.SelectMany(o => o.Evidence).Distinct()
            .Select(id => (Label(id), graded.Count(r => r.Log?.Any(a => a.Id == id && a.Correct) != true)));
        var critical = graded.SelectMany(r => r.Result!.Critical).GroupBy(c => c).Select(g => (
            key.Critical.FirstOrDefault(c => c.Id == g.Key) is { } c
                ? $"{string.Join(" or ", c.Actions.Select(Label))}: {(c.Kind == "must-not" ? "done, but it must not be" : "not done in time")}"
                : $"{Label(g.Key.Split(':')[0])}: wrong answer in the safety check", g.Count()));
        return new(Rank(objectives), Rank(actions), Rank(critical));
    }

    /// <summary>Share right per area, over all days; and the days in order for the trend.</summary>
    public static List<(string Area, double Share, int Total, List<(string Day, double Share)> Trend)> Mastery(IEnumerable<MasteryRow> rows) =>
        rows.GroupBy(r => r.Area).OrderBy(g => g.Key, StringComparer.Ordinal).Select(g => (g.Key, (double)g.Sum(r => r.Right) / g.Sum(r => r.Total), g.Sum(r => r.Total),
            g.GroupBy(r => r.Day).OrderBy(d => d.Key, StringComparer.Ordinal).Select(d => (d.Key, (double)d.Sum(r => r.Right) / d.Sum(r => r.Total))).ToList())).ToList();
}

/// <summary>The gradebook as CSV and as an Excel workbook.</summary>
public static class GradebookFiles
{
    /// <summary>Header, a row of maximum points, then one row per student. Cells are text or numbers; null is empty.</summary>
    public static List<List<object?>> Table(Gradebook book)
    {
        var rows = new List<List<object?>>
        {
            new object?[] { "Student", "Student number" }.Concat(book.Assignments.Select(a => (object?)a.Title)).Append("Total").ToList(),
            new object?[] { "Maximum points", null }.Concat(book.Assignments.Select(a => (object?)a.Max)).Append(book.Assignments.Sum(a => a.Max)).ToList(),
        };
        foreach (var s in book.Students)
            rows.Add(new object?[] { s.FullName, s.StudentNumber }
                .Concat(book.Assignments.Select(a => s.Cells.TryGetValue(a.Id, out var c) ? c.Pending ? $"{Number(c.Score)} (written part not graded)" : (object?)c.Score : null))
                .Append(s.Cells.Values.Sum(c => c.Score)).ToList());
        return rows;
    }

    public static string Csv(Gradebook book)
    {
        // The byte order mark makes Excel read names with ñ correctly.
        var sb = new StringBuilder("﻿");
        foreach (var row in Table(book)) sb.AppendLine(string.Join(",", row.Select(Cell)));
        return sb.ToString();

        static string Cell(object? v)
        {
            if (v is double d) return Number(d);
            var s = v?.ToString() ?? "";
            // A name or title that starts like a formula must stay text when a spreadsheet opens the file.
            if (s.Length > 0 && "=+-@\t\r".Contains(s[0])) s = "'" + s;
            return s.IndexOfAny([',', '"', '\n', '\r']) >= 0 ? $"\"{s.Replace("\"", "\"\"")}\"" : s;
        }
    }

    private static string Number(double d) => d.ToString("0.##", CultureInfo.InvariantCulture);

    /// <summary>A minimal .xlsx: one sheet, text and numbers, no styles.</summary>
    public static byte[] Xlsx(Gradebook book)
    {
        const string head = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>";
        var sheet = new StringBuilder(head).Append("<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\"><sheetData>");
        foreach (var row in Table(book))
        {
            sheet.Append("<row>");
            foreach (var v in row)
                sheet.Append(v switch
                {
                    null => "<c/>",
                    double d => $"<c><v>{d.ToString(CultureInfo.InvariantCulture)}</v></c>",
                    _ => $"<c t=\"inlineStr\"><is><t xml:space=\"preserve\">{SecurityElement.Escape(Clean(v.ToString()!))}</t></is></c>",
                });
            sheet.Append("</row>");
        }
        sheet.Append("</sheetData></worksheet>");

        using var stream = new MemoryStream();
        using (var zip = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            Add("[Content_Types].xml", $"{head}<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\"><Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/><Default Extension=\"xml\" ContentType=\"application/xml\"/><Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/><Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/></Types>");
            Add("_rels/.rels", $"{head}<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/></Relationships>");
            Add("xl/workbook.xml", $"{head}<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\"><sheets><sheet name=\"Gradebook\" sheetId=\"1\" r:id=\"rId1\"/></sheets></workbook>");
            Add("xl/_rels/workbook.xml.rels", $"{head}<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet1.xml\"/></Relationships>");
            Add("xl/worksheets/sheet1.xml", sheet.ToString());

            void Add(string name, string xml)
            {
                using var w = new StreamWriter(zip.CreateEntry(name).Open(), new UTF8Encoding(false));
                w.Write(xml);
            }
        }
        return stream.ToArray();
    }

    /// <summary>Drops control characters, which XML does not allow.</summary>
    private static string Clean(string s) => new(s.Where(c => c >= ' ' || c is '\n' or '\t').ToArray());
}
