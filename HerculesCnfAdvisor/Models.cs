namespace HerculesCnfAdvisor;

public sealed record CnfEntry(int LineNumber, string OriginalLine, string Parameter, string Value, bool IsDevice);
public sealed record SyntaxRule(string Parameter, string Pattern, string DisplaySyntax, string Description);
public sealed record ValueRule(string Parameter, string ControlType, string Values, string Min, string Max, string ExternalSource);
public sealed record ArchitectureRule(string Parameter, string Architecture, string Values, string Note);

public sealed class ValidationRow
{
    public int Line { get; set; }
    public string Parameter { get; set; } = "";
    public string CurrentValue { get; set; } = "";
    public string Syntax { get; set; } = "";
    public string Value { get; set; } = "";
    public string Architecture { get; set; } = "";
    public string Overall { get; set; } = "";
    public CnfEntry Entry { get; set; } = null!;
}
