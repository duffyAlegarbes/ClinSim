using System.Timers;
using ClinSim.Models;

namespace ClinSim.Services;

public class PhysiologyEngine : IDisposable
{
    private readonly System.Timers.Timer _timer;
    private Condition _activeCondition = new();
    private readonly List<Intervention> _activeInterventions = new();
    private readonly List<SimEvent> _eventLog = new();

    public PatientVitals CurrentVitals { get; private set; } = new();
    public int ElapsedSeconds { get; private set; } = 0;
    public bool IsRunning { get; private set; } = false;
    public IReadOnlyList<SimEvent> EventLog => _eventLog.AsReadOnly();
    public IReadOnlyList<Intervention> ActiveInterventions => _activeInterventions.AsReadOnly();

    public event Action<PatientVitals>? OnVitalsUpdated;
    public event Action<SimEvent>? OnSimEventLogged;
    public event Action<int>? OnTick;

    public PhysiologyEngine()
    {
        _timer = new System.Timers.Timer(1000);
        _timer.Elapsed += HandleTimerTick;
    }

    public void InitializeScenario(Condition condition)
    {
        _timer.Stop();
        ElapsedSeconds = 0;
        _activeCondition = condition;
        _activeInterventions.Clear();
        _eventLog.Clear();

        CurrentVitals = new PatientVitals
        {
            HeartRate = condition.BaselineHeartRate,
            BloodPressureSystolic = condition.BaselineSystolicBp,
            BloodPressureDiastolic = condition.BaselineDiastolicBp,
            RespiratoryRate = condition.BaselineRespRate,
            OxygenSaturation = condition.BaselineOxygenSaturation,
            TemperatureCelsius = 37.4,
            WorkOfBreathing = "Tachypneic, severe accessory muscle use"
        };

        LogEvent("Milestone", $"Scenario initialized: {condition.Name}. Baseline SpO₂: {condition.BaselineOxygenSaturation}%, HR: {condition.BaselineHeartRate} bpm", "System", "Warning");
        Start();
    }

    public void Start()
    {
        if (!IsRunning)
        {
            IsRunning = true;
            _timer.Start();
        }
    }

    public void Pause()
    {
        if (IsRunning)
        {
            IsRunning = false;
            _timer.Stop();
        }
    }

    public void ApplyIntervention(Intervention intervention)
    {
        if (!_activeInterventions.Any(i => i.Id == intervention.Id))
        {
            _activeInterventions.Add(intervention);
            LogEvent("Action", $"Applied intervention: {intervention.Name}. Therapeutic onset curve initiated.", "Trainee", "Success");
        }
    }

    public void RemoveIntervention(string interventionId)
    {
        var item = _activeInterventions.FirstOrDefault(i => i.Id == interventionId);
        if (item != null)
        {
            _activeInterventions.Remove(item);
            LogEvent("Action", $"Discontinued intervention: {item.Name}. Physiological decay active.", "Trainee", "Warning");
        }
    }

    private void HandleTimerTick(object? sender, ElapsedEventArgs e) => Tick();

    /// <summary>Advances the simulation by one second. Called by the 1 Hz timer; tests call it directly.</summary>
    internal void Tick()
    {
        ElapsedSeconds++;

        // Calculate Target Vitals based on whether high-flow oxygen is active
        int targetSpo2 = _activeCondition.BaselineOxygenSaturation;
        int targetHr = _activeCondition.BaselineHeartRate;
        int targetRr = _activeCondition.BaselineRespRate;
        int targetSysBp = _activeCondition.BaselineSystolicBp;

        if (_activeInterventions.Any())
        {
            // The strongest intervention dictates the therapeutic ceiling
            var bestOxygen = _activeInterventions.OrderByDescending(i => i.TargetSpO2).First();
            targetSpo2 = bestOxygen.TargetSpO2;
            targetHr = bestOxygen.TargetHeartRate;
            targetRr = bestOxygen.TargetRespRate;
            targetSysBp = bestOxygen.TargetSystolicBp;
        }

        bool vitalsChanged = false;

        // 1. SpO2 response curve (+1% per second toward target)
        if (CurrentVitals.OxygenSaturation < targetSpo2)
        {
            CurrentVitals.OxygenSaturation = Math.Min(targetSpo2, CurrentVitals.OxygenSaturation + 1);
            vitalsChanged = true;
        }
        else if (CurrentVitals.OxygenSaturation > targetSpo2)
        {
            CurrentVitals.OxygenSaturation = Math.Max(targetSpo2, CurrentVitals.OxygenSaturation - 1);
            vitalsChanged = true;
        }

        // 2. Compensatory Heart Rate normalization (-2 bpm per second toward target)
        if (CurrentVitals.HeartRate > targetHr)
        {
            CurrentVitals.HeartRate = Math.Max(targetHr, CurrentVitals.HeartRate - 2);
            vitalsChanged = true;
        }
        else if (CurrentVitals.HeartRate < targetHr)
        {
            CurrentVitals.HeartRate = Math.Min(targetHr, CurrentVitals.HeartRate + 1);
            vitalsChanged = true;
        }

        // 3. Respiratory Rate settling (-1 /min every 2 seconds)
        if (ElapsedSeconds % 2 == 0)
        {
            if (CurrentVitals.RespiratoryRate > targetRr)
            {
                CurrentVitals.RespiratoryRate = Math.Max(targetRr, CurrentVitals.RespiratoryRate - 1);
                vitalsChanged = true;
            }
        }

        // 4. Systolic BP stabilization
        if (ElapsedSeconds % 3 == 0)
        {
            if (CurrentVitals.BloodPressureSystolic > targetSysBp)
            {
                CurrentVitals.BloodPressureSystolic = Math.Max(targetSysBp, CurrentVitals.BloodPressureSystolic - 1);
                vitalsChanged = true;
            }
        }

        // Milestone event when SpO2 reaches safe threshold (>= 95%)
        if (CurrentVitals.OxygenSaturation >= 95 && targetSpo2 >= 95 && !_eventLog.Any(ev => ev.Description.Contains("stabilized")))
        {
            LogEvent("Milestone", $"Target saturation achieved: SpO₂ {CurrentVitals.OxygenSaturation}%. Patient work of breathing easing.", "PhysiologyEngine", "Success");
        }

        OnTick?.Invoke(ElapsedSeconds);
        if (vitalsChanged)
        {
            OnVitalsUpdated?.Invoke(CurrentVitals);
        }
    }

    public void LogEvent(string type, string description, string source, string severity)
    {
        var simEvent = new SimEvent
        {
            TimestampSeconds = ElapsedSeconds,
            EventType = type,
            Description = description,
            SourceEntity = source,
            Severity = severity
        };
        _eventLog.Insert(0, simEvent); // Newest at top
        OnSimEventLogged?.Invoke(simEvent);
    }

    public void Dispose()
    {
        _timer.Stop();
        _timer.Dispose();
    }

    public ClinicalScoreBreakdown ScoreBreakdown { get; set; } = new();
    public string SelectedDiagnosisId { get; set; } = string.Empty;
    public int QuestionsAskedCount { get; set; } = 0;
    public int ExamsPerformedCount { get; set; } = 0;
    public int OrdersPlacedCount { get; set; } = 0;

    public void RecordInterviewQuestion(string questionText, string answer)
    {
        QuestionsAskedCount++;
        LogEvent("Action", $"Interviewed patient: \"{questionText}\" → \"{answer}\"", "Trainee", "Normal");
    }

    public void RecordExamAction(string actionName, string finding)
    {
        ExamsPerformedCount++;
        LogEvent("Action", $"Physical exam: {actionName} → Revealed: {finding}", "Trainee", "Success");
    }

    public void RecordDiagnosticOrder(string testName, string result)
    {
        OrdersPlacedCount++;
        LogEvent("Action", $"Ordered STAT diagnostic: {testName} → Result: {result}", "Trainee", "Normal");
    }

    public void SelectDifferential(string diagnosisId, bool isCorrect, string rationale)
    {
        SelectedDiagnosisId = diagnosisId;
        if (isCorrect)
        {
            LogEvent("Milestone", $"Accurate primary diagnosis selected: {diagnosisId}. {rationale}", "Trainee", "Success");
        }
        else
        {
            LogEvent("SafetyAlert", $"Incorrect diagnosis selected: {diagnosisId}. Penalty applied.", "Trainee", "Warning");
            ScoreBreakdown.PrioritizeHypothesesScore = Math.Max(0, ScoreBreakdown.PrioritizeHypothesesScore - 8);
        }
    }
}