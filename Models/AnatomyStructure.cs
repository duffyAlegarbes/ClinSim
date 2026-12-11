namespace ClinSim.Models;

public class AnatomyStructure : IReviewable
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string TaName { get; set; } = string.Empty;
    public string FilipinoName { get; set; } = string.Empty;
    public string System { get; set; } = "Cardiovascular";
    public string Layer { get; set; } = "myocardium";
    public string Provenance { get; set; } = string.Empty;
    public string License { get; set; } = "CC BY 4.0";
    public string Description { get; set; } = string.Empty;
    public string Function { get; set; } = string.Empty;
    public string ClinicalNotes { get; set; } = string.Empty;
    public string ReviewStatus { get; set; } = "draft";
    public string? ReviewedBy { get; set; }
    public string? ReviewedOn { get; set; }
    public List<string> Sources { get; set; } = new();
    public string? ReviewNotes { get; set; }
}