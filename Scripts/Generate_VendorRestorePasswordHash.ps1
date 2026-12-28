<#
.SYNOPSIS
    توليد بصمة PBKDF2-HMAC-SHA256 لكلمة سر الشركة المصنّعة / وحدة الصيانة الفنية.
.DESCRIPTION
    يشغَّل هذا السكربت محلياً لدى الشركة المصنّعة فقط.
    لا تُخزَّن كلمة السر النصية داخل الكود أو Git — تُنسخ فقط البصمة الناتجة إلى App.config / AlRowad_ERP.exe.config.
.EXAMPLE
    powershell -ExecutionPolicy Bypass -File .\Scripts\Generate_VendorRestorePasswordHash.ps1
#>
[CmdletBinding()]
param(
    [int]$Iterations = 100000
)

$ErrorActionPreference = "Stop"

if ($Iterations -lt 10000) {
    throw "Iterations must be at least 10000."
}

$securePwd = Read-Host -Prompt "Enter vendor maintenance password" -AsSecureString
$secureConfirm = Read-Host -Prompt "Confirm vendor maintenance password" -AsSecureString

$bstr1 = [System.Runtime.InteropServices.Marshal]::SecureStringToBSTR($securePwd)
$bstr2 = [System.Runtime.InteropServices.Marshal]::SecureStringToBSTR($secureConfirm)

try {
    $pwd1 = [System.Runtime.InteropServices.Marshal]::PtrToStringAuto($bstr1)
    $pwd2 = [System.Runtime.InteropServices.Marshal]::PtrToStringAuto($bstr2)

    if ([string]::IsNullOrEmpty($pwd1)) {
        throw "Password cannot be empty."
    }
    if ($pwd1 -cne $pwd2) {
        throw "Passwords do not match."
    }

    $salt = New-Object byte[] 16
    $rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
    try {
        $rng.GetBytes($salt)
    }
    finally {
        $rng.Dispose()
    }

    $pbkdf2 = New-Object System.Security.Cryptography.Rfc2898DeriveBytes(
        $pwd1,
        $salt,
        $Iterations,
        [System.Security.Cryptography.HashAlgorithmName]::SHA256)
    try {
        $hash = $pbkdf2.GetBytes(32)
    }
    finally {
        $pbkdf2.Dispose()
    }

    $result = "PBKDF2`$$Iterations`$" + [Convert]::ToBase64String($salt) + "`$" + [Convert]::ToBase64String($hash)

    Write-Host ""
    Write-Host "Hash generated! Paste this line inside <appSettings> in App.config / AlRowad_ERP.exe.config:" -ForegroundColor Green
    Write-Host ""
    Write-Host ('<add key="VendorRestorePasswordHash" value="' + $result + '" />') -ForegroundColor Cyan
    Write-Host ""
    Write-Host "Security note: Keep the original password secret and never commit it to Git." -ForegroundColor Yellow
}
finally {
    if ($bstr1 -ne [IntPtr]::Zero) { [System.Runtime.InteropServices.Marshal]::ZeroFreeBSTR($bstr1) }
    if ($bstr2 -ne [IntPtr]::Zero) { [System.Runtime.InteropServices.Marshal]::ZeroFreeBSTR($bstr2) }
    $pwd1 = $null
    $pwd2 = $null
}
