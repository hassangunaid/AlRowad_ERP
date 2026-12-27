; ============================================================================
; AlRowad ERP — Inno Setup 6 Installer Script (Production Release)
; ============================================================================
; المتطلبات قبل التشغيل:
;   1. تشغيل Installer\Build_Release_Package.ps1 لإنشاء مجلد dist\Release_Stage
;   2. (اختياري) وضع ملفات خط Cairo (.ttf) داخل Installer\Fonts قبل بناء المثبّت
;   3. فتح هذا الملف عبر Inno Setup 6 (ISCC.exe) لتوليد ملف التثبيت Setup.exe
; ============================================================================

#define MyAppName "نظام الرواد ERP"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "AlRowad Software"
#define MyAppExeName "AlRowad_ERP.exe"
#define StageDir "..\dist\Release_Stage"

[Setup]
AppId={{8F6D3E52-7B9A-4D2C-9E11-5A4B3C2D1E0F}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\AlRowad_ERP
DefaultGroupName={#MyAppName}
AllowNoIcons=yes
OutputDir=..\dist\Installer
OutputBaseFilename=AlRowad_ERP_Setup_{#MyAppVersion}
SetupIconFile=..\Assets\Icons\AlRowad_ERP.ico
UninstallDisplayIcon={app}\{#MyAppExeName}
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin
ArchitecturesInstallIn64BitMode=x64compatible
DisableProgramGroupPage=yes

[Languages]
Name: "arabic"; MessagesFile: "compiler:Languages\Arabic.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
; 1. ملفات التطبيق الأساسية (باستثناء ملف الإعدادات لحماية إعدادات العميل عند التحديث)
Source: "{#StageDir}\*"; DestDir: "{app}"; Excludes: "*.pdb,*.xml,AlRowad_ERP.exe.config,Database\*,Fonts\*"; Flags: ignoreversion recursesubdirs createallsubdirs

; 2. ملف الإعدادات يُنسخ فقط عند التثبيت الجديد حتى لا يمسح إعدادات الاتصال عند التحديث
Source: "{#StageDir}\AlRowad_ERP.exe.config"; DestDir: "{app}"; Flags: onlyifdoesntexist

; 3. سكربتات قاعدة البيانات للمسؤول الفني (داخل مجلد Database\Schema)
Source: "{#StageDir}\Database\Schema\*.sql"; DestDir: "{app}\Database\Schema"; Flags: ignoreversion

; 4. (اختياري) تثبيت خط Cairo إن تم وضعه داخل مجلد Fonts قبل البناء
#if DirExists("Fonts")
Source: "Fonts\Cairo*.ttf"; DestDir: "{autofonts}"; FontInstall: "Cairo"; Flags: onlyifdoesntexist uninsneveruninstall skipifsourcedoesntexist
#endif

[Dirs]
Name: "{app}\Backups"; Permissions: users-modify
Name: "{app}\Logs"; Permissions: users-modify
Name: "{app}\Reports\Templates"; Permissions: users-modify

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; IconFilename: "{app}\Assets\Icons\AlRowad_ERP.ico"
Name: "{group}\إزالة {#MyAppName}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; IconFilename: "{app}\Assets\Icons\AlRowad_ERP.ico"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

[Code]
// التحقق من وجود .NET Framework 4.8 أو أحدث (Release >= 528040)
function IsDotNet48OrLaterInstalled(): Boolean;
var
  release: Cardinal;
begin
  Result := RegQueryDWordValue(HKLM,
    'SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full',
    'Release', release) and (release >= 528040);
end;

function InitializeSetup(): Boolean;
begin
  if not IsDotNet48OrLaterInstalled() then
  begin
    MsgBox('يتطلب نظام الرواد ERP تثبيت .NET Framework 4.8 أو 4.8.1 أولاً.' + #13#10 +
           'يرجى تثبيت الحزمة من موقع Microsoft ثم إعادة تشغيل برنامج التثبيت.',
           mbError, MB_OK);
    Result := False;
    Exit;
  end;
  Result := True;
end;
