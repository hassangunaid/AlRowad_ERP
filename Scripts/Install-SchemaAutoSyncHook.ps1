<#
.SYNOPSIS
    Enable or disable the automatic SQL schema sync Git pre-push hook locally.
.EXAMPLE
    powershell -ExecutionPolicy Bypass -File ./Scripts/Install-SchemaAutoSyncHook.ps1
    powershell -ExecutionPolicy Bypass -File ./Scripts/Install-SchemaAutoSyncHook.ps1 -Uninstall
#>
[CmdletBinding()]
param(
    [switch]$Uninstall
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

$repoRoot = (& git rev-parse --show-toplevel 2>$null)
if ([string]::IsNullOrWhiteSpace($repoRoot)) {
    throw "Not inside a Git repository."
}

if ($Uninstall) {
    & git config --unset core.hooksPath 2>$null
    Write-Host "Automatic SQL schema sync pre-push hook disabled." -ForegroundColor Yellow
    exit 0
}

$hookFile = Join-Path $repoRoot "Scripts\hooks\pre-push"
if (-not (Test-Path -LiteralPath $hookFile)) {
    throw "Hook file not found: $hookFile"
}

& git config core.hooksPath Scripts/hooks
if ($LASTEXITCODE -ne 0) {
    throw "Failed to configure git core.hooksPath."
}

Write-Host "Automatic SQL schema sync pre-push hook enabled (core.hooksPath = Scripts/hooks)." -ForegroundColor Green
Write-Host "Every 'git push' will now check .\SQLEXPRESS / AlRowad_ERP_Dev and auto-commit schema updates if changed." -ForegroundColor Cyan
Write-Host "To bypass once: SKIP_SCHEMA_SYNC=1 git push" -ForegroundColor DarkGray
