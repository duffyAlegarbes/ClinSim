namespace ClinSim.Models;

// Mode 1: Escape Room Puzzle Lock
public class EscapeRoomPuzzle
{
    public int StepNumber { get; set; }
    public string DoorName { get; set; } = string.Empty;
    public string ClinicalScenario { get; set; } = string.Empty;
    public string ClueArtifact { get; set; } = string.Empty;
    public List<string> Options { get; set; } = new();
    public int CorrectOptionIndex { get; set; }
    public string Rationale { get; set; } = string.Empty;
    public bool IsUnlocked { get; set; } = false;
}

// Mode 2: Branching "What Would You Do?"
public class BranchingDecision
{
    public string CurrentScenario { get; set; } = string.Empty;
    public string PatientVitalBadge { get; set; } = string.Empty;
    public string OptionA { get; set; } = string.Empty;
    public string OptionB { get; set; } = string.Empty;
    public string ConsequenceA { get; set; } = string.Empty;
    public string ConsequenceB { get; set; } = string.Empty;
    public bool IsAOptimal { get; set; } = true;
}

// Mode 3: Ward Rounds Triage Patient
public class TriagePatient
{
    public string Id { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public int Age { get; set; }
    public string ChiefComplaint { get; set; } = string.Empty;
    public string VitalsPreview { get; set; } = string.Empty;
    public int CorrectPriorityRank { get; set; } // 1 (Highest/ABC critical) to 4 (Stable)
    public int? StudentAssignedRank { get; set; } = null;
    public string TriageRationale { get; set; } = string.Empty;
}