using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using ClinSim.Models;

namespace ClinSim.Services;

/// <summary>A deck as shared between students: content only, no schedule.</summary>
public sealed class DeckFile
{
    public const string FormatName = "clinsim-deck";
    public string Format { get; set; } = FormatName;
    public int Version { get; set; } = 1;
    public string Name { get; set; } = "";
    public DateTime ExportedAt { get; set; } = DateTime.UtcNow;
    public List<DeckFileCard> Cards { get; set; } = new();
}

public sealed class DeckFileCard
{
    public string Kind { get; set; } = CardKind.Basic;
    public string Front { get; set; } = "";
    public string Back { get; set; } = "";
    /// <summary>Multiple choice only.</summary>
    public List<string>? Options { get; set; }
    public int? Correct { get; set; }
    public List<string>? Tags { get; set; }
    public string? NpArea { get; set; }
    public string? CaseId { get; set; }
    public string? Structure { get; set; }
    public string? StructureLabel { get; set; }
}

/// <summary>Reading and writing decks as a ClinSim deck file (JSON) and as CSV.</summary>
public static class DeckFiles
{
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public static readonly string[] CsvColumns = { "kind", "front", "back", "options", "correct", "tags", "npArea", "caseId", "structure", "structureLabel" };

    /// <summary>One entry per note: cloze siblings collapse to one entry (the text holds every deletion).</summary>
    public static List<DeckFileCard> Notes(IEnumerable<Flashcard> cards) =>
        cards.GroupBy(c => c.Kind == CardKind.Cloze && c.NoteId != null ? c.NoteId : c.Id)
            .Select(g => g.First())
            .Select(c => new DeckFileCard
            {
                Kind = c.Kind,
                Front = c.Front,
                Back = c.Back,
                Options = c.Kind == CardKind.Mcq ? new(c.Options) : null,
                Correct = c.Kind == CardKind.Mcq ? c.CorrectOption : null,
                Tags = c.Tags.Count > 0 ? new(c.Tags) : null,
                NpArea = c.NpArea,
                CaseId = c.CaseId,
                Structure = c.Structure,
                StructureLabel = c.StructureLabel,
            }).ToList();

    public static string ToJson(string deckName, IEnumerable<Flashcard> cards) =>
        JsonSerializer.Serialize(new DeckFile { Name = deckName, Cards = Notes(cards) }, Json);

    public static string ToCsv(IEnumerable<Flashcard> cards)
    {
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(",", CsvColumns));
        foreach (var n in Notes(cards))
        {
            var row = new[]
            {
                n.Kind, n.Front, n.Back, string.Join(" | ", n.Options ?? new()), n.Correct?.ToString() ?? "",
                string.Join("; ", n.Tags ?? new()), n.NpArea ?? "", n.CaseId ?? "", n.Structure ?? "", n.StructureLabel ?? "",
            };
            sb.AppendLine(string.Join(",", row.Select(Quote)));
        }
        return sb.ToString();
    }

    /// <summary>
    /// Text a spreadsheet would run as a formula gets a leading apostrophe, so a shared deck cannot carry one.
    /// Import takes it off again.
    /// </summary>
    private static string Quote(string v) => QuoteCsv(IsFormula(v) ? "'" + v : v);
    private static string Unguard(string v) => v.StartsWith('\'') && IsFormula(v) ? v[1..] : v;
    private static bool IsFormula(string v) => v.TrimStart('\'') is [('=' or '+' or '-' or '@' or '\t' or '\r'), ..];

    private static string QuoteCsv(string v) =>
        v.IndexOfAny(new[] { ',', '"', '\n', '\r' }) >= 0 || v != v.Trim() ? "\"" + v.Replace("\"", "\"\"") + "\"" : v;

    /// <summary>Reads a deck file (JSON) or a CSV with a header row. Throws <see cref="FormatException"/> with a reason.</summary>
    public static DeckFile Parse(string content, string fileName)
    {
        content = content.TrimStart('﻿');
        var trimmed = content.TrimStart();
        if (fileName.EndsWith(".json", StringComparison.OrdinalIgnoreCase) || trimmed.StartsWith('{'))
        {
            DeckFile? file;
            try { file = JsonSerializer.Deserialize<DeckFile>(content, Json); }
            catch (JsonException ex) { throw new FormatException($"Not a ClinSim deck file: {ex.Message}"); }
            if (file == null || file.Format != DeckFile.FormatName) throw new FormatException("Not a ClinSim deck file (format is not \"clinsim-deck\").");
            if (file.Cards == null) throw new FormatException("This deck file has no list of cards.");
            file.Cards.RemoveAll(c => c == null);
            return file;
        }
        return FromCsv(content, Path.GetFileNameWithoutExtension(fileName));
    }

    private static DeckFile FromCsv(string content, string name)
    {
        var rows = ReadCsv(content);
        if (rows.Count == 0) throw new FormatException("The CSV file is empty.");
        var header = rows[0].Select(h => h.Trim()).ToList();
        int Col(string c) => header.FindIndex(h => string.Equals(h, c, StringComparison.OrdinalIgnoreCase));
        if (Col("front") < 0) throw new FormatException("The CSV needs a header row with at least \"front\" and \"back\" columns.");
        string Get(List<string> r, string c) => Col(c) is var i and >= 0 && i < r.Count ? Unguard(r[i]) : "";

        var file = new DeckFile { Name = string.IsNullOrWhiteSpace(name) ? "Imported deck" : name };
        foreach (var r in rows.Skip(1).Where(r => r.Any(v => v.Length > 0)))
        {
            var kind = Get(r, "kind").Trim().ToLowerInvariant();
            if (kind is not (CardKind.Cloze or CardKind.Mcq)) kind = CardKind.Basic;
            var options = Get(r, "options").Split('|', StringSplitOptions.TrimEntries).ToList(); // empty ones stay, so "correct" still points at its option
            file.Cards.Add(new DeckFileCard
            {
                Kind = kind,
                Front = Get(r, "front"),
                Back = Get(r, "back"),
                Options = kind == CardKind.Mcq ? options : null,
                Correct = kind == CardKind.Mcq && int.TryParse(Get(r, "correct"), out var ci) ? ci : null,
                Tags = Get(r, "tags").Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).ToList() is { Count: > 0 } t ? t : null,
                NpArea = Blank(Get(r, "npArea")),
                CaseId = Blank(Get(r, "caseId")),
                Structure = Blank(Get(r, "structure")),
                StructureLabel = Blank(Get(r, "structureLabel")),
            });
        }
        return file;
    }

    private static string? Blank(string s) => string.IsNullOrWhiteSpace(s) ? null : s;

    /// <summary>RFC 4180 CSV: quoted fields may hold commas, quotes ("") and line breaks.</summary>
    public static List<List<string>> ReadCsv(string text)
    {
        var rows = new List<List<string>>();
        var row = new List<string>();
        var field = new StringBuilder();
        var quoted = false;
        var blank = true; // nothing but spaces in this field yet
        for (var i = 0; i < text.Length; i++)
        {
            var c = text[i];
            if (quoted)
            {
                if (c == '"' && i + 1 < text.Length && text[i + 1] == '"') { field.Append('"'); i++; }
                else if (c == '"') quoted = false;
                else field.Append(c);
            }
            else if (c == '"' && blank) { quoted = true; blank = false; } // elsewhere it is just a quote mark (5" tube)
            else if (c == ',') { row.Add(field.ToString()); field.Clear(); blank = true; }
            else if (c is '\n' or '\r')
            {
                if (c == '\r' && i + 1 < text.Length && text[i + 1] == '\n') i++;
                row.Add(field.ToString()); field.Clear();
                rows.Add(row); row = new(); blank = true;
            }
            else { field.Append(c); blank &= char.IsWhiteSpace(c); }
        }
        if (field.Length > 0 || row.Count > 0) { row.Add(field.ToString()); rows.Add(row); }
        return rows;
    }
}
