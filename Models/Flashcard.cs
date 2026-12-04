namespace ClinSim.Models;

public class Flashcard
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Front { get; set; } = string.Empty;
    public string Back { get; set; } = string.Empty;
    public string Category { get; set; } = "Physiological Integrity";
    public string SourceCaseLink { get; set; } = "Respiratory Distress";
    
    // SuperMemo SM-2 Parameters
    public double EaseFactor { get; set; } = 2.5; // Default 2.5
    public int IntervalDays { get; set; } = 0;
    public int Repetitions { get; set; } = 0;
    public DateTime DueDate { get; set; } = DateTime.UtcNow;

    public bool IsDue => DateTime.UtcNow >= DueDate;

    public void ProcessReview(int grade) // Grade: 0 (Blackout), 3 (Good), 5 (Easy)
    {
        // SM-2 Ease Factor calculation: EF' = EF + (0.1 - (5 - grade) * (0.08 + (5 - grade) * 0.02))
        EaseFactor = Math.Max(1.3, EaseFactor + (0.1 - (5 - grade) * (0.08 + (5 - grade) * 0.02)));

        if (grade < 3)
        {
            Repetitions = 0;
            IntervalDays = 1;
        }
        else
        {
            Repetitions++;
            if (Repetitions == 1)
                IntervalDays = 1;
            else if (Repetitions == 2)
                IntervalDays = 6;
            else
                IntervalDays = (int)Math.Round(IntervalDays * EaseFactor);
        }

        DueDate = DateTime.UtcNow.AddDays(IntervalDays);
    }
}