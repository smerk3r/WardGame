#define MyAppName "WardGame"
#define MyAppVersion "0.2.0"
#define MyAppPublisher "WardGame"
#define MyAppExeName "WardGame.exe"

[Setup]
AppId={{B97F1C0D-6B63-4B44-8C31-0B6A1D5A2D77}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={localappdata}\Programs\WardGame
DefaultGroupName=WardGame
UninstallDisplayName=WardGame
UninstallDisplayIcon={app}\{#MyAppExeName}
PrivilegesRequired=lowest
WizardStyle=modern
OutputDir=Output
OutputBaseFilename=WardGame-Setup
SetupIconFile=..\WardGame\Assets\WardGame.ico
Compression=lzma2
SolidCompression=yes
ArchitecturesInstallIn64BitMode=x64
DisableProgramGroupPage=yes
CloseApplications=yes
RestartApplications=no

[Tasks]
Name: "desktopicon"; Description: "Создать ярлык на рабочем столе"; GroupDescription: "Дополнительные задачи:"; Flags: checkedonce

[Files]
Source: "..\WardGame\bin\Release\net8.0-windows\win-x64\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\WardGame"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\WardGame"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Запустить WardGame"; Flags: postinstall nowait skipifsilent

[UninstallDelete]
; Пользовательские настройки в LocalAppData намеренно сохраняются при удалении.
