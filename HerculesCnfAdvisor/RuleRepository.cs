using System.Text.RegularExpressions;

namespace HerculesCnfAdvisor;

public sealed class RuleRepository
{
    public Dictionary<string, SyntaxRule> Syntax { get; }
        = new(StringComparer.OrdinalIgnoreCase);

    public Dictionary<string, ValueRule> Values { get; }
        = new(StringComparer.OrdinalIgnoreCase);

    public List<ArchitectureRule> Architectures { get; } = [];

    // The dataFolder argument is retained so MainForm does not need a special case.
    // This prototype no longer parses external validation files.
    public static RuleRepository Load(string dataFolder)
    {
        _ = dataFolder;
        var repository = new RuleRepository();
        repository.AddBuiltInRules();
        return repository;
    }

    private void AddBuiltInRules()
    {
        AddSyntax("ARCHLVL", @"^ARCHLVL\s+(S/370|ESA/390|ESAME|Z/ARCH)\s*$",
            "ARCHLVL architecture", "Selects the system architecture mode.");
        AddSyntax("CPUSERIAL", @"^CPUSERIAL\s+[0-9A-Fa-f]{6}\s*$",
            "CPUSERIAL serial", "Six hexadecimal digit CPU serial number.");
        AddSyntax("CPUMODEL", @"^CPUMODEL\s+[0-9A-Fa-f]{4}\s*$",
            "CPUMODEL model", "Four hexadecimal digit CPU model number.");
        AddSyntax("CPUVERID", @"^CPUVERID\s+[0-9A-Fa-f]{2}\s*$",
            "CPUVERID 00 or FD or verid", "Two hexadecimal digit CPU version code.");
        AddSyntax("MAINSIZE", @"^MAINSIZE\s+\d+\s*$",
            "MAINSIZE megabytes", "Sets main storage size in megabytes.");
        AddSyntax("XPNDSIZE", @"^XPNDSIZE\s+\d+\s*$",
            "XPNDSIZE megabytes", "Sets expanded storage size in megabytes.");
        AddSyntax("CNSLPORT", @"^CNSLPORT\s+\d+\s*$",
            "CNSLPORT port", "TCP port used by console terminal connections.");
        AddSyntax("NUMCPU", @"^NUMCPU\s+\d+\s*$",
            "NUMCPU count", "Number of emulated CPUs initially configured.");
        AddSyntax("MAXCPU", @"^MAXCPU\s+\d+\s*$",
            "MAXCPU count", "Maximum number of CPUs that may be configured.");
        AddSyntax("TZOFFSET", @"^TZOFFSET\s+[+-]\d{4}\s*$",
            "TZOFFSET +hhmm or -hhmm", "TOD clock offset from GMT.");
        AddSyntax("TIMERINT", @"^TIMERINT\s+\d+\s*$",
            "TIMERINT microseconds", "Internal timer update interval.");
        AddSyntax("OSTAILOR", @"^OSTAILOR\s+.+$",
            "OSTAILOR operating-system options", "Tailors trace information for an operating system.");
        AddSyntax("MSGLEVEL", @"^MSGLEVEL\s+.+$",
            "MSGLEVEL message options", "Controls message display output.");
        AddSyntax("DIAG8CMD", @"^DIAG8CMD\s+(ENABLE|DISABLE)(\s+(ECHO|NOECHO))?\s*$",
            "DIAG8CMD ENABLE or DISABLE [ECHO or NOECHO]",
            "Controls guest DIAGNOSE X'08' commands.");

        AddValue("ARCHLVL", "LIST", "S/370,ESA/390,ESAME,Z/ARCH");
        AddValue("CPUSERIAL", "HEX", min: "6", max: "6");
        AddValue("CPUMODEL", "HEX", min: "4", max: "4",
            externalSource: "Hercules cpu-types.txt may further restrict recognized models");
        AddValue("CPUVERID", "EXTERNAL", externalSource: "Hercules cpu-types.txt");
        AddValue("MAINSIZE", "INTEGER", min: "1", max: "2048");
        AddValue("XPNDSIZE", "INTEGER", min: "0", max: "2048");
        AddValue("CNSLPORT", "INTEGER", min: "1", max: "65535");
        AddValue("NUMCPU", "INTEGER", min: "1", max: "64");
        AddValue("MAXCPU", "INTEGER", min: "1", max: "64");
        AddValue("TZOFFSET", "REGEX", @"^[+-]\d{4}$");
        AddValue("TIMERINT", "INTEGER", min: "1", max: "1000000");
        AddValue("OSTAILOR", "TEXT");
        AddValue("MSGLEVEL", "TEXT");
        AddValue("DIAG8CMD", "LIST",
            "ENABLE ECHO,ENABLE NOECHO,DISABLE ECHO,DISABLE NOECHO,ENABLE,DISABLE");

        AddArchitecture("ARCHLVL", "*", "*", "Architecture selector itself");
        AddArchitecture("CPUSERIAL", "*", "*", "Available for supported architectures");
        AddArchitecture("CPUMODEL", "*", "*", "Interpretation may depend on cpu-types.txt");
        AddArchitecture("CPUVERID", "S/370", "*", "FD or another valid version identifier");
        AddArchitecture("CPUVERID", "ESA/390", "*", "FD or another valid version identifier");
        AddArchitecture("CPUVERID", "ESAME", "00", "Manual specifies 00");
        AddArchitecture("CPUVERID", "Z/ARCH", "00", "Manual specifies 00");
        AddArchitecture("MAINSIZE", "*", "*", "Architecture-independent syntax");
        AddArchitecture("XPNDSIZE", "*", "*", "Architecture-independent syntax");
        AddArchitecture("CNSLPORT", "*", "*", "Host networking setting");
        AddArchitecture("NUMCPU", "*", "*", "Count must also be no greater than MAXCPU");
        AddArchitecture("MAXCPU", "*", "*", "Maximum CPU count");
        AddArchitecture("TZOFFSET", "*", "*", "Host time setting");
        AddArchitecture("TIMERINT", "*", "*", "Host timer setting");
        AddArchitecture("OSTAILOR", "*", "*", "Choices may be operating-system specific");
        AddArchitecture("MSGLEVEL", "*", "*", "Host message setting");
        AddArchitecture("DIAG8CMD", "*", "*", "Guest command control");
    }

    private void AddSyntax(string parameter, string pattern, string displaySyntax, string description)
        => Syntax[parameter] = new SyntaxRule(parameter, pattern, displaySyntax, description);

    private void AddValue(string parameter, string controlType, string values = "",
        string min = "", string max = "", string externalSource = "")
        => Values[parameter] = new ValueRule(parameter, controlType, values, min, max, externalSource);

    private void AddArchitecture(string parameter, string architecture, string values, string note)
        => Architectures.Add(new ArchitectureRule(parameter, architecture, values, note));

    public static List<CnfEntry> ParseCnf(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException($"Configuration file not found: {path}", path);

        var entries = new List<CnfEntry>();
        var whitespace = new Regex(@"\s+");
        int lineNumber = 0;

        foreach (string originalLine in File.ReadLines(path))
        {
            lineNumber++;
            string trimmedLine = originalLine.Trim();

            if (trimmedLine.Length == 0 ||
                trimmedLine.StartsWith('#') ||
                trimmedLine.StartsWith(@"\#"))
                continue;

            string[] parts = whitespace.Split(trimmedLine, 2);
            if (parts.Length < 2)
                continue;

            string parameter = parts[0].ToUpperInvariant();
            string value = parts[1].Trim();
            bool isDeviceDefinition = Regex.IsMatch(parameter, @"^[0-9A-Fa-f]{3,4}$");

            entries.Add(new CnfEntry(
                lineNumber,
                originalLine,
                parameter,
                value,
                isDeviceDefinition));
        }

        return entries;
    }
}
