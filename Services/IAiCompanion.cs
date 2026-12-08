using ClinSim.Models;

namespace ClinSim.Services;

public interface IAiCompanion
{
    bool IsFeatureEnabled { get; set; }
    Task<AiResponse> AskCompanionAsync(string userPrompt, SimulationAiContext? context = null);
    Task<string> GetSocraticHintAsync(SimulationAiContext context);
    Task<List<AiGlossaryEntry>> GetGlossaryEntriesAsync();
}