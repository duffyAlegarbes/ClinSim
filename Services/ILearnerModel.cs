using ClinSim.Models;

namespace ClinSim.Services;

public interface ILearnerModel
{
    LearnerProfile GetCurrentProfile();
    Task<List<WeakArea>> AnalyzeWeakAreasAsync();
    Task<List<PrescribedAction>> GeneratePrescribedActionsAsync();
    void IngestEventLog(IReadOnlyList<SimEvent> events, string caseTitle);
}