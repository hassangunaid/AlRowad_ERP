<#
.SYNOPSIS
    بناء وتجهيز حزمة إصدار الإنتاج (Release) لنظام الرواد ERP.
.DESCRIPTION
    يقوم السكربت بـ:
      1. بناء المشروع بوضع Release باستخدام MSBuild.
      2. تجميع الملفات التشغيلية، قوالب RDLC، SqlServerTypes، الأيقونات، وسكربتات Schema داخل dist\Release_Stage.
      3. استثناء ملفات التطوير (*.pdb, ملفات الاختبار).
      4. بناء مثبّت Inno Setup تلقائياً إن كان ISCC.exe متوفراً على الجهاز.
.EXAMPLE
    .\Installer\Build_Release_Package.ps1
#>
[CmdletBinding()]
param(
    [string]$Configuration = "Release",
    [switch]$SkipBuild,
    [switch]$SkipInstaller
)

$ErrorActionPreference = "Stop"

$RepoRoot = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot ".."))
$CsprojPath = Join-Path $RepoRoot "AlRowad_ERP001.csproj"
$BinDir = Join-Path $RepoRoot "bin\$Configuration"
$StageDir = Join-Path $RepoRoot "dist\Release_Stage"
$IssPath = Join-Path $PSScriptRoot "AlRowad_ERP.iss"

Write-Host "=== تجهيز حزمة الإنتاج لنظام الرواد ERP ($Configuration) ===" -ForegroundColor Cyan

# 1. البناء عبر MSBuild
if (-not $SkipBuild) {
    $msbuild = Get-Command msbuild -ErrorAction SilentlyContinue
    if (-not $msbuild) {
        $vswhere = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe"
        if (Test-Path $vswhere) {
            $msbuildPath = & $vswhere -latest -requires Microsoft.Component.MSBuild -find "MSBuild\**\Bin\MSBuild.exe" | Select-Object -First 1
            if ($msbuildPath) {
                $msbuild = Get-Item $msbuildPath
            }
        }
    }

    if (-not $msbuild) {
        throw "لم يتم العثور على MSBuild.exe. شغّل السكربت من Developer PowerShell for Visual Studio أو مرر -SkipBuild."
    }

    Write-Host "1) تشغيل Clean ثم Rebuild بوضع $Configuration ..." -ForegroundColor Yellow
    $exe = if ($msbuild -is [System.IO.FileInfo]) { $msbuild.FullName } else { $msbuild.Source }
    & $exe $CsprojPath /t:Clean,Rebuild /p:Configuration=$Configuration /m /v:minimal
    if ($LASTEXITCODE -ne 0) {
        throw "فشل البناء (MSBuild exit code: $LASTEXITCODE)."
    }
}

if (-not (Test-Path (Join-Path $BinDir "AlRowad_ERP.exe"))) {
    throw "لم يتم العثور على AlRowad_ERP.exe داخل $BinDir."
}

# 2. تهيئة مجلد التجميع
Write-Host "2) تجهيز مجلد التجميع: $StageDir ..." -ForegroundColor Yellow
if (Test-Path $StageDir) {
    Remove-Item $StageDir -Recurse -Force
}
New-Item -ItemType Directory -Path $StageDir -Force | Out-Null

# 3. نسخ الملفات التشغيلية باستثناء pdb وملفات XML التوثيقية
Get-ChildItem -Path $BinDir -Recurse | Where-Object {
    -not $_.PSIsContainer -and $_.Extension -notin @(".pdb", ".xml")
} | ForEach-Object {
    $relPath = $_.FullName.Substring($BinDir.Length).TrimStart('\', '/')
    $destPath = Join-Path $StageDir $relPath
    $destParent = Split-Path $destPath -Parent
    if (-not (Test-Path $destParent)) {
        New-Item -ItemType Directory -Path $destParent -Force | Out-Null
    }
    Copy-Item -Path $_.FullName -Destination $destPath -Force
}

# 4. ضمان وجود قوالب RDLC والأيقونات و SqlServerTypes و PHOTO و Database\Schema
$RequiredFolders = @(
    @{ Src = "Reports\Templates"; Dst = "Reports\Templates" },
    @{ Src = "SqlServerTypes";    Dst = "SqlServerTypes" },
    @{ Src = "Assets\Icons";      Dst = "Assets\Icons" },
    @{ Src = "Database\Schema";   Dst = "Database\Schema" },
    @{ Src = "PHOTO";             Dst = "PHOTO" }
)

foreach ($item in $RequiredFolders) {
    $srcFull = Join-Path $RepoRoot $item.Src
    $dstFull = Join-Path $StageDir $item.Dst
    if (Test-Path $srcFull) {
        if (-not (Test-Path $dstFull)) {
            New-Item -ItemType Directory -Path $dstFull -Force | Out-Null
        }
        Copy-Item -Path (Join-Path $srcFull "*") -Destination $dstFull -Recurse -Force
    }
    else {
        Write-Warning "المجلد غير موجود: $srcFull"
    }
}

# 5. نسخ خط Cairo إن كان موضوعاً داخل Installer\Fonts
$FontsSrc = Join-Path $PSScriptRoot "Fonts"
if (Test-Path $FontsSrc) {
    $FontsDst = Join-Path $StageDir "Fonts"
    New-Item -ItemType Directory -Path $FontsDst -Force | Out-Null
    Copy-Item -Path (Join-Path $FontsSrc "*") -Destination $FontsDst -Force
    Write-Host "   تم تضمين ملفات الخطوط من $FontsSrc" -ForegroundColor Green
}
else {
    Write-Warning "مجلد الخطوط Installer\Fonts غير موجود — يرجى تثبيت خط Cairo على أجهزة العملاء أو وضع ملفات Cairo*.ttf فيه."
}

# 6. تقرير سريع لحجم الحزمة وعدد قوالب RDLC
$rdlcCount = (Get-ChildItem -Path (Join-Path $StageDir "Reports\Templates") -Filter "*.rdlc" -Recurse).Count
$totalSizeMB = [Math]::Round(((Get-ChildItem -Path $StageDir -Recurse -File | Measure-Object -Property Length -Sum).Sum / 1MB), 2)
Write-Host "   اكتمل التجميع: $totalSizeMB MB | عدد قوالب RDLC: $rdlcCount" -ForegroundColor Green

# 7. بناء مثبّت Inno Setup تلقائياً إن توفر ISCC.exe
if (-not $SkipInstaller) {
    $iscc = Get-Command iscc -ErrorAction SilentlyContinue
    if (-not $iscc) {
        $defaultIscc = "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe"
        if (Test-Path $defaultIscc) {
            $iscc = Get-Item $defaultIscc
        }
    }

    if ($iscc) {
        $isccExe = if ($iscc -is [System.IO.FileInfo]) { $iscc.FullName } else { $iscc.Source }
        Write-Host "3) بناء ملف التثبيت باستخدام Inno Setup ..." -ForegroundColor Yellow
        & $isccExe $IssPath
        if ($LASTEXITCODE -ne 0) {
            throw "فشل إنشاء ملف التثبيت (ISCC exit code: $LASTEXITCODE)."
        }
        Write-Host "=== تم إنشاء ملف التثبيت بنجاح داخل dist\Installer ===" -ForegroundColor Green
    }
    else {
        Write-Host "ملاحظة: Inno Setup 6 غير مثبت. تم تجهيز مجلد dist\Release_Stage بنجاح." -ForegroundColor DarkYellow
    }
}
