using System.Globalization;

namespace ClinSim.Models;

/// <summary>Clinical content that a faculty member signs off: scenarios, glossary and anatomy entries.</summary>
public interface IReviewable
{
    /// <summary>"draft" or "reviewed". Kept in the data for readers; the badge uses <see cref="ContentReview.IsFacultyVerified"/>.</summary>
    string ReviewStatus { get; }
    /// <summary>Name (and credentials) of the faculty reviewer, or null.</summary>
    string? ReviewedBy { get; }
    /// <summary>Review date as yyyy-MM-dd, or null.</summary>
    string? ReviewedOn { get; }
    /// <summary>References the content is based on.</summary>
    List<string> Sources { get; }
    /// <summary>Open questions for the reviewer (TODO(faculty) notes), if any.</summary>
    string? ReviewNotes { get; }
}

public static class ContentReview
{
    /// <summary>
    /// "Faculty Verified" needs a named reviewer, a valid review date and at least one source
    /// (Phase 17). Anything else is shown as "Draft content".
    /// </summary>
    public static bool IsFacultyVerified(this IReviewable? content) =>
        content is not null
        && !string.IsNullOrWhiteSpace(content.ReviewedBy)
        && ReviewDate(content) is not null
        && content.Sources.Any(s => !string.IsNullOrWhiteSpace(s));

    public static DateOnly? ReviewDate(this IReviewable content) =>
        DateOnly.TryParseExact(content.ReviewedOn, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d : null;

    /// <summary>Splits a legacy "a; b" source string into a list.</summary>
    public static List<string> SplitSources(string? value) =>
        (value ?? string.Empty).Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
}
