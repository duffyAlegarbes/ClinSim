using ClinSim.Models;

namespace ClinSim.Services;

public class SpacedRepetitionService
{
    private readonly List<Flashcard> _deck = new();

    public SpacedRepetitionService()
    {
        SeedInitialPhilippineCards();
    }

    private void SeedInitialPhilippineCards()
    {
        _deck.Add(new Flashcard
        {
            Front = "In acute COPD exacerbation with SpO₂ < 90% and tachypnea, why is a Non-Rebreather preferred over a standard 2L Nasal Cannula?",
            Back = "A 2L nasal cannula provides only 28% FiO₂. When a patient's minute ventilation is markedly elevated (RR 28), excess ambient air is entrained, failing to reverse life-threatening hypoxemia. A non-rebreather mask with an inflated reservoir bag provides 80–95% FiO₂.",
            Category = "Oxygenation",
            SourceCaseLink = "Acute Respiratory Distress"
        });

        _deck.Add(new Flashcard
        {
            Front = "What pulse pressure value indicates impending shock during the critical defervescence phase of Dengue Fever?",
            Back = "A narrowed pulse pressure of ≤ 20 mmHg (e.g., 90/75 mmHg) or hypotension for age indicates severe plasma leakage and impending Dengue Shock Syndrome (DSS), requiring urgent isotonic crystalloid resuscitation.",
            Category = "Fluid & Electrolyte",
            SourceCaseLink = "Dengue with Warning Signs"
        });

        _deck.Add(new Flashcard
        {
            Front = "Interpret this Room-Air ABG: pH 7.31, PaCO₂ 52 mmHg, PaO₂ 58 mmHg, HCO₃ 28 mEq/L.",
            Back = "Partially compensated acute-on-chronic respiratory acidosis with moderate-to-severe hypoxemia. The elevated HCO₃ (28) shows baseline renal compensation, while pH < 7.35 and PaCO₂ 52 indicate acute ventilatory fatigue.",
            Category = "Acid-Base Balance",
            SourceCaseLink = "Acute Respiratory Distress"
        });

        _deck.Add(new Flashcard
        {
            Front = "What is the primary rapid diagnostic test recommended by the Philippine DOH National TB Control Program for pulmonary tuberculosis?",
            Back = "GeneXpert MTB/RIF assay. It simultaneously identifies Mycobacterium tuberculosis and detects Rifampicin resistance within 2 hours.",
            Category = "Infectious Disease",
            SourceCaseLink = "Pulmonary Tuberculosis"
        });
    }

    /// <summary>Every card in the deck (due or not).</summary>
    public IReadOnlyList<Flashcard> GetAllCards() => _deck;

    public List<Flashcard> GetDueCards() => _deck.Where(c => c.IsDue).ToList();

    public int GetDueCount() => _deck.Count(c => c.IsDue);

    public void ReviewCard(string cardId, int grade)
    {
        var card = _deck.FirstOrDefault(c => c.Id == cardId);
        card?.ProcessReview(grade);
    }

    public void AddMissedCard(string front, string back, string caseTitle)
    {
        _deck.Insert(0, new Flashcard
        {
            Front = front,
            Back = back,
            Category = "Remediation",
            SourceCaseLink = caseTitle,
            DueDate = DateTime.UtcNow // Immediately due for review
        });
    }
}