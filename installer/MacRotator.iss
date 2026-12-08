; Built by build-installer.ps1, which passes /DAppVersion and /DPublishDir.
#ifndef AppVersion
  #define AppVersion "1.0.0"
#endif
#ifndef PublishDir
  #define PublishDir "..\out\publish"
#endif

[Setup]
AppId={{6F1B7E2A-4C1D-4B8E-9E55-3D2A8C0F7A11}
AppName=MAC Rotator
AppVersion={#AppVersion}
AppPublisher=Cozart Consulting
DefaultDirName={autopf}\MAC Rotator
DefaultGroupName=MAC Rotator
UninstallDisplayIcon={app}\MacRotator.exe
SetupIconFile=..\src\MacRotator\Assets\app.ico
OutputDir=..\dist
OutputBaseFilename=MacRotator-Setup
Compression=lzma2
SolidCompression=yes
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=admin
WizardStyle=modern
DisableProgramGroupPage=yes

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Shortcuts:"

[Files]
Source: "{#PublishDir}\MacRotator.exe"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\MAC Rotator"; Filename: "{app}\MacRotator.exe"
Name: "{autodesktop}\MAC Rotator"; Filename: "{app}\MacRotator.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\MacRotator.exe"; Description: "Launch MAC Rotator"; Flags: nowait postinstall skipifsilent
