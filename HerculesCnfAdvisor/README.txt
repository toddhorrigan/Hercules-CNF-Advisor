.CNF Advisor - Open, Save, Save As and Backup replacement

Target: Visual Studio 2026, C#, Windows Forms, .NET 10.

Changes in this build:
- Startup asks the user to choose the CNF file.
- File menu contains Open, Save, Save As and Exit.
- Toolbar contains Open .CNF, Save and Save As.
- The full current CNF path is displayed above the editor.
- "Create backup when saving" is enabled by default.
- Save backs up the existing current file before overwriting it when backup is enabled.
- Save As uses the normal Windows overwrite prompt. If the chosen destination already exists and backup is enabled, that destination is backed up before being overwritten.
- Backups are stored beside the target and named filename.cnf.yyyyMMdd-HHmmss.bak. A numeric suffix prevents collisions.
- Save As makes the selected destination the new current file.
- Existing validation logic remains self-contained in RuleRepository.cs.

Replacement steps:
1. Stop debugging and close Visual Studio.
2. Replace the entire .CNF Advisor folder with this folder.
3. Open .CNF Advisor.slnx.
4. Build > Rebuild Solution.
5. Press F5.
