# WardGame architecture

## Current layout

- `WardGame/`: WPF desktop application.
- `Models/`: plain data models shared by screens and services.
- `Services/`: operating-system access and local persistence.
- `ViewModels/`: observable state for data-bound UI.
- `Installer/`: Inno Setup installer definition.
- `.github/workflows/`: Windows build automation.

## Boundaries

UI code should call services rather than access the registry, filesystem, or Win32 APIs directly. Services should return typed data and report errors rather than silently pretending an operation succeeded.

## User data

Preferences belong under the current user's LocalAppData directory, not beside the executable. This keeps settings separate from application updates and allows an uninstall flow to offer a preserve-or-delete choice.

## Platform access

Windows-specific APIs must be guarded with `OperatingSystem.IsWindows()`. Display-mode enumeration is read-only at this stage. Any future display change must validate the requested mode and include a timed rollback/revert path.
