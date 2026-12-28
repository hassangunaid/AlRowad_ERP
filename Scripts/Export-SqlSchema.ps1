<#
.SYNOPSIS
    Export complete executable SQL Server schema (schema-only, zero data) into Database/Schema/.
.DESCRIPTION
    Generates deterministic, runnable CREATE TABLE / PK / UQ / CHECK / INDEX / FOREIGN KEY /
    FUNCTION / VIEW / STORED PROCEDURE / TRIGGER scripts plus a combined
    Database/Schema/Full_Database_Schema.sql bootstrap file and SCHEMA_MANIFEST.md.
    Uses unary comma return (,$dt) so PowerShell 5.1 never unrolls DataTables under StrictMode.
    Only rewrites files when the schema content actually changes (hash-based diffing), and
    removes stale generated object files when DB objects are renamed or dropped.
    Never modifies root migration scripts (000_*.sql .. 004_*.sql) or README_EXPORT_AR.md.
.EXAMPLE
    powershell -ExecutionPolicy Bypass -File ./Scripts/Export-SqlSchema.ps1
    powershell -ExecutionPolicy Bypass -File ./Scripts/Export-SqlSchema.ps1 -CheckOnly
    powershell -ExecutionPolicy Bypass -File ./Scripts/Export-SqlSchema.ps1 -ServerInstance ".\SQLEXPRESS" -Database "AlRowad_ERP_Prod"
#>
[CmdletBinding()]
param(
    [string]$ServerInstance = ".\SQLEXPRESS",
    [string]$Database = "AlRowad_ERP_Dev",
    [string]$OutputRoot = "",
    [switch]$CheckOnly,
    [switch]$GracefulIfOffline,
    [switch]$UseSqlAuth,
    [string]$Username = "",
    [string]$Password = ""
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

$repoRoot = [System.IO.Path]::GetFullPath((Split-Path -Parent $PSScriptRoot))
if ([string]::IsNullOrWhiteSpace($OutputRoot)) {
    $OutputRoot = [System.IO.Path]::GetFullPath((Join-Path $repoRoot "Database\Schema"))
} else {
    $OutputRoot = [System.IO.Path]::GetFullPath($OutputRoot)
}

$csBuilder = New-Object System.Data.SqlClient.SqlConnectionStringBuilder
$csBuilder["Data Source"] = $ServerInstance
$csBuilder["Initial Catalog"] = $Database
$csBuilder["TrustServerCertificate"] = $true
$csBuilder["Connect Timeout"] = 10
if ($UseSqlAuth) {
    $csBuilder["Integrated Security"] = $false
    $csBuilder["User ID"] = $Username
    $csBuilder["Password"] = $Password
} else {
    $csBuilder["Integrated Security"] = $true
}

$conn = New-Object System.Data.SqlClient.SqlConnection($csBuilder.ConnectionString)
$utf8NoBom = New-Object System.Text.UTF8Encoding($false)
$generatedFiles = New-Object 'System.Collections.Generic.Dictionary[string,string]' ([System.StringComparer]::OrdinalIgnoreCase)

function Normalize-Lf([string]$Text) {
    if ($null -eq $Text) { return "" }
    return ($Text -replace "`r`n", "`n" -replace "`r", "`n")
}

function Get-Sha256Hex([string]$Text) {
    $bytes = $utf8NoBom.GetBytes((Normalize-Lf $Text))
    $sha = [System.Security.Cryptography.SHA256]::Create()
    try {
        $hash = $sha.ComputeHash($bytes)
        return ([System.BitConverter]::ToString($hash) -replace "-", "").ToLowerInvariant()
    }
    finally {
        $sha.Dispose()
    }
}

function Register-GeneratedFile([string]$RelativePath, [string]$Content) {
    $normRel = ($RelativePath -replace "/", "\").TrimStart("\")
    $generatedFiles[$normRel] = (Normalize-Lf $Content)
}

function Quote-SqlIdent([string]$Name) {
    return "[" + ($Name -replace "\]", "]]") + "]"
}

function Escape-RowFilter([string]$Value) {
    return ($Value -replace "'", "''")
}

function Query-Table([string]$Sql) {
    $cmd = $conn.CreateCommand()
    $cmd.CommandText = $Sql
    $cmd.CommandTimeout = 180
    $da = New-Object System.Data.SqlClient.SqlDataAdapter($cmd)
    $dt = New-Object System.Data.DataTable
    [void]$da.Fill($dt)
    # CRITICAL: unary comma prevents PowerShell from unrolling DataTable into DataRow[] or $null
    return ,$dt
}

function Safe-Str($Value) {
    if ($null -eq $Value -or $Value -is [DBNull]) { return "" }
    return [string]$Value
}

function Format-ColumnType($c) {
    $type = Safe-Str $c.DataType
    $lower = $type.ToLowerInvariant()
    $maxLen = [int]$c.max_length
    $prec = [int]$c.precision
    $scale = [int]$c.scale

    if ($lower -in @("nvarchar", "nchar")) {
        $len = if ($maxLen -eq -1) { "MAX" } else { [string][int]($maxLen / 2) }
        return "$(Quote-SqlIdent $type)($len)"
    }
    if ($lower -in @("varchar", "char", "varbinary", "binary")) {
        $len = if ($maxLen -eq -1) { "MAX" } else { [string]$maxLen }
        return "$(Quote-SqlIdent $type)($len)"
    }
    if ($lower -in @("decimal", "numeric")) {
        return "$(Quote-SqlIdent $type)($prec, $scale)"
    }
    if ($lower -in @("datetime2", "datetimeoffset", "time")) {
        return "$(Quote-SqlIdent $type)($scale)"
    }
    if ($lower -eq "timestamp") {
        return "rowversion"
    }
    return (Quote-SqlIdent $type)
}

function Format-FkAction([string]$Action) {
    switch ($Action) {
        "CASCADE" { return "CASCADE" }
        "SET_NULL" { return "SET NULL" }
        "SET_DEFAULT" { return "SET DEFAULT" }
        default { return "" }
    }
}

try {
    Write-Host "Connecting to $ServerInstance / $Database ..." -ForegroundColor Cyan
    try {
        $conn.Open()
    }
    catch {
        if ($GracefulIfOffline) {
            Write-Host "[Schema Sync] SQL Server unavailable ($ServerInstance / $Database) - skipping auto-sync." -ForegroundColor Yellow
            Write-Host "SCHEMA_STATUS=OFFLINE"
            exit 0
        }
        throw
    }

    $full = New-Object System.Text.StringBuilder
    [void]$full.AppendLine("-- =============================================================================")
    [void]$full.AppendLine("-- AlRowad_ERP Full Database Schema Snapshot (SCHEMA ONLY - ZERO DATA)")
    [void]$full.AppendLine("-- Database: $Database")
    [void]$full.AppendLine("-- Run this script on an empty database in SSMS to recreate all objects.")
    [void]$full.AppendLine("-- =============================================================================")
    [void]$full.AppendLine("SET ANSI_NULLS ON;")
    [void]$full.AppendLine("GO")
    [void]$full.AppendLine("SET QUOTED_IDENTIFIER ON;")
    [void]$full.AppendLine("GO")
    [void]$full.AppendLine("")

    # 1) Custom Schemas
    $schemas = Query-Table @"
SELECT name AS SchemaName
FROM sys.schemas
WHERE name NOT IN ('dbo','guest','INFORMATION_SCHEMA','sys','db_owner','db_accessadmin',
                   'db_securityadmin','db_ddladmin','db_backupoperator','db_datareader',
                   'db_datawriter','db_denydatareader','db_denydatawriter')
ORDER BY name;
"@
    if ($schemas.Rows.Count -gt 0) {
        [void]$full.AppendLine("-- 1. Custom Schemas")
        foreach ($s in $schemas.Rows) {
            $sn = Safe-Str $s.SchemaName
            $snEsc = $sn -replace "'", "''"
            [void]$full.AppendLine("IF SCHEMA_ID(N'$snEsc') IS NULL EXEC(N'CREATE SCHEMA $(Quote-SqlIdent $sn)');")
            [void]$full.AppendLine("GO")
        }
        [void]$full.AppendLine("")
    }

    # 2) Tables metadata (exclude SSMS diagram helper table)
    $tables = Query-Table @"
SELECT s.name AS SchemaName, t.name AS TableName
FROM sys.tables t
JOIN sys.schemas s ON t.schema_id = s.schema_id
WHERE t.is_ms_shipped = 0 AND t.name <> 'sysdiagrams'
ORDER BY s.name, t.name;
"@

    $cols = Query-Table @"
SELECT s.name AS SchemaName, t.name AS TableName, c.column_id, c.name AS ColumnName,
       ty.name AS DataType, c.max_length, c.precision, c.scale, c.is_nullable, c.is_identity,
       ic.seed_value, ic.increment_value,
       dc.name AS DefaultName, ISNULL(dc.definition, '') AS DefaultDef,
       ISNULL(cc.definition, '') AS ComputedDef, ISNULL(cc.is_persisted, 0) AS IsPersisted
FROM sys.tables t
JOIN sys.schemas s ON t.schema_id = s.schema_id
JOIN sys.columns c ON t.object_id = c.object_id
JOIN sys.types ty ON c.user_type_id = ty.user_type_id
LEFT JOIN sys.identity_columns ic ON c.object_id = ic.object_id AND c.column_id = ic.column_id
LEFT JOIN sys.default_constraints dc ON c.default_object_id = dc.object_id
LEFT JOIN sys.computed_columns cc ON t.object_id = cc.object_id AND c.column_id = cc.column_id
WHERE t.is_ms_shipped = 0 AND t.name <> 'sysdiagrams'
ORDER BY s.name, t.name, c.column_id;
"@

    $idxRows = Query-Table @"
SELECT s.name AS SchemaName, t.name AS TableName, i.name AS IndexName,
       i.type_desc AS TypeDesc, i.is_primary_key, i.is_unique_constraint, i.is_unique,
       ISNULL(i.filter_definition, '') AS FilterDef,
       ic.key_ordinal, ic.index_column_id, ic.is_included_column, ic.is_descending_key,
       c.name AS ColumnName
FROM sys.tables t
JOIN sys.schemas s ON t.schema_id = s.schema_id
JOIN sys.indexes i ON t.object_id = i.object_id
JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
JOIN sys.columns c ON ic.object_id = c.object_id AND ic.column_id = c.column_id
WHERE t.is_ms_shipped = 0 AND t.name <> 'sysdiagrams' AND i.type IN (1, 2) AND i.name IS NOT NULL
ORDER BY s.name, t.name, i.name, ic.is_included_column, ic.key_ordinal, ic.index_column_id;
"@

    $checkRows = Query-Table @"
SELECT s.name AS SchemaName, t.name AS TableName, cc.name AS ConstraintName,
       cc.definition AS CheckDef, cc.is_not_trusted
FROM sys.tables t
JOIN sys.schemas s ON t.schema_id = s.schema_id
JOIN sys.check_constraints cc ON t.object_id = cc.parent_object_id
WHERE t.is_ms_shipped = 0 AND t.name <> 'sysdiagrams'
ORDER BY s.name, t.name, cc.name;
"@

    $fkRows = Query-Table @"
SELECT fk.name AS FkName,
       ps.name AS ParentSchema, pt.name AS ParentTable, pc.name AS ParentCol,
       rs.name AS RefSchema, rt.name AS RefTable, rc.name AS RefCol,
       fkc.constraint_column_id,
       fk.delete_referential_action_desc AS OnDelete,
       fk.update_referential_action_desc AS OnUpdate,
       fk.is_not_trusted
FROM sys.foreign_keys fk
JOIN sys.tables pt ON fk.parent_object_id = pt.object_id
JOIN sys.schemas ps ON pt.schema_id = ps.schema_id
JOIN sys.tables rt ON fk.referenced_object_id = rt.object_id
JOIN sys.schemas rs ON rt.schema_id = rs.schema_id
JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id
JOIN sys.columns pc ON fkc.parent_object_id = pc.object_id AND fkc.parent_column_id = pc.column_id
JOIN sys.columns rc ON fkc.referenced_object_id = rc.object_id AND fkc.referenced_column_id = rc.column_id
WHERE pt.is_ms_shipped = 0 AND pt.name <> 'sysdiagrams' AND rt.name <> 'sysdiagrams'
ORDER BY ps.name, pt.name, fk.name, fkc.constraint_column_id;
"@

    $allIndexesSb = New-Object System.Text.StringBuilder
    [void]$full.AppendLine("-- 2. Tables (with PK, UNIQUE, DEFAULT, and CHECK constraints)")

    $indexCount = 0
    foreach ($t in $tables.Rows) {
        $sn = Safe-Str $t.SchemaName
        $tn = Safe-Str $t.TableName
        $fq = "$(Quote-SqlIdent $sn).$(Quote-SqlIdent $tn)"
        $fqLit = "$sn.$tn" -replace "'", "''"
        $filter = "SchemaName = '$(Escape-RowFilter $sn)' AND TableName = '$(Escape-RowFilter $tn)'"

        $sb = New-Object System.Text.StringBuilder
        [void]$sb.AppendLine("-- Table: $fq (schema-only executable DDL)")
        [void]$sb.AppendLine("IF OBJECT_ID(N'$fqLit', N'U') IS NULL")
        [void]$sb.AppendLine("BEGIN")
        [void]$sb.AppendLine("CREATE TABLE $fq (")

        $defLines = New-Object System.Collections.Generic.List[string]
        $tCols = @($cols.Select($filter))
        foreach ($c in $tCols) {
            $colIdent = Quote-SqlIdent (Safe-Str $c.ColumnName)
            $cmpDef = Safe-Str $c.ComputedDef
            if (-not [string]::IsNullOrEmpty($cmpDef)) {
                $persisted = if ([bool]$c.IsPersisted) { " PERSISTED" } else { "" }
                $defLines.Add("    $colIdent AS $cmpDef$persisted")
            } else {
                $typeSql = Format-ColumnType $c
                $idSql = ""
                if ([bool]$c.is_identity) {
                    $seed = if ($c.seed_value -is [DBNull]) { "1" } else { [string]$c.seed_value }
                    $inc = if ($c.increment_value -is [DBNull]) { "1" } else { [string]$c.increment_value }
                    $idSql = " IDENTITY($seed, $inc)"
                }
                $nullSql = if ([bool]$c.is_nullable) { "NULL" } else { "NOT NULL" }
                $defSql = ""
                $defaultDef = Safe-Str $c.DefaultDef
                if (-not [string]::IsNullOrEmpty($defaultDef)) {
                    $defNameRaw = Safe-Str $c.DefaultName
                    $defName = if ([string]::IsNullOrEmpty($defNameRaw)) { "" } else { " CONSTRAINT $(Quote-SqlIdent $defNameRaw)" }
                    $defSql = "$defName DEFAULT $defaultDef"
                }
                $defLines.Add("    $colIdent $typeSql$idSql $nullSql$defSql")
            }
        }

        $tIdxRows = @($idxRows.Select($filter))
        $idxNames = @($tIdxRows | ForEach-Object { Safe-Str $_.IndexName } | Select-Object -Unique)
        $standaloneIdx = New-Object System.Collections.Generic.List[string]

        foreach ($iname in $idxNames) {
            $iRows = @($tIdxRows | Where-Object { (Safe-Str $_.IndexName) -eq $iname })
            $first = $iRows[0]
            $keyCols = @($iRows | Where-Object { -not [bool]$_.is_included_column } | ForEach-Object {
                $dir = if ([bool]$_.is_descending_key) { " DESC" } else { " ASC" }
                "$(Quote-SqlIdent (Safe-Str $_.ColumnName))$dir"
            })
            $incCols = @($iRows | Where-Object { [bool]$_.is_included_column } | ForEach-Object {
                Quote-SqlIdent (Safe-Str $_.ColumnName)
            })
            $cluster = if ((Safe-Str $first.TypeDesc) -eq "CLUSTERED") { "CLUSTERED" } else { "NONCLUSTERED" }

            if ([bool]$first.is_primary_key) {
                $defLines.Add("    CONSTRAINT $(Quote-SqlIdent $iname) PRIMARY KEY $cluster ($($keyCols -join ', '))")
            } elseif ([bool]$first.is_unique_constraint) {
                $defLines.Add("    CONSTRAINT $(Quote-SqlIdent $iname) UNIQUE $cluster ($($keyCols -join ', '))")
            } else {
                $indexCount++
                $uniq = if ([bool]$first.is_unique) { "UNIQUE " } else { "" }
                $incSql = if ($incCols.Count -gt 0) { " INCLUDE ($($incCols -join ', '))" } else { "" }
                $filterDef = Safe-Str $first.FilterDef
                $fltSql = if (-not [string]::IsNullOrEmpty($filterDef)) { " WHERE $filterDef" } else { "" }
                $iLit = $iname -replace "'", "''"
                $stmt = "IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'$iLit' AND object_id = OBJECT_ID(N'$fqLit'))`n    CREATE $uniq$cluster INDEX $(Quote-SqlIdent $iname) ON $fq ($($keyCols -join ', '))$incSql$fltSql;`nGO"
                $standaloneIdx.Add($stmt)
            }
        }

        $tChecks = @($checkRows.Select($filter))
        foreach ($ck in $tChecks) {
            $defLines.Add("    CONSTRAINT $(Quote-SqlIdent (Safe-Str $ck.ConstraintName)) CHECK ($(Safe-Str $ck.CheckDef))")
        }

        for ($i = 0; $i -lt $defLines.Count; $i++) {
            $comma = if ($i -lt ($defLines.Count - 1)) { "," } else { "" }
            [void]$sb.AppendLine($defLines[$i] + $comma)
        }
        [void]$sb.AppendLine(");")
        [void]$sb.AppendLine("END;")
        [void]$sb.AppendLine("GO")

        $createOnly = $sb.ToString()
        [void]$full.AppendLine($createOnly)

        if ($standaloneIdx.Count -gt 0) {
            [void]$sb.AppendLine("")
            foreach ($sIdx in $standaloneIdx) {
                [void]$sb.AppendLine($sIdx)
                [void]$allIndexesSb.AppendLine($sIdx)
            }
        }

        Register-GeneratedFile ("Tables\" + $sn + "." + $tn + ".sql") $sb.ToString()
    }

    if ($allIndexesSb.Length -gt 0) {
        [void]$full.AppendLine("-- 3. Non-constraint Indexes")
        [void]$full.AppendLine($allIndexesSb.ToString())
        [void]$full.AppendLine("")
    }

    # 3) Foreign Keys
    $fkSb = New-Object System.Text.StringBuilder
    [void]$fkSb.AppendLine("-- Foreign Keys for $Database (run after all CREATE TABLE statements)")
    $fkNames = @($fkRows.Rows | ForEach-Object { "$(Safe-Str $_.ParentSchema)|$(Safe-Str $_.ParentTable)|$(Safe-Str $_.FkName)" } | Select-Object -Unique)
    foreach ($key in $fkNames) {
        $parts = $key.Split("|")
        $ps = $parts[0]; $pt = $parts[1]; $fkName = $parts[2]
        $kRows = @($fkRows.Rows | Where-Object {
            (Safe-Str $_.ParentSchema) -eq $ps -and (Safe-Str $_.ParentTable) -eq $pt -and (Safe-Str $_.FkName) -eq $fkName
        })
        $first = $kRows[0]
        $pCols = @($kRows | ForEach-Object { Quote-SqlIdent (Safe-Str $_.ParentCol) })
        $rCols = @($kRows | ForEach-Object { Quote-SqlIdent (Safe-Str $_.RefCol) })
        $pFq = "$(Quote-SqlIdent $ps).$(Quote-SqlIdent $pt)"
        $rFq = "$(Quote-SqlIdent (Safe-Str $first.RefSchema)).$(Quote-SqlIdent (Safe-Str $first.RefTable))"
        $fkIdent = Quote-SqlIdent $fkName
        $fkLit = $fkName -replace "'", "''"
        $onDel = Format-FkAction (Safe-Str $first.OnDelete)
        $onUpd = Format-FkAction (Safe-Str $first.OnUpdate)
        $delSql = if ($onDel) { " ON DELETE $onDel" } else { "" }
        $updSql = if ($onUpd) { " ON UPDATE $onUpd" } else { "" }
        $trustSql = if ([bool]$first.is_not_trusted) { "WITH NOCHECK" } else { "WITH CHECK" }

        [void]$fkSb.AppendLine("IF OBJECT_ID(N'$($ps -replace '''','''''').$fkLit', N'F') IS NULL")
        [void]$fkSb.AppendLine("    ALTER TABLE $pFq $trustSql ADD CONSTRAINT $fkIdent FOREIGN KEY ($($pCols -join ', ')) REFERENCES $rFq ($($rCols -join ', '))$delSql$updSql;")
        [void]$fkSb.AppendLine("GO")
    }
    Register-GeneratedFile "ForeignKeys\All_ForeignKeys.sql" $fkSb.ToString()
    if ($fkNames.Count -gt 0) {
        [void]$full.AppendLine("-- 4. Foreign Keys")
        [void]$full.AppendLine($fkSb.ToString())
        [void]$full.AppendLine("")
    }

    # 4) Functions (exclude SSMS diagram helper)
    $funcs = Query-Table @"
SELECT s.name AS SchemaName, o.name AS ObjName, ISNULL(OBJECT_DEFINITION(o.object_id), '') AS Def
FROM sys.objects o
JOIN sys.schemas s ON o.schema_id = s.schema_id
WHERE o.type IN ('FN','IF','TF') AND o.is_ms_shipped = 0 AND o.name <> 'fn_diagramobjects'
ORDER BY s.name, o.name;
"@
    if ($funcs.Rows.Count -gt 0) { [void]$full.AppendLine("-- 5. Functions") }
    foreach ($r in $funcs.Rows) {
        $def = (Safe-Str $r.Def).TrimEnd() + "`nGO`n"
        Register-GeneratedFile ("Functions\" + (Safe-Str $r.SchemaName) + "." + (Safe-Str $r.ObjName) + ".sql") $def
        [void]$full.AppendLine($def)
    }

    # 5) Views
    $views = Query-Table @"
SELECT s.name AS SchemaName, v.name AS ObjName, ISNULL(OBJECT_DEFINITION(v.object_id), '') AS Def
FROM sys.views v
JOIN sys.schemas s ON v.schema_id = s.schema_id
WHERE v.is_ms_shipped = 0
ORDER BY s.name, v.name;
"@
    if ($views.Rows.Count -gt 0) { [void]$full.AppendLine("-- 6. Views") }
    foreach ($r in $views.Rows) {
        $def = (Safe-Str $r.Def).TrimEnd() + "`nGO`n"
        Register-GeneratedFile ("Views\" + (Safe-Str $r.SchemaName) + "." + (Safe-Str $r.ObjName) + ".sql") $def
        [void]$full.AppendLine($def)
    }

    # 6) Stored Procedures (exclude SSMS diagram helpers)
    $procs = Query-Table @"
SELECT s.name AS SchemaName, p.name AS ObjName, ISNULL(OBJECT_DEFINITION(p.object_id), '') AS Def
FROM sys.procedures p
JOIN sys.schemas s ON p.schema_id = s.schema_id
WHERE p.is_ms_shipped = 0
  AND p.name NOT IN ('sp_alterdiagram','sp_creatediagram','sp_dropdiagram','sp_helpdiagramdefinition','sp_helpdiagrams','sp_renamediagram','sp_upgraddiagrams')
ORDER BY s.name, p.name;
"@
    if ($procs.Rows.Count -gt 0) { [void]$full.AppendLine("-- 7. Stored Procedures") }
    foreach ($r in $procs.Rows) {
        $def = (Safe-Str $r.Def).TrimEnd() + "`nGO`n"
        Register-GeneratedFile ("StoredProcedures\" + (Safe-Str $r.SchemaName) + "." + (Safe-Str $r.ObjName) + ".sql") $def
        [void]$full.AppendLine($def)
    }

    # 7) Triggers
    $triggers = Query-Table @"
SELECT s.name AS SchemaName, tr.name AS ObjName, ISNULL(OBJECT_DEFINITION(tr.object_id), '') AS Def
FROM sys.triggers tr
JOIN sys.objects o ON tr.parent_id = o.object_id
JOIN sys.schemas s ON o.schema_id = s.schema_id
WHERE tr.is_ms_shipped = 0 AND tr.parent_class = 1
ORDER BY s.name, tr.name;
"@
    if ($triggers.Rows.Count -gt 0) { [void]$full.AppendLine("-- 8. Triggers") }
    foreach ($r in $triggers.Rows) {
        $def = (Safe-Str $r.Def).TrimEnd() + "`nGO`n"
        Register-GeneratedFile ("Triggers\" + (Safe-Str $r.SchemaName) + "." + (Safe-Str $r.ObjName) + ".sql") $def
        [void]$full.AppendLine($def)
    }

    # 8) Deterministic combined script + hash manifest
    $fullSql = Normalize-Lf $full.ToString()
    $schemaHash = Get-Sha256Hex $fullSql
    Register-GeneratedFile "Full_Database_Schema.sql" $fullSql

    $manifest = @"
# Database Schema Export Manifest

- **Database:** ``$Database``
- **Schema Hash (SHA-256):** ``$schemaHash``
- **Tables:** $($tables.Rows.Count)
- **Indexes (non-constraint):** $indexCount
- **Foreign Keys:** $($fkNames.Count)
- **Functions:** $($funcs.Rows.Count)
- **Views:** $($views.Rows.Count)
- **Stored Procedures:** $($procs.Rows.Count)
- **Triggers:** $($triggers.Rows.Count)
- **Combined Bootstrap Script:** ``Database/Schema/Full_Database_Schema.sql``

> Deterministic schema-only export (zero business data, zero credentials, zero volatile timestamps).
"@
    Register-GeneratedFile "SCHEMA_MANIFEST.md" $manifest

    # 9) Diff against disk & detect added/updated/deleted managed files
    $managedSubDirs = @("Tables", "ForeignKeys", "Functions", "Views", "StoredProcedures", "Triggers")
    $addedCount = 0
    $updatedCount = 0
    $deletedCount = 0

    foreach ($kv in $generatedFiles.GetEnumerator()) {
        $fullPath = Join-Path $OutputRoot $kv.Key
        if (-not (Test-Path -LiteralPath $fullPath)) {
            $addedCount++
            if (-not $CheckOnly) {
                $dir = Split-Path -Parent $fullPath
                if (-not (Test-Path -LiteralPath $dir)) { [void][System.IO.Directory]::CreateDirectory($dir) }
                [System.IO.File]::WriteAllText($fullPath, $kv.Value, $utf8NoBom)
            }
        } else {
            $existing = Normalize-Lf ([System.IO.File]::ReadAllText($fullPath, $utf8NoBom))
            if ($existing -cne $kv.Value) {
                $updatedCount++
                if (-not $CheckOnly) {
                    [System.IO.File]::WriteAllText($fullPath, $kv.Value, $utf8NoBom)
                }
            }
        }
    }

    foreach ($sub in $managedSubDirs) {
        $subPath = Join-Path $OutputRoot $sub
        if (-not (Test-Path -LiteralPath $subPath)) { continue }
        $existingFiles = @(Get-ChildItem -LiteralPath $subPath -File -Filter "*.sql")
        foreach ($ef in $existingFiles) {
            $rel = "$sub\$($ef.Name)"
            if (-not $generatedFiles.ContainsKey($rel)) {
                $deletedCount++
                if (-not $CheckOnly) {
                    Remove-Item -LiteralPath $ef.FullName -Force
                }
            }
        }
    }

    $changed = ($addedCount + $updatedCount + $deletedCount) -gt 0
    Write-Host "  Tables: $($tables.Rows.Count) | Indexes: $indexCount | FKs: $($fkNames.Count) | Funcs: $($funcs.Rows.Count) | Views: $($views.Rows.Count) | Procs: $($procs.Rows.Count) | Triggers: $($triggers.Rows.Count)" -ForegroundColor Cyan
    Write-Host "  Hash: $schemaHash" -ForegroundColor DarkGray
    Write-Host "  Diff: +$addedCount added, ~$updatedCount updated, -$deletedCount deleted" -ForegroundColor Cyan

    if ($CheckOnly) {
        if ($changed) {
            Write-Host "SCHEMA_STATUS=OUT_OF_DATE" -ForegroundColor Yellow
            exit 2
        }
        Write-Host "SCHEMA_STATUS=UP_TO_DATE" -ForegroundColor Green
        exit 0
    }

    if ($changed) {
        Write-Host "SCHEMA_CHANGED=true" -ForegroundColor Green
        Write-Host "Full executable schema updated in $OutputRoot" -ForegroundColor Green
    } else {
        Write-Host "SCHEMA_CHANGED=false" -ForegroundColor Green
        Write-Host "Schema is already up to date - no files modified." -ForegroundColor Green
    }
}
finally {
    if ($conn.State -eq "Open") { $conn.Close() }
    $conn.Dispose()
}