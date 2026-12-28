using System.Text.RegularExpressions;

namespace ClinSim.Services;

/// <summary>One piece of a cloze card: plain text, a hidden deletion (shown as [...] or its hint), or a revealed answer.</summary>
public sealed record ClozePart(string Text, ClozePartKind Kind);

public enum ClozePartKind { Text, Blank, Answer }

/// <summary>
/// Cloze deletions in the Anki style: <c>{{c1::answer}}</c> or <c>{{c1::answer::hint}}</c>. A card for deletion n
/// hides every deletion numbered n and shows the others as plain text.
/// </summary>
public static partial class Cloze
{
    [GeneratedRegex(@"\{\{c([0-9]{1,4})::(.*?)(?:::(.*?))?\}\}", RegexOptions.Singleline)]
    private static partial Regex Pattern();

    /// <summary>The deletion numbers used in the text, in order.</summary>
    public static IReadOnlyList<int> Indices(string text) =>
        Pattern().Matches(text ?? "").Select(m => int.Parse(m.Groups[1].Value)).Where(i => i > 0).Distinct().Order().ToList();

    /// <summary>The card for deletion <paramref name="index"/>: hidden (question) or revealed (answer).</summary>
    public static IReadOnlyList<ClozePart> Parts(string text, int index, bool reveal)
    {
        var parts = new List<ClozePart>();
        var at = 0;
        foreach (Match m in Pattern().Matches(text ?? ""))
        {
            if (m.Index > at) parts.Add(new(text![at..m.Index], ClozePartKind.Text));
            var n = int.Parse(m.Groups[1].Value);
            var answer = m.Groups[2].Value;
            var hint = m.Groups[3].Success && m.Groups[3].Value.Length > 0 ? m.Groups[3].Value : "...";
            parts.Add(n != index ? new(answer, ClozePartKind.Text)
                : reveal ? new(answer, ClozePartKind.Answer)
                : new($"[{hint}]", ClozePartKind.Blank));
            at = m.Index + m.Length;
        }
        if (at < (text?.Length ?? 0)) parts.Add(new(text![at..], ClozePartKind.Text));
        return parts;
    }

    /// <summary>Plain text of a card side (for lists, search and CSV).</summary>
    public static string Plain(string text, int index, bool reveal) => string.Concat(Parts(text, index, reveal).Select(p => p.Text));
}
