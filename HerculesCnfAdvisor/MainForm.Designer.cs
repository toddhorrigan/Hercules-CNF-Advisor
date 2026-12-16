#nullable enable

namespace HerculesCnfAdvisor;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;
    private MenuStrip menuStrip = null!;
    private ToolStripMenuItem fileMenu = null!;
    private ToolStripMenuItem openMenuItem = null!;
    private ToolStripMenuItem saveMenuItem = null!;
    private ToolStripMenuItem saveAsMenuItem = null!;
    private ToolStripMenuItem exitMenuItem = null!;
    private ToolStrip toolStrip = null!;
    private ToolStripButton openButton = null!;
    private ToolStripButton saveButton = null!;
    private ToolStripButton saveAsButton = null!;
    private ToolStripLabel fileLabel = null!;
    private Panel pathPanel = null!;
    private Label pathCaption = null!;
    private TextBox pathTextBox = null!;
    private CheckBox backupCheckBox = null!;
    private SplitContainer split = null!;
    private DataGridView grid = null!;
    private TableLayoutPanel details = null!;
    private Label parameterValue = null!;
    private Label currentValue = null!;
    private Label syntaxValue = null!;
    private Label syntaxStatus = null!;
    private Label valueStatus = null!;
    private Label architectureStatus = null!;
    private Label descriptionValue = null!;
    private ComboBox knownValues = null!;
    private TextBox editValue = null!;
    private Button applyButton = null!;
    private StatusStrip statusStrip = null!;
    private ToolStripStatusLabel statusLabel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        menuStrip = new MenuStrip();
        fileMenu = new ToolStripMenuItem("&File");
        openMenuItem = new ToolStripMenuItem("&Open...");
        saveMenuItem = new ToolStripMenuItem("&Save");
        saveAsMenuItem = new ToolStripMenuItem("Save &As...");
        exitMenuItem = new ToolStripMenuItem("E&xit");
        toolStrip = new ToolStrip();
        openButton = new ToolStripButton("Open .CNF");
        saveButton = new ToolStripButton("Save");
        saveAsButton = new ToolStripButton("Save As...");
        fileLabel = new ToolStripLabel("No file loaded");
        pathPanel = new Panel();
        pathCaption = new Label();
        pathTextBox = new TextBox();
        backupCheckBox = new CheckBox();
        split = new SplitContainer();
        grid = new DataGridView();
        details = new TableLayoutPanel();
        parameterValue = new Label(); currentValue = new Label(); syntaxValue = new Label();
        syntaxStatus = new Label(); valueStatus = new Label(); architectureStatus = new Label();
        descriptionValue = new Label(); knownValues = new ComboBox(); editValue = new TextBox();
        applyButton = new Button(); statusStrip = new StatusStrip(); statusLabel = new ToolStripStatusLabel();
        SuspendLayout();

        openMenuItem.ShortcutKeys = Keys.Control | Keys.O;
        saveMenuItem.ShortcutKeys = Keys.Control | Keys.S;
        openMenuItem.Click += OpenButton_Click;
        saveMenuItem.Click += SaveButton_Click;
        saveAsMenuItem.Click += SaveAsButton_Click;
        exitMenuItem.Click += ExitMenuItem_Click;
        fileMenu.DropDownItems.AddRange([openMenuItem, saveMenuItem, saveAsMenuItem, new ToolStripSeparator(), exitMenuItem]);
        menuStrip.Items.Add(fileMenu);
        menuStrip.Dock = DockStyle.Top;

        openButton.Click += OpenButton_Click;
        saveButton.Click += SaveButton_Click;
        saveAsButton.Click += SaveAsButton_Click;
        toolStrip.Items.AddRange([openButton, saveButton, saveAsButton, new ToolStripSeparator(), fileLabel]);
        toolStrip.Dock = DockStyle.Top;

        pathPanel.Dock = DockStyle.Top;
        pathPanel.Height = 58;
        pathPanel.Padding = new Padding(10, 8, 10, 6);
        pathCaption.Text = "Current CNF:";
        pathCaption.AutoSize = true;
        pathCaption.Location = new Point(10, 12);
        pathTextBox.ReadOnly = true;
        pathTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pathTextBox.Location = new Point(95, 8);
        pathTextBox.Width = 820;
        backupCheckBox.Text = "Create backup when saving";
        backupCheckBox.Checked = true;
        backupCheckBox.AutoSize = true;
        backupCheckBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        backupCheckBox.Location = new Point(935, 11);
        pathPanel.Resize += (_, _) =>
        {
            backupCheckBox.Left = pathPanel.ClientSize.Width - backupCheckBox.Width - 12;
            pathTextBox.Width = Math.Max(200, backupCheckBox.Left - pathTextBox.Left - 18);
        };
        pathPanel.Controls.AddRange([pathCaption, pathTextBox, backupCheckBox]);

        split.Dock = DockStyle.Fill;
        split.SplitterDistance = 820;
        split.Panel1.Controls.Add(grid);
        split.Panel2.Controls.Add(details);

        grid.Dock = DockStyle.Fill; grid.ReadOnly = true; grid.AllowUserToAddRows = false; grid.AllowUserToDeleteRows = false;
        grid.AutoGenerateColumns = false; grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect; grid.MultiSelect = false;
        grid.RowHeadersVisible = false; grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText="Line", DataPropertyName="Line", FillWeight=40 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText="Parameter", DataPropertyName="Parameter", FillWeight=90 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText="Current value", DataPropertyName="CurrentValue", FillWeight=160 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText="Syntax", DataPropertyName="Syntax", FillWeight=75 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText="Value", DataPropertyName="Value", FillWeight=75 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText="Architecture", DataPropertyName="Architecture", FillWeight=90 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText="Overall", DataPropertyName="Overall", FillWeight=90 });
        grid.SelectionChanged += Grid_SelectionChanged;
        grid.CellFormatting += Grid_CellFormatting;

        details.Dock = DockStyle.Fill; details.Padding = new Padding(14); details.ColumnCount=2;
        details.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,125)); details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        for(int i=0;i<10;i++) details.RowStyles.Add(new RowStyle(i==7?SizeType.Percent:SizeType.AutoSize, i==7?100:0));
        AddDetail("Parameter", parameterValue,0); AddDetail("Current", currentValue,1); AddDetail("Syntax", syntaxValue,2);
        AddDetail("Syntax check", syntaxStatus,3); AddDetail("Value check", valueStatus,4); AddDetail("Architecture", architectureStatus,5);
        AddDetail("Known values", knownValues,6); AddDetail("Description", descriptionValue,7); AddDetail("New value", editValue,8);
        descriptionValue.AutoSize=true; descriptionValue.MaximumSize=new Size(360,0);
        knownValues.DropDownStyle=ComboBoxStyle.DropDownList; knownValues.SelectedIndexChanged += KnownValues_SelectedIndexChanged;
        applyButton.Text="Apply to working copy"; applyButton.AutoSize=true; applyButton.Click += ApplyButton_Click; details.Controls.Add(applyButton,1,9);

        statusStrip.Items.Add(statusLabel); statusStrip.Dock=DockStyle.Bottom;
        Text=".CNF Advisor"; StartPosition=FormStartPosition.CenterScreen; MinimumSize=new Size(1100,650); ClientSize=new Size(1280,760);
        MainMenuStrip = menuStrip;
        Controls.Add(split); Controls.Add(pathPanel); Controls.Add(toolStrip); Controls.Add(menuStrip); Controls.Add(statusStrip);
        ResumeLayout(false); PerformLayout();
    }

    private void AddDetail(string caption, Control control, int row)
    {
        var label=new Label{Text=caption+":",AutoSize=true,Font=new Font(Font,FontStyle.Bold),Margin=new Padding(3,8,3,3)};
        control.Dock=DockStyle.Top; control.Margin=new Padding(3,6,3,6); if(control is Label l) l.AutoSize=true;
        details.Controls.Add(label,0,row); details.Controls.Add(control,1,row);
    }
}
