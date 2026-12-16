# Codes by Copilot however it was designed by Tatertodd

I designed Hercules CNF Advisor, while Copilot wrote the code. The idea grew out of my own struggles to configure and debug the Hercules CNF file, where I failed more often than I liked. I had Copilot pull the necessary parameter data from the Hercules User Reference manual so the tool could validate any CNF file. I built it in Visual Studio 2026 Professional, treating Copilot as just another tool. My goal was simple: a quick, no-frills solution that produced a successful build, with no all-nighters. And it works.

# Hercules CNF Advisor

A Windows desktop application for opening, reviewing, editing, validating, and saving Hercules `.CNF` configuration files.

## Overview

Hercules CNF Advisor provides a Windows Forms interface for working with CNF files. It includes file operations, validation support, and an optional backup-before-overwrite safeguard.

> **Important:** A CNF file can affect a Hercules configuration. Keep a known-good copy and review changes before using an edited file.

## Features

- Choose a CNF file when the application starts.
- Open a CNF file from the **File** menu or toolbar.
- View the full path of the current CNF file above the editor.
- Edit and validate configuration content.
- **Save** changes to the current file.
- **Save As** to a different file, which then becomes the current file.
- Enable or disable **Create backup when saving** (enabled by default).
- Create a backup of an existing target file before overwriting it when backups are enabled.

### Backup behavior

Backups are stored alongside the target file with a timestamped name resembling:

`filename.cnf.yyyyMMdd-HHmmss.bak`

A numeric suffix is added if needed to avoid a filename collision. When saving to an existing destination with **Save As**, the standard Windows overwrite confirmation appears; if backup is enabled, the destination is backed up before replacement.

## Requirements

- Windows
- Visual Studio 2026 for development
- .NET 10 Windows Desktop / Windows Forms tooling

The project targets `net10.0-windows` and uses Windows Forms.

## Build and run

1. Clone or download this repository.
2. Open `HerculesCnfAdvisor.slnx` in Visual Studio.
3. Select **Build > Rebuild Solution**.
4. Press **F5** to run with debugging, or **Ctrl+F5** to run without debugging.
5. Select the CNF file you want to work with when prompted.

## Basic workflow

1. Open a CNF file.
2. Review or edit its contents.
3. Use the application's validation features to check for reported issues.
4. Keep **Create backup when saving** enabled unless you have a specific reason not to.
5. Use **Save** to update the current file or **Save As** to create or select a different destination.
6. Review the saved CNF before using it with Hercules.

Validation is an aid to review, not a guarantee that every configuration will work in Hercules.

## Project structure

- `HerculesCnfAdvisor.slnx`: Visual Studio solution.
- `HerculesCnfAdvisor/HerculesCnfAdvisor.csproj`: Windows Forms project.
- `HerculesCnfAdvisor/MainForm.cs`: Main form behavior.
- `HerculesCnfAdvisor/MainForm.Designer.cs`: Main form UI definitions.
- `HerculesCnfAdvisor/RuleRepository.cs`: Validation logic and rules.
- `HerculesCnfAdvisor/Models.cs`: Application data models.
- `HerculesCnfAdvisor/Program.cs`: Application entry point.
- `HerculesCnfAdvisor/Data/`: Project data files.

## Status

This repository contains the source for an evolving personal utility. Features and validation coverage may change as development continues.

## License

No license has been specified for this repository. All rights are reserved unless the owner adds a license.
