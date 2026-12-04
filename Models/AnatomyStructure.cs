namespace ClinSim.Models;

public class AnatomyStructure
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string TaName { get; set; } = string.Empty;
    public string FilipinoName { get; set; } = string.Empty;
    public string System { get; set; } = "Cardiovascular";
    public string Layer { get; set; } = "myocardium";
    public string Provenance { get; set; } = "Schematic PBR";
    public string License { get; set; } = "CC BY 4.0";
    public string Description { get; set; } = string.Empty;
    public string Function { get; set; } = string.Empty;
    public string ClinicalNotes { get; set; } = string.Empty;
}