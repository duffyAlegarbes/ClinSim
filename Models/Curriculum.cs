namespace ClinSim.Models;

/// <summary>
/// The BSN program outcomes of CHED CMO No. 15, s. 2017, used by the curriculum map (Phase 26).
/// The wording is taken from the list nursing schools publish (Saint Joseph College, College of Nursing, "based on
/// CMO 15 series of 2017"), because the order itself could not be downloaded.
/// TODO(faculty): check the wording and numbering against the order.
/// </summary>
public static class ProgramOutcome
{
    public static readonly IReadOnlyList<(string Id, string Text)> All = new[]
    {
        ("PO1", "Apply knowledge of physical, social, natural and health sciences, and humanities in the practice of nursing."),
        ("PO2", "Provide safe, appropriate and holistic care to individuals, families, population group and community utilizing nursing process."),
        ("PO3", "Apply guidelines and principles of evidence-based practice in the delivery of care."),
        ("PO4", "Practice nursing in accordance with existing laws, legal, ethical and moral principles."),
        ("PO5", "Communicate effectively in speaking, writing and presenting using culturally-appropriate language."),
        ("PO6", "Document to include reporting up-to-date client care accurately and comprehensively."),
        ("PO7", "Work effectively in collaboration with inter-, intra-, and multidisciplinary and multi-cultural teams."),
        ("PO8", "Practice beginning management and leadership skills in the delivery of client care using a system approach."),
        ("PO9", "Conduct research with an experienced researcher."),
        ("PO10", "Engage in lifelong learning with a passion to keep current with national and global developments in general, and nursing and health development in particular."),
        ("PO11", "Demonstrate responsible citizenship and pride of being a Filipino."),
        ("PO12", "Apply techno-intelligent care systems."),
        ("PO13", "Adopt the nursing core values."),
        ("PO14", "Apply entrepreneurial skills."),
    };

    /// <summary>What every case practises after the bedside part, whatever its objectives are.</summary>
    public static readonly IReadOnlyList<(string Work, string[] Outcomes, string[] KeyAreas)> EveryCase = new[]
    {
        ("FDAR charting during the case", new[] { "PO6" }, new[] { "Record management" }),
        ("Nursing care plan", new[] { "PO2", "PO3" }, new[] { "Safe and quality nursing care" }),
        ("ISBAR handoff", new[] { "PO5", "PO7" }, new[] { "Communication", "Collaboration and teamwork" }),
        ("Debrief and reflection", new[] { "PO10" }, new[] { "Personal and professional development" }),
    };
}
