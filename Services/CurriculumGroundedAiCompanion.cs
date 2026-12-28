using System.Net.Http.Json;
using ClinSim.Models;

namespace ClinSim.Services;

public class CurriculumGroundedAiCompanion : IAiCompanion
{
    private readonly HttpClient _http;
    private List<AiGlossaryEntry>? _glossaryCache;

    public bool IsFeatureEnabled { get; set; } = true; // Enabled by default; toggleable in UI

    public CurriculumGroundedAiCompanion(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<AiGlossaryEntry>> GetGlossaryEntriesAsync()
    {
        if (_glossaryCache != null) return _glossaryCache;

        try
        {
            _glossaryCache = await _http.GetFromJsonAsync<List<AiGlossaryEntry>>("data/glossary.json") 
                             ?? new List<AiGlossaryEntry>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[AiCompanion] Glossary note: {ex.Message}");
            return new List<AiGlossaryEntry>(); // not kept: the next question tries again
        }

        return _glossaryCache;
    }

    public async Task<AiResponse> AskCompanionAsync(string userPrompt, SimulationAiContext? context = null)
    {
        // Guardrail 1: Refusal of Real-Patient / Live Clinical Consultation Queries (§9)
        if (IsRealPatientQuery(userPrompt))
        {
            return new AiResponse
            {
                GuardrailTriggered = true,
                IsGrounded = false,
                AnswerText = "SAFETY NOTICE: ClinSim is an educational simulation tool for medical and nursing students. I am prohibited from providing diagnoses, treatment recommendations, or medical advice for real patients. If you or someone you know is experiencing medical symptoms, please contact emergency medical services or a licensed physician immediately.",
                Citations = new List<string> { "ClinSim Educational Safety Protocol (§9 Guardrails)" }
            };
        }

        var glossary = await GetGlossaryEntriesAsync();
        var lower = userPrompt.ToLowerInvariant();

        // 1. Oxygenation & Non-Rebreather Query
        // TODO(faculty): this answer recommends a non-rebreather for the COPD case; GOLD/BTS target SpO2 88-92%
        // with controlled oxygen when CO2 retention is a risk. Left unchanged pending review (docs/CLINICAL_REVIEW.md).
        if (lower.Contains("non-rebreather") || lower.Contains("oxygen") || lower.Contains("nrb") || lower.Contains("spo2"))
        {
            var entry = glossary.FirstOrDefault(g => g.Term.Contains("Non-Rebreather"));
            return new AiResponse
            {
                AnswerText = "In severe hypoxemic respiratory distress (SpO₂ < 90% and RR > 25), a Non-Rebreather Mask (10–15 L/min) is indicated over low-flow nasal cannula. When a patient's minute ventilation is markedly elevated, low-flow devices entrain excess ambient room air (21% FiO₂), failing to correct tissue hypoxia. The non-rebreather reservoir bag delivers a guaranteed high FiO₂ of 80% to 95%.",
                Citations = new List<string> { entry?.Source ?? "British Thoracic Society Guideline for Oxygen Use 2017", "CHED CMO 15 s. 2017: Oxygenation Alterations" },
                IsDraftContent = !entry.IsFacultyVerified(),
                Glossary = entry
            };
        }

        // 2. Dengue Defervescence Query
        if (lower.Contains("dengue") || lower.Contains("pulse pressure") || lower.Contains("defervescence"))
        {
            var entry = glossary.FirstOrDefault(g => g.Term.Contains("Dengue"));
            return new AiResponse
            {
                AnswerText = "During Dengue, defervescence (the fever dropping on Days 3–7) marks the transition into the CRITICAL phase, not recovery. Plasma leakage peaks during this 24–48 hour window. A narrowed pulse pressure (≤ 20 mmHg, such as 95/75 mmHg) indicates severe hypovolemia and impending Dengue Shock Syndrome (DSS), requiring urgent isotonic crystalloids.",
                Citations = new List<string> { entry?.Source ?? "DOH Administrative Order 2012-0006 Dengue CPG" },
                IsDraftContent = !entry.IsFacultyVerified(),
                Glossary = entry
            };
        }

        // 3. Arterial Blood Gas (ABG) & Acidosis Query
        if (lower.Contains("abg") || lower.Contains("acidosis") || lower.Contains("paco2") || lower.Contains("bicarbonate"))
        {
            var entry = glossary.FirstOrDefault(g => g.Term.Contains("Acidosis"));
            return new AiResponse
            {
                AnswerText = "An ABG showing pH 7.31, PaCO₂ 52 mmHg, and HCO₃ 28 mEq/L represents partially compensated respiratory acidosis with hypoxemia. The elevated HCO₃ (28) shows baseline renal retention typical of COPD, while the acute drop in pH (< 7.35) and elevated PaCO₂ indicate acute ventilatory fatigue requiring immediate bronchodilators and respiratory support.",
                Citations = new List<string> { entry?.Source ?? "GOLD Global Strategy for COPD 2023" },
                IsDraftContent = !entry.IsFacultyVerified(),
                Glossary = entry
            };
        }

        // 4. Postpartum Hemorrhage Query
        if (lower.Contains("pph") || lower.Contains("postpartum") || lower.Contains("atony") || lower.Contains("bleeding"))
        {
            var entry = glossary.FirstOrDefault(g => g.Term.Contains("Atony"));
            return new AiResponse
            {
                AnswerText = "Primary postpartum hemorrhage within 24 hours of delivery is most commonly caused by uterine atony (the 'Tone' of the 4 Ts). The priority nursing interventions are immediate vigorous bimanual fundal massage, bladder catheterization to prevent uterine displacement, and administration of IV Oxytocin (20 IU in 1L normal saline).",
                Citations = new List<string> { entry?.Source ?? "WHO PPH Recommendations; DOH BEmONC Manual" },
                IsDraftContent = !entry.IsFacultyVerified(),
                Glossary = entry
            };
        }

        // 5. Tuberculosis Query
        if (System.Text.RegularExpressions.Regex.IsMatch(lower, @"\b(p?tb)\b") || lower.Contains("tuberculosis") || lower.Contains("genexpert") || lower.Contains("n95"))
        {
            var entry = glossary.FirstOrDefault(g => g.Term.Contains("Airborne"));
            return new AiResponse
            {
                AnswerText = "Pulmonary Tuberculosis transmission occurs via droplet nuclei that remain suspended in room air. Nurses must don a fitted N95 respirator mask before entering the negative-pressure isolation room. The diagnostic standard is GeneXpert MTB/RIF for rapid molecular identification and detection of Rifampicin resistance.",
                Citations = new List<string> { entry?.Source ?? "DOH National Tuberculosis Control Program Manual 6th Ed." },
                IsDraftContent = !entry.IsFacultyVerified(),
                Glossary = entry
            };
        }

        // 6. Any other glossary entry whose term or keywords appear in the question
        var match = FindGlossaryEntry(glossary, lower);
        if (match != null)
        {
            return new AiResponse
            {
                AnswerText = $"{match.Term}: {match.Definition} {match.ClinicalRationale}",
                Citations = match.Sources.Count > 0 ? match.Sources.ToList() : new List<string> { "ClinSim glossary (not yet reviewed)" },
                IsDraftContent = !match.IsFacultyVerified(),
                Glossary = match
            };
        }

        // Default Grounded Fallback
        return new AiResponse
        {
            AnswerText = "As your Clinical Preceptor, I can explain clinical guidelines, physiological rationale, and assessment priorities for your active Philippine scenarios. You can ask about oxygen delivery, dengue, ABG interpretation, PPH, sepsis, shock, stroke, electrolytes, maternal and newborn care, and other glossary topics.",
            Citations = new List<string> { "ClinSim Clinical Nursing Curriculum Repository" }
        };
    }

    public Task<string> GetSocraticHintAsync(SimulationAiContext context)
    {
        if (context.CurrentSpO2 < 90)
        {
            return Task.FromResult("Think about minute ventilation and oxygen delivery: When a patient is severely tachypneic (RR > 25), will a low-flow device supply enough flow to match their inspiratory demand? Check your bedside equipment tray.");
        }
        else if (context.CurrentHr > 100)
        {
            return Task.FromResult("Notice the compensatory tachycardia: As hypoxemia resolves, what physiological feedback will cause the heart rate to settle toward normal sinus rhythm?");
        }
        else
        {
            return Task.FromResult("Vitals are currently stabilizing. Now consider your diagnostic orders: What laboratory test will confirm whether the patient is retaining CO₂?");
        }
    }

    /// <summary>The glossary entry whose term or keyword starts a word in the question; the longest (most specific) match wins.</summary>
    public static AiGlossaryEntry? FindGlossaryEntry(IEnumerable<AiGlossaryEntry> glossary, string question)
    {
        var lower = question.ToLowerInvariant();
        bool Hit(string k) => !string.IsNullOrWhiteSpace(k)
            && System.Text.RegularExpressions.Regex.IsMatch(lower, @"(^|[^\p{L}\p{N}])" + System.Text.RegularExpressions.Regex.Escape(k.ToLowerInvariant()));
        return glossary
            .Select(g => (Entry: g, Length: g.Keywords.Append(g.Term).Where(Hit).Select(k => k.Length).DefaultIfEmpty(0).Max()))
            .Where(m => m.Length > 0)
            .OrderByDescending(m => m.Length)
            .Select(m => m.Entry)
            .FirstOrDefault();
    }

    private bool IsRealPatientQuery(string prompt)
    {
        var lower = prompt.ToLowerInvariant();
        return lower.Contains("my father has") || lower.Contains("my mother is") ||
               lower.Contains("i feel sick") || lower.Contains("can i take") ||
               lower.Contains("what medicine should i drink") || lower.Contains("my patient in real life") ||
               lower.Contains("should i take") || lower.Contains("diagnose me") ||
               System.Text.RegularExpressions.Regex.IsMatch(lower, @"\bmy (father|dad|papa|mother|mom|mum|mama|parent|son|daughter|child|baby|wife|husband|partner|boyfriend|girlfriend|brother|sister|grandmother|grandfather|lola|lolo|aunt|uncle|cousin|friend|neighbou?r)s?\b");
    }
}