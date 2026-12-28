using System.Text;
using System.Text.RegularExpressions;
using ClinSim.Models;

namespace ClinSim.Services;

public sealed record QuizImport(List<QuizItem> Items, List<string> Skipped);

/// <summary>
/// Reads question files an instructor already owns: Moodle GIFT, Aiken, and CSV. Only choice and true/false questions
/// are supported; anything else is reported, never dropped silently. These formats rarely hold a reference, so the
/// quiz check asks for what is missing afterwards.
/// </summary>
public static partial class QuizFiles
{
    public static readonly string[] CsvColumns = { "stem", "options", "correct", "rationale", "reference", "npArea", "competency", "keyArea", "difficulty" };

    public static QuizImport Read(string text, string fileName)
    {
        text = text.TrimStart('﻿').Replace("\r\n", "\n").Replace('\r', '\n');
        if (fileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase)) return Csv(text);
        return AikenAnswer().IsMatch(text) ? Aiken(text) : Gift(text);
    }

    // ---------- Aiken: stem line(s), "A. option" lines, "ANSWER: B" ----------

    private static QuizImport Aiken(string text)
    {
        var result = new QuizImport(new(), new());
        var stem = new List<string>();
        var options = new List<string>();
        foreach (var line in text.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0))
        {
            if (AikenAnswer().Match(line) is { Success: true } answer)
            {
                var index = char.ToUpperInvariant(answer.Groups[1].Value[0]) - 'A';
                if (stem.Count > 0 && options.Count >= 2 && index < options.Count)
                    result.Items.Add(Item(string.Join(" ", stem), options, new() { index }));
                else result.Skipped.Add(Short(stem.Count > 0 ? string.Join(" ", stem) : line));
                stem.Clear();
                options.Clear();
            }
            // "A. text" is an option only in order (A, then B...), so a stem may start with "A. ".
            else if (AikenOption().Match(line) is { Success: true } o && stem.Count > 0 && o.Groups[1].Value[0] - 'A' == options.Count) options.Add(o.Groups[2].Value.Trim());
            else if (options.Count > 0) options[^1] += " " + line;
            else stem.Add(line);
        }
        if (stem.Count > 0) result.Skipped.Add(Short(string.Join(" ", stem)));
        return result;
    }

    // ---------- GIFT ----------

    private static QuizImport Gift(string text)
    {
        var result = new QuizImport(new(), new());
        var body = string.Join("\n", text.Split('\n').Where(l => !l.TrimStart().StartsWith("//") && !l.TrimStart().StartsWith("$CATEGORY", StringComparison.OrdinalIgnoreCase)));
        foreach (var raw in GiftBreak().Split(body).Select(q => q.Trim()).Where(q => q.Length > 0))
        {
            var q = GiftTitle().Replace(Protect(raw), "").Trim();
            var open = q.IndexOf('{');
            var close = q.LastIndexOf('}');
            if (open < 0 || close < open) { result.Skipped.Add(Short(raw)); continue; }
            var answer = q[(open + 1)..close].Trim();
            var before = GiftFormat().Replace(q[..open], "").Trim();
            var after = q[(close + 1)..].Trim();
            var stem = Restore(after.Length > 0 && after is not ("." or "?") ? $"{before} _____ {after}" : before);
            var general = "";
            if (answer.IndexOf("####", StringComparison.Ordinal) is >= 0 and var g) (answer, general) = (answer[..g].Trim(), Restore(answer[(g + 4)..]).Trim());

            if (GiftTrueFalse().Match(answer) is { Success: true } tf)
            {
                var notes = tf.Groups[2].Value.Split('#', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                var item = Item(stem, new() { "True", "False" }, new() { tf.Groups[1].Value.StartsWith("T", StringComparison.OrdinalIgnoreCase) ? 0 : 1 }, "truefalse");
                item.Rationale = general.Length > 0 ? general : Restore(string.Join(" ", notes));
                result.Items.Add(item);
                continue;
            }
            // Matching (->), numeric (#) and short-answer (only "=") questions are not choice questions.
            var marks = GiftOption().Matches(answer);
            if (answer.StartsWith('#') || answer.Contains("->") || marks.Count < 2 || marks.All(m => m.Groups[1].Value == "=")) { result.Skipped.Add(Short(raw)); continue; }
            // With an "=" answer the question has one right option; a weight on another option is part credit, not a second answer.
            var single = marks.Any(m => m.Groups[1].Value == "=");
            var options = new List<string>();
            var correct = new List<int>();
            var why = new List<string>();
            foreach (Match m in marks)
            {
                var parts = m.Groups[2].Value.Split('#', 2);
                var value = parts[0].Trim();
                var weight = GiftWeight().Match(value);
                if (weight.Success) value = value[weight.Length..].Trim();
                var right = m.Groups[1].Value == "=" || (!single && weight.Success && double.TryParse(weight.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture, out var w) && w > 0);
                if (right) { correct.Add(options.Count); if (parts.Length > 1) why.Add(Restore(parts[1]).Trim()); }
                options.Add(Restore(value));
            }
            if (correct.Count == 0) { result.Skipped.Add(Short(raw)); continue; }
            var made = Item(stem, options, correct, correct.Count > 1 ? "multiple" : "single");
            made.Rationale = general.Length > 0 ? general : string.Join(" ", why);
            result.Items.Add(made);
        }
        return result;
    }

    // Escaped characters (\= \~ \# \{ \} \:) become private-use characters while parsing.
    private const string Special = "=~#{}:\\";
    private static string Protect(string s) => GiftEscape().Replace(s, m => ((char)(0xE000 + Special.IndexOf(m.Value[1]))).ToString());
    private static string Restore(string s)
    {
        var b = new StringBuilder(s.Replace("\\n", "\n"));
        for (var i = 0; i < Special.Length; i++) b.Replace((char)(0xE000 + i), Special[i]);
        return GiftTag().Replace(b.ToString(), "").Trim();
    }

    // ---------- CSV: header row; options separated by "|"; correct as numbers from 1 ("2" or "1|3") or letters ----------

    private static QuizImport Csv(string text)
    {
        var result = new QuizImport(new(), new());
        var rows = DeckFiles.ReadCsv(text);
        if (rows.Count == 0) return result;
        var header = rows[0].Select(h => h.Trim().ToLowerInvariant()).ToList();
        foreach (var row in rows.Skip(1).Where(r => r.Any(c => !string.IsNullOrWhiteSpace(c))))
        {
            string Cell(string name) => header.IndexOf(name.ToLowerInvariant()) is >= 0 and var i && i < row.Count ? row[i].Trim() : "";
            var options = Cell("options").Split('|', StringSplitOptions.TrimEntries).ToList();
            if (options.All(o => o.Length == 0)) options.Clear();
            var answers = Cell("correct").Split('|', ',', ';').Select(a => a.Trim()).Where(a => a.Length > 0).ToList();
            if (options.Count == 0 && answers is [var only] && (only.Equals("true", StringComparison.OrdinalIgnoreCase) || only.Equals("false", StringComparison.OrdinalIgnoreCase)))
            {
                options = new() { "True", "False" };
                answers = new() { only.Equals("true", StringComparison.OrdinalIgnoreCase) ? "1" : "2" };
            }
            var correct = answers.Select(a => int.TryParse(a, out var n) ? n - 1 : a.Length == 1 ? char.ToUpperInvariant(a[0]) - 'A' : -1).ToList();
            if (Cell("stem").Length == 0 || options.Count < 2 || correct.Count == 0 || correct.Any(c => c < 0 || c >= options.Count || options[c].Length == 0)) { result.Skipped.Add(Short(string.Join(", ", row))); continue; }
            // Empty options go only now, so the numbers in "correct" still point at the option they were written for.
            correct = correct.Select(c => options.Take(c).Count(o => o.Length > 0)).ToList();
            options.RemoveAll(o => o.Length == 0);
            if (options.Count < 2) { result.Skipped.Add(Short(string.Join(", ", row))); continue; }
            var tf = options is ["True", "False"];
            var item = Item(Cell("stem"), options, correct.Distinct().Order().ToList(), tf ? "truefalse" : correct.Count > 1 ? "multiple" : "single");
            (item.Rationale, item.Reference, item.Competency, item.KeyArea) = (Cell("rationale"), Cell("reference"), Cell("competency"), Cell("keyArea"));
            item.NpArea = PnleArea.All.Any(a => a.Id == Cell("npArea").ToUpperInvariant()) ? Cell("npArea").ToUpperInvariant() : "";
            if (Cell("difficulty").ToLowerInvariant() is "easy" or "moderate" or "difficult") item.Difficulty = Cell("difficulty").ToLowerInvariant();
            result.Items.Add(item);
        }
        return result;
    }

    private static QuizItem Item(string stem, List<string> options, List<int> correct, string kind = "single") =>
        new() { Stem = stem.Trim(), Options = new(options), Correct = correct, Kind = kind };

    private static string Short(string s) => s.Length > 80 ? s[..77].Replace('\n', ' ') + "..." : s.Replace('\n', ' ');

    [GeneratedRegex(@"^ANSWER:\s*([A-Z])\s*$", RegexOptions.IgnoreCase | RegexOptions.Multiline)] private static partial Regex AikenAnswer();
    [GeneratedRegex(@"^([A-Z])[.)]\s+(.+)$")] private static partial Regex AikenOption();
    [GeneratedRegex(@"\n[ \t]*\n(?![^{]*\})")] private static partial Regex GiftBreak();
    [GeneratedRegex(@"^::.*?::", RegexOptions.Singleline)] private static partial Regex GiftTitle();
    [GeneratedRegex(@"^\s*\[(html|markdown|plain|moodle)\]", RegexOptions.IgnoreCase)] private static partial Regex GiftFormat();
    [GeneratedRegex(@"^(T|F|TRUE|FALSE)\s*(#.*)?$", RegexOptions.IgnoreCase | RegexOptions.Singleline)] private static partial Regex GiftTrueFalse();
    [GeneratedRegex(@"([=~])([^=~]*)")] private static partial Regex GiftOption();
    [GeneratedRegex(@"^%(-?[\d.]+)%")] private static partial Regex GiftWeight();
    [GeneratedRegex(@"\\[=~#{}:\\]")] private static partial Regex GiftEscape();
    [GeneratedRegex(@"</?(p|b|i|em|strong|br|span|div|u|sub|sup)\b[^>]*>", RegexOptions.IgnoreCase)] private static partial Regex GiftTag();
}
