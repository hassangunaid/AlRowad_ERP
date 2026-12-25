param(
    [string]$RootPath = "."
)

$ErrorActionPreference = "Continue"
Add-Type -AssemblyName System.Drawing

$root = (Resolve-Path -LiteralPath $RootPath).Path
Write-Host "=== 1. CSPROJ / SLN / SLNX FILES ===" -ForegroundColor Cyan
Get-ChildItem -LiteralPath $root -Include *.csproj,*.sln,*.slnx -Recurse -ErrorAction SilentlyContinue |
    Where-Object { $_.FullName -notmatch '\\(packages|node_modules|\.git)\\' } |
    Select-Object FullName, Length, LastWriteTime | Format-Table -AutoSize

Write-Host "=== 2. APPLICATION ICON IN CSPROJ ===" -ForegroundColor Cyan
Get-ChildItem -LiteralPath $root -Filter *.csproj -Recurse -ErrorAction SilentlyContinue |
    Where-Object { $_.FullName -notmatch '\\(packages|node_modules|\.git)\\' } |
    ForEach-Object {
        try {
            [xml]$xml = Get-Content -LiteralPath $_.FullName -Raw
            $appIcon = ($xml.Project.PropertyGroup.ApplicationIcon | Where-Object { $_ } | Select-Object -First 1)
            $iconPath = if ($appIcon) { Join-Path (Split-Path $_.FullName) $appIcon } else { $null }
            [PSCustomObject]@{
                Csproj          = $_.Name
                ApplicationIcon = if ($appIcon) { $appIcon } else { "<MISSING>" }
                FileExists      = if ($iconPath) { Test-Path -LiteralPath $iconPath } else { $false }
            }
        }
        catch {
            [PSCustomObject]@{
                Csproj          = $_.Name
                ApplicationIcon = "<XML_PARSE_ERROR>"
                FileExists      = $false
            }
        }
    } | Format-Table -AutoSize

Write-Host "=== 3. ICO FILES & VALIDITY ===" -ForegroundColor Cyan
Get-ChildItem -LiteralPath $root -Filter *.ico -Recurse -ErrorAction SilentlyContinue |
    Where-Object { $_.FullName -notmatch '\\(packages|node_modules|\.git)\\' } |
    ForEach-Object {
        $bytes = [System.IO.File]::ReadAllBytes($_.FullName)
        $isValidIco = ($bytes.Length -ge 6 -and $bytes[0] -eq 0 -and $bytes[1] -eq 0 -and $bytes[2] -eq 1 -and $bytes[3] -eq 0)
        $count = if ($isValidIco) { [BitConverter]::ToUInt16($bytes, 4) } else { 0 }
        $hash = (Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash.Substring(0, 16)
        [PSCustomObject]@{
            ValidIco = $isValidIco
            Frames   = $count
            Size     = $_.Length
            Hash16   = $hash
            Path     = $_.FullName.Replace($root, ".")
        }
    } | Format-Table -AutoSize

Write-Host "=== 4. BUILT EXES & EXTRACTED ICON HASH ===" -ForegroundColor Cyan
Get-ChildItem -LiteralPath $root -Filter "AlRowad_ERP.exe" -Recurse -ErrorAction SilentlyContinue |
    Where-Object { $_.FullName -notmatch '\\(packages|obj)\\' } |
    ForEach-Object {
        $ico = $null
        $icoHash = "NONE"
        $icoSize = "0x0"
        try {
            $ico = [System.Drawing.Icon]::ExtractAssociatedIcon($_.FullName)
            if ($null -ne $ico) {
                $icoSize = "$($ico.Width)x$($ico.Height)"
                $ms = New-Object System.IO.MemoryStream
                $sha = [System.Security.Cryptography.SHA256]::Create()
                try {
                    $ico.Save($ms)
                    $icoHash = ([BitConverter]::ToString($sha.ComputeHash($ms.ToArray()))).Replace("-", "").Substring(0, 16)
                }
                finally {
                    $sha.Dispose()
                    $ms.Dispose()
                    $ico.Dispose()
                }
            }
        }
        catch { $icoHash = "ERR" }

        [PSCustomObject]@{
            LastWrite = $_.LastWriteTime
            Size      = $_.Length
            IconSize  = $icoSize
            Icon16    = $icoHash
            Path      = $_.FullName.Replace($root, ".")
        }
    } | Format-Table -AutoSize

Write-Host "=== 5. RESX ICON ENTRIES ===" -ForegroundColor Cyan
Get-ChildItem -LiteralPath $root -Filter *.resx -Recurse -ErrorAction SilentlyContinue |
    Where-Object { $_.FullName -notmatch '\\(packages|obj)\\' } |
    Select-String -Pattern 'name="\$this\.Icon"|type="System\.Drawing\.Icon' -ErrorAction SilentlyContinue |
    Select-Object @{N='File';E={$_.Path.Replace($root, ".")}}, LineNumber, Line |
    Format-Table -AutoSize -Wrap
