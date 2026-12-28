using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using ClinSim.Models;

namespace ClinSim.Services;

public class ScenarioProvider
{
    /// <summary>The case the Simulation page runs (and the dashboard hero shows).</summary>
    public const string ActiveScenarioId = "respiratory-distress";

    /// <summary>
    /// Cases whose simulation is built: since case engine v2 (Batch 2, Phase 21) every case has its own
    /// states and actions in data/cases/, so every scenario file is playable.
    /// </summary>
    public static IReadOnlySet<string> PlayableScenarioIds => _playable ??=
        new HashSet<string>(ScenarioFiles.Select(f => f[..^".json".Length]), StringComparer.OrdinalIgnoreCase);

    private static HashSet<string>? _playable;

    public static bool IsPlayable(string? id) => id != null && (PlayableScenarioIds.Contains(id) || ContentService.IsAuthoredCase(id));

    private readonly HttpClient _http;
    private readonly ContentService? _content;
    private List<Scenario>? _cachedScenarios;

    internal static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    internal static readonly string[] ScenarioFiles = new[]
    {
        "respiratory-distress.json",
        "dengue-warning-signs.json",
        "pulmonary-tuberculosis.json",
        "postpartum-hemorrhage.json",
        "leptospirosis-flood.json",
        "hypertensive-urgency.json",
        "hypoglycemia-t2dm.json",
        "acute-gastroenteritis.json",
        "pediatric-asthma.json",
        "community-acquired-pneumonia.json"
    };

    public ScenarioProvider(HttpClient http, ContentService? content = null)
    {
        _http = http;
        _content = content;
    }

    /// <summary>The built-in cases, then the instructors' reviewed cases. Not the case being previewed or assigned.</summary>
    public async Task<List<Scenario>> GetScenariosAsync()
    {
        var builtIn = await GetBuiltInAsync();
        if (_content == null) return builtIn;
        return builtIn.Concat((await _content.CasesAsync()).Select(c => c.Scenario).Where(s => s.Id.StartsWith(ContentService.CasePrefix, StringComparison.Ordinal))).ToList();
    }

    private async Task<List<Scenario>> GetBuiltInAsync()
    {
        if (_cachedScenarios != null && _cachedScenarios.Any())
            return _cachedScenarios;

        var list = new List<Scenario>();

        foreach (var file in ScenarioFiles)
        {
            try
            {
                var scenario = await _http.GetFromJsonAsync<Scenario>($"data/scenarios/{file}", JsonOptions);
                if (scenario != null && !string.IsNullOrEmpty(scenario.Title))
                {
                    list.Add(scenario);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ScenarioProvider] Notice loading {file}: {ex.Message}");
            }
        }

        // Guaranteed fallback so library is never blank
        if (!list.Any())
        {
            list = GetFallbackScenarios();
        }

        // Keep only a complete list: after a failed download the missing cases are asked for again next time.
        if (list.Count == ScenarioFiles.Length) _cachedScenarios = list;
        return list;
    }

    /// <summary>The case with this id. An unknown id gives the first case, except an instructor's case that was taken back, or a built-in case whose file could not be loaded: null, never another patient.</summary>
    public async Task<Scenario?> GetScenarioByIdAsync(string id)
    {
        if (ContentService.IsAuthoredCase(id))
            return _content == null ? null : (await _content.CasesAsync()).FirstOrDefault(c => c.Scenario.Id == id)?.Scenario;
        var all = await GetBuiltInAsync();
        return all.FirstOrDefault(s => string.Equals(s.Id, id, StringComparison.OrdinalIgnoreCase))
               ?? (IsPlayable(id) ? null : all.FirstOrDefault());
    }

    private List<Scenario> GetFallbackScenarios()
    {
        return new List<Scenario>
        {
            new() {
                Id = "respiratory-distress",
                Title = "Acute Respiratory Distress (COPD Exacerbation)",
                Category = ScenarioCategory.Emergency,
                PrimaryOrganSystem = "respiratory",
                Difficulty = DifficultyLevel.Intermediate,
                EstimatedDurationMinutes = 10,
                Source = "Philippine Practice Guidelines for COPD 2021; AHA ACLS 2020",
                ReviewStatus = "draft",
                CurriculumTags = new() { "CMO 15 s. 2017: Oxygenation Alterations", "PNLE: Physiological Integrity" },
                Description = "A 58-year-old female presents with severe tachypnea (RR 28), audible wheezes, and room-air hypoxemia (SpO₂ 89%).",
                Patient = new Patient {
                    FullName = "Maria Santos",
                    Age = 58,
                    Gender = "Female",
                    BedLocation = "ED Bed 03",
                    ChiefComplaint = "Severe shortness of breath, chest tightness, unable to complete sentences.",
                    MedicalHistory = "COPD, 25 pack-year smoking history, Hypertension.",
                    Vitals = new PatientVitals { BloodPressureSystolic = 150, BloodPressureDiastolic = 95, HeartRate = 112, RespiratoryRate = 28, OxygenSaturation = 89 }
                },
                Objectives = new() { "Recognize hypoxemia < 90%", "Apply Non-Rebreather 15 L/min", "Target SpO₂ 94–98%" }
            },
            new() {
                Id = "dengue-warning-signs",
                Title = "Dengue with Warning Signs",
                Category = ScenarioCategory.Emergency,
                Difficulty = DifficultyLevel.Advanced,
                EstimatedDurationMinutes = 15,
                Source = "DOH Clinical Practice Guidelines for Dengue (AO 2012-0006)",
                ReviewStatus = "draft",
                CurriculumTags = new() { "CMO 15 s. 2017: Communicable Diseases", "PNLE: Fluid Imbalance" },
                Description = "A 21-year-old student on Day 4 of illness with defervescence, severe abdominal pain, and narrow pulse pressure (20 mmHg).",
                Patient = new Patient {
                    FullName = "Joshua Ramos",
                    Age = 21,
                    Gender = "Male",
                    BedLocation = "ED Bed 07",
                    ChiefComplaint = "Persistent epigastric pain, spontaneous epistaxis, postural dizziness.",
                    MedicalHistory = "Prior Dengue infection 3 years ago.",
                    Vitals = new PatientVitals { BloodPressureSystolic = 95, BloodPressureDiastolic = 75, HeartRate = 118, RespiratoryRate = 24, OxygenSaturation = 96 }
                },
                Objectives = new() { "Recognize defervescence danger window", "Detect narrowed pulse pressure <= 20 mmHg", "Initiate isotonic crystalloids" }
            },
            new() {
                Id = "pulmonary-tuberculosis",
                Title = "Pulmonary Tuberculosis (PTB) with Hemoptysis",
                Category = ScenarioCategory.ClinicalAssessment,
                Difficulty = DifficultyLevel.Intermediate,
                EstimatedDurationMinutes = 12,
                Source = "DOH National TB Control Program Manual 6th Ed.",
                ReviewStatus = "draft",
                CurriculumTags = new() { "CMO 15 s. 2017: Airborne Infection Control", "PNLE: Safe & Quality Care" },
                Description = "A 44-year-old worker with 4 weeks productive cough, night sweats, and 1 tablespoon bright red blood.",
                Patient = new Patient {
                    FullName = "Danilo Cruz",
                    Age = 44,
                    Gender = "Male",
                    BedLocation = "Isolation Room 02",
                    ChiefComplaint = "Chronic cough with bright red blood.",
                    MedicalHistory = "Heavy smoker, informal settlement resident.",
                    Vitals = new PatientVitals { BloodPressureSystolic = 110, BloodPressureDiastolic = 70, HeartRate = 92, RespiratoryRate = 22, OxygenSaturation = 93 }
                },
                Objectives = new() { "Don N95 particulate respirator", "Auscultate apical crepitations", "Order GeneXpert MTB/RIF" }
            },
            new() {
                Id = "postpartum-hemorrhage",
                Title = "Postpartum Hemorrhage (PPH) — Uterine Atony",
                Category = ScenarioCategory.Emergency,
                Difficulty = DifficultyLevel.Advanced,
                EstimatedDurationMinutes = 12,
                Source = "WHO Recommendations on PPH 2018; DOH BEmONC Manual",
                ReviewStatus = "draft",
                CurriculumTags = new() { "CMO 15 s. 2017: Maternal & Child Nursing (NCM 107)", "PNLE: Maternal Health" },
                Description = "A 28-year-old multipara delivers a 4.1 kg infant with sudden persistent bleeding > 700 mL and a boggy fundus.",
                Patient = new Patient {
                    FullName = "Rosario Mercado",
                    Age = 28,
                    Gender = "Female",
                    BedLocation = "Delivery Suite 02",
                    ChiefComplaint = "Heavy vaginal bleeding, dizziness, blurred vision.",
                    MedicalHistory = "G3P3, prolonged labor (14 hrs).",
                    Vitals = new PatientVitals { BloodPressureSystolic = 88, BloodPressureDiastolic = 55, HeartRate = 124, RespiratoryRate = 24, OxygenSaturation = 95 }
                },
                Objectives = new() { "Identify uterine atony (Tone)", "Perform bimanual fundal massage", "Administer Oxytocin 20U IV" }
            },
            new() {
                Id = "leptospirosis-flood",
                Title = "Leptospirosis following Typhoon Inundation",
                Category = ScenarioCategory.ClinicalAssessment,
                Difficulty = DifficultyLevel.Intermediate,
                EstimatedDurationMinutes = 10,
                Source = "DOH Clinical Practice Guidelines for Leptospirosis 2020",
                ReviewStatus = "draft",
                CurriculumTags = new() { "CMO 15 s. 2017: Disaster Nursing & Epidemiology", "PNLE: Physiological Integrity" },
                Description = "A 36-year-old tricycle driver with severe calf pain, conjunctival suffusion, and oliguria 8 days post-flood.",
                Patient = new Patient {
                    FullName = "Nestor Bautista",
                    Age = 36,
                    Gender = "Male",
                    BedLocation = "Medical Ward Bed 11",
                    ChiefComplaint = "Intense calf pain, high fever, tea-colored urine, yellowish sclera.",
                    MedicalHistory = "Waded in floodwaters with open abrasions.",
                    Vitals = new PatientVitals { BloodPressureSystolic = 105, BloodPressureDiastolic = 68, HeartRate = 108, RespiratoryRate = 20, OxygenSaturation = 96 }
                },
                Objectives = new() { "Identify Weil's disease triad", "Differentiate conjunctival suffusion", "Administer IV Penicillin G" }
            }
        };
    }
}