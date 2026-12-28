<#
.SYNOPSIS
    Check database schema against Database/Schema/ and auto-export/commit/push when changes are detected.
.DESCRIPTION
    Intended for manual one-click sync, scheduled tasks, or Git hooks.
    Safe when SQL Server is offline (with -GracefulIfOffline).
.EXAMPLE
    powershell -ExecutionPolicy Bypass -File ./Scripts/Sync-SqlSchema.ps1
    powershell -ExecutionPolicy Bypass -File ./Scripts/Sync-SqlSchema.ps1 -AutoCommit
    powershell -ExecutionPolicy Bypass -File ./Scripts/Sync-SqlSchema.ps1 -AutoCommit -AutoPush
#>
[CmdletBinding()]
param(
    [string]$ServerInstance = ".\SQLEXPRESS",
    [string]$Database = "AlRowad_ERP_Dev",
    [switch]$AutoCommit,
    [switch]$AutoPush,
    [switch]$GracefulIfOffline,
    [switch]$UseSqlAuth,
    [string]$Username = "",
    [string]$Password = ""
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

$repoRoot = [System.IO.Path]::GetFullPath((Split-Path -Parent $PSScriptRoot))
$exporter = Join-Path $PSScriptRoot "Export-SqlSchema.ps1"

$exportArgs = @{
    ServerInstance = $ServerInstance
    Database       = $Database
}
if ($GracefulIfOffline) { $exportArgs["GracefulIfOffline"] = $true }
if ($UseSqlAuth) {
    $exportArgs["UseSqlAuth"] = $true
    $exportArgs["Username"] = $Username
    $exportArgs["Password"] = $Password
}

& $exporter @exportArgs
if ($LASTEXITCODE -ne 0 -and $null -ne $LASTEXITCODE) {
    exit $LASTEXITCODE
}

Push-Location -LiteralPath $repoRoot
try {
    $schemaChanges = @(& git status --porcelain -- Database/Schema)
    if ($schemaChanges.Count -eq 0) {
        Write-Host "[Schema Sync] Repository Database/Schema is already up to date." -ForegroundColor Green
        exit 0
    }

    Write-Host "[Schema Sync] Detected $($schemaChanges.Count) changed schema file(s):" -ForegroundColor Yellow
    foreach ($line in $schemaChanges) {
        Write-Host "  $line"
    }

    if (-not $AutoCommit) {
        Write-Host "[Schema Sync] Export finished. Review and run: git add Database/Schema && git commit && git push" -ForegroundColor Cyan
        exit 0
    }

    $manifestPath = Join-Path $repoRoot "Database\Schema\SCHEMA_MANIFEST.md"
    $hashShort = ""
    if (Test-Path -LiteralPath $manifestPath) {
        $m = Select-String -LiteralPath $manifestPath -Pattern 'Schema Hash \(SHA-256\):\*\* `([0-9a-f]{8})' | Select-Object -First 1
        if ($null -ne $m) { $hashShort = " (" + $m.Matches[0].Groups[1].Value + ")" }
    }

    & git add -- Database/Schema
    $commitMsg = "chore(db): auto-sync SQL schema snapshot$hashShort"
    & git commit -m $commitMsg -- Database/Schema
    if ($LASTEXITCODE -ne 0) {
        throw "git commit failed for Database/Schema."
    }

    Write-Host "[Schema Sync] Committed: $commitMsg" -ForegroundColor Green

    if ($AutoPush) {
        & git push
        if ($LASTEXITCODE -ne 0) {
            throw "git push failed after schema sync commit."
        }
        Write-Host "[Schema Sync] Pushed schema update to remote repository." -ForegroundColor Green
    }
}
finally {
    Pop-Location
}
