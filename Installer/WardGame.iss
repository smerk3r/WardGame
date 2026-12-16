#define MyAppName "WardGame"
#define MyAppVersion "0.1.0"
#define MyAppPublisher "WardGame"
#define MyAppExeName "WardGame.exe"

[Setup]
AppId={{B97F1C0D-6B63-4B44-8C31-0B6A1D5A2D77}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\WardGame
DefaultGroupName=WardGame
UninstallDisplayName=WardGame
UninstallDisplayIcon={app}\{#MyAppExeName}
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
WizardStyle=modern
OutputDir=Output
OutputBaseFilename=WardGame-Setup
Compression=lzma2
SolidCompression=yes
ArchitecturesInstallIn64BitMode=x64
DisableProgramGroupPage=yes

[Tasks]
Name: "desktopicon"; Description: "Создать ярлык на рабочем столе"; GroupDescription: "Дополнительные задачи:"; Flags: unchecked

[Files]
Source: "..\WardGame\bin\Release\net8.0-windows\win-x64\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\WardGame"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\WardGame"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Запустить WardGame"; Flags: postinstall nowait skipifsilent

[UninstallDelete]
; Пользовательские настройки намеренно не удаляются автоматически.
; Их удаление/сохранение выбирается в фирменном мастере деинсталляции.
