; Privacy Manager Installer Script for Inno Setup 6
; Target: Windows 10 (19041+) and Windows 11 (x64)
; Requires NO Python or external runtime on the end-user PC.

#define MyAppName "Privacy Manager"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "Privacy Manager"
#define MyAppExeName "PrivacyManager.exe"

[Setup]
AppId={{8D64A42B-9A2E-4644-B13D-2C0F1C504F10}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
AllowNoIcons=yes
OutputDir=..\dist-installer
OutputBaseFilename=Setup
Compression=lzma2/ultra64
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
UninstallDisplayIcon={app}\{#MyAppExeName}
ArchitecturesAllowed=x64
ArchitecturesInstallIn64BitMode=x64
MinVersion=10.0.19041

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
#if FileExists(AddBackslash(SourcePath) + "Farsi.isl")
Name: "farsi"; MessagesFile: "Farsi.isl"
#elif FileExists(AddBackslash(CompilerPath) + "Languages\Farsi.isl")
Name: "farsi"; MessagesFile: "compiler:Languages\Farsi.isl"
#endif

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "..\publish\win-x64\{#MyAppExeName}"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\{cm:UninstallProgram,{#MyAppName}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
; Only removes application files created by the installer.
; Never deletes user personal files or documents.
Type: files; Name: "{app}\*.log"
