using System.ComponentModel;
using System.Text.RegularExpressions;

namespace HerculesCnfAdvisor;

public partial class MainForm : Form
{
    private readonly string dataFolder = Path.Combine(AppContext.BaseDirectory, "Data");
    private RuleRepository rules = null!;
    private BindingList<ValidationRow> rows = [];
    private string? loadedPath;
    private string[] workingLines = [];
    private string architecture = "UNKNOWN";

    public MainForm()
    {
        InitializeComponent();
        rules = RuleRepository.Load(dataFolder);
        grid.DataSource = rows;
        Shown += (_,_) => PromptForCnfOnStartup();
    }

    private void OpenButton_Click(object? sender, EventArgs e)
    {
        using var d = CreateOpenDialog();
        if (d.ShowDialog(this) == DialogResult.OK) LoadCnf(d.FileName);
    }

    private void LoadCnf(string path)
    {
        try
        {
            loadedPath=Path.GetFullPath(path); workingLines=File.ReadAllLines(loadedPath); fileLabel.Text=Path.GetFileName(loadedPath); pathTextBox.Text=loadedPath;
            var entries=RuleRepository.ParseCnf(loadedPath);
            architecture=entries.FirstOrDefault(x=>x.Parameter=="ARCHLVL")?.Value ?? "UNKNOWN";
            rows = new BindingList<ValidationRow>(entries.Where(x=>!x.IsDevice).Select(Validate).ToList());
            grid.DataSource=rows;
            statusLabel.Text=$"{rows.Count} configuration statements loaded. Architecture: {architecture}. Green=valid, yellow=unknown, red=invalid.";
            if(grid.Rows.Count>0) grid.Rows[0].Selected=true;
        }
        catch(Exception ex) { MessageBox.Show(ex.Message,"Unable to load",MessageBoxButtons.OK,MessageBoxIcon.Error); }
    }

    private ValidationRow Validate(CnfEntry e)
    {
        if(!rules.Syntax.TryGetValue(e.Parameter,out var s)) return new(){Line=e.LineNumber,Parameter=e.Parameter,CurrentValue=e.Value,Syntax="Unknown",Value="Unknown",Architecture="Unknown",Overall="Unknown",Entry=e};
        bool syntaxOk=Regex.IsMatch(e.OriginalLine.Trim(),s.Pattern,RegexOptions.IgnoreCase);
        string valueState="Unknown";
        if(rules.Values.TryGetValue(e.Parameter,out var vr)) valueState=ValidateValue(e.Value,vr)?"Valid":"Invalid";
        var ar=rules.Architectures.FirstOrDefault(x=>x.Parameter.Equals(e.Parameter,StringComparison.OrdinalIgnoreCase) && (x.Architecture=="*" || x.Architecture.Equals(architecture,StringComparison.OrdinalIgnoreCase)));
        string archState=ar is null?"Unknown":(Allowed(e.Value,ar.Values)?"Valid":"Invalid");
        string overall=(!syntaxOk||valueState=="Invalid"||archState=="Invalid")?"Invalid":(valueState=="Unknown"||archState=="Unknown"?"Unknown":"Valid");
        return new(){Line=e.LineNumber,Parameter=e.Parameter,CurrentValue=e.Value,Syntax=syntaxOk?"Valid":"Invalid",Value=valueState,Architecture=archState,Overall=overall,Entry=e};
    }

    private static bool ValidateValue(string value, ValueRule r)
    {
        if(r.ControlType=="LIST") return Allowed(value,r.Values);
        if(r.ControlType=="INTEGER" && int.TryParse(value.Split(' ', ',')[0],out int n)) return (!int.TryParse(r.Min,out int min)||n>=min)&&(!int.TryParse(r.Max,out int max)||n<=max);
        if(r.ControlType=="HEX") return Regex.IsMatch(value,$"^[0-9A-Fa-f]{{{r.Min},{r.Max}}}$");
        if(r.ControlType=="REGEX") return Regex.IsMatch(value,r.Values,RegexOptions.IgnoreCase);
        return r.ControlType=="TEXT" || r.ControlType=="EXTERNAL";
    }
    private static bool Allowed(string value,string list) => list=="*" || list.Split(',',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries).Any(x=>x.Equals(value,StringComparison.OrdinalIgnoreCase));

    private void Grid_SelectionChanged(object? sender,EventArgs e)
    {
        if(grid.CurrentRow?.DataBoundItem is not ValidationRow r) return;
        parameterValue.Text=r.Parameter; currentValue.Text=r.CurrentValue; syntaxStatus.Text=r.Syntax; valueStatus.Text=r.Value; architectureStatus.Text=$"{r.Architecture} for {architecture}"; editValue.Text=r.CurrentValue;
        knownValues.Items.Clear();
        if(rules.Syntax.TryGetValue(r.Parameter,out var s)){syntaxValue.Text=s.DisplaySyntax;descriptionValue.Text=s.Description;} else {syntaxValue.Text="No rule in prototype knowledge base";descriptionValue.Text="The statement was preserved but not judged.";}
        if(rules.Values.TryGetValue(r.Parameter,out var v) && v.ControlType=="LIST") foreach(var item in v.Values.Split(',',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries)) knownValues.Items.Add(item);
        knownValues.Enabled=knownValues.Items.Count>0; if(knownValues.Items.Count>0){var i=knownValues.FindStringExact(r.CurrentValue);knownValues.SelectedIndex=i>=0?i:0;}
    }
    private void KnownValues_SelectedIndexChanged(object? sender,EventArgs e){if(knownValues.Enabled && knownValues.SelectedItem is string s) editValue.Text=s;}

    private void ApplyButton_Click(object? sender,EventArgs e)
    {
        if(grid.CurrentRow?.DataBoundItem is not ValidationRow r) return;
        string newLine=$"{r.Parameter} {editValue.Text.Trim()}"; workingLines[r.Line-1]=newLine;
        var entry=new CnfEntry(r.Line,newLine,r.Parameter,editValue.Text.Trim(),false); var updated=Validate(entry); int index=rows.IndexOf(r); rows[index]=updated; grid.Rows[index].Selected=true;
        statusLabel.Text="Working copy changed in memory. Use Save validated copy to write a new file.";
    }
    private void PromptForCnfOnStartup()
    {
        BeginInvoke(() =>
        {
            using var d = CreateOpenDialog();
            if (d.ShowDialog(this) == DialogResult.OK)
                LoadCnf(d.FileName);
            else
                statusLabel.Text = "No CNF loaded. Choose File > Open when ready.";
        });
    }

    private static OpenFileDialog CreateOpenDialog() => new()
    {
        Filter = "Hercules configuration (*.cnf)|*.cnf|Text files (*.txt)|*.txt|All files (*.*)|*.*",
        Title = "Open Hercules configuration",
        CheckFileExists = true,
        Multiselect = false
    };

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        if (loadedPath is null || workingLines.Length == 0)
        {
            SaveAsButton_Click(sender, e);
            return;
        }

        SaveToPath(loadedPath, isSaveAs: false);
    }

    private void SaveAsButton_Click(object? sender, EventArgs e)
    {
        if (workingLines.Length == 0)
        {
            MessageBox.Show(this, "Open a CNF file before using Save As.", "Nothing to save",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var d = new SaveFileDialog
        {
            Filter = "Hercules configuration (*.cnf)|*.cnf|Text files (*.txt)|*.txt|All files (*.*)|*.*",
            Title = "Save Hercules configuration as",
            OverwritePrompt = true,
            AddExtension = true,
            DefaultExt = "cnf",
            FileName = loadedPath is null ? "hercules.cnf" : Path.GetFileName(loadedPath),
            InitialDirectory = loadedPath is null ? null : Path.GetDirectoryName(loadedPath)
        };

        if (d.ShowDialog(this) == DialogResult.OK)
            SaveToPath(Path.GetFullPath(d.FileName), isSaveAs: true);
    }

    private void SaveToPath(string targetPath, bool isSaveAs)
    {
        try
        {
            targetPath = Path.GetFullPath(targetPath);

            if (backupCheckBox.Checked && File.Exists(targetPath))
            {
                string backupPath = CreateBackupPath(targetPath);
                File.Copy(targetPath, backupPath, overwrite: false);
                statusLabel.Text = $"Backup created: {backupPath}";
            }

            File.WriteAllLines(targetPath, workingLines);
            loadedPath = targetPath;
            fileLabel.Text = Path.GetFileName(targetPath);
            pathTextBox.Text = targetPath;
            Text = $".CNF Advisor - {Path.GetFileName(targetPath)}";
            statusLabel.Text = isSaveAs
                ? $"Saved as {targetPath}" + (backupCheckBox.Checked ? " (backup enabled)." : ".")
                : $"Saved {targetPath}" + (backupCheckBox.Checked ? " (backup enabled)." : ".");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Unable to save",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static string CreateBackupPath(string targetPath)
    {
        string directory = Path.GetDirectoryName(targetPath) ?? AppContext.BaseDirectory;
        string fileName = Path.GetFileName(targetPath);
        string stamp = DateTime.Now.ToString("yyyyMMdd-HHmmss");
        string candidate = Path.Combine(directory, $"{fileName}.{stamp}.bak");
        int suffix = 1;
        while (File.Exists(candidate))
            candidate = Path.Combine(directory, $"{fileName}.{stamp}-{suffix++}.bak");
        return candidate;
    }

    private void ExitMenuItem_Click(object? sender, EventArgs e) => Close();

    private void Grid_CellFormatting(object? sender,DataGridViewCellFormattingEventArgs e)
    {
        if(grid.Rows[e.RowIndex].DataBoundItem is not ValidationRow r)return; e.CellStyle.BackColor=r.Overall switch{"Valid"=>Color.Honeydew,"Invalid"=>Color.MistyRose,_=>Color.LemonChiffon};
    }
}
