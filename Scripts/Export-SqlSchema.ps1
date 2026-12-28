<#
.SYNOPSIS
    Export complete executable SQL Server schema (schema-only, zero data) into Database/Schema/.
.DESCRIPTION
    Generates real runnable CREATE TABLE / PK / UQ / CHECK / INDEX / FOREIGN KEY /
    FUNCTION / VIEW / STORED PROCEDURE / TRIGGER scripts plus a combined
    Database/Schema/Full_Database_Schema.sql bootstrap file.
    Compatible with Windows PowerShell 5.1 and SQL Server 2014-2022 (including Express).
.EXAMPLE
    powershell -ExecutionPolicy Bypass -File .\Scripts\Export-SqlSchema.ps1
    powershell -ExecutionPolicy Bypass -File .\Scripts\Export-SqlSchema.ps1 -ServerInstance ".\SQLEXPRESS" -Database "AlRowad_ERP_Dev"
#>
[CmdletBinding()]
param(
    [string]$ServerInstance = ".\SQLEXPRESS",
    [string]$Database = "AlRowad_ERP_Dev",
    [string]$OutputRoot = "",
    [switch]$UseSqlAuth,
    [string]$Username = "",
    [string]$Password = ""
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

$repoRoot = (git rev-parse --show-toplevel 2>$null)
if ([string]::IsNullOrWhiteSpace($repoRoot)) { $repoRoot = (Get-Location).Path }
if ([string]::IsNullOrWhiteSpace($OutputRoot)) { $OutputRoot = Join-Path $repoRoot "Database\Schema" }

$csBuilder = New-Object System.Data.SqlClient.SqlConnectionStringBuilder
$csBuilder["Data Source"] = $ServerInstance
$csBuilder["Initial Catalog"] = $Database
$csBuilder["TrustServerCertificate"] = $true
if ($UseSqlAuth) {
    $csBuilder["Integrated Security"] = $false
    $csBuilder["User ID"] = $Username
    $csBuilder["Password"] = $Password
} else {
    $csBuilder["Integrated Security"] = $true
}

$conn = New-Object System.Data.SqlClient.SqlConnection($csBuilder.ConnectionString)

function Write-Utf8NoBom([string]$Path, [string]$Content) {
    $dir = Split-Path -Parent $Path
    if (-not (Test-Path -LiteralPath $dir)) { [void][System.IO.Directory]::CreateDirectory($dir) }
    $enc = New-Object System.Text.UTF8Encoding($false)
    [System.IO.File]::WriteAllText($Path, ($Content -replace "`r`n", "`n"), $enc)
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
    return $dt
}

function Format-ColumnType($c) {
    $type = [string]$c.DataType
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
    $conn.Open()

    $full = New-Object System.Text.StringBuilder
    [void]$full.AppendLine("-- =============================================================================")
    [void]$full.AppendLine("-- AlRowad_ERP Full Database Schema Snapshot (SCHEMA ONLY - ZERO DATA)")
    [void]$full.AppendLine("-- Database: $Database")
    [void]$full.AppendLine("-- Exported: $((Get-Date).ToString('yyyy-MM-dd HH:mm:ss'))")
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
            $sn = [string]$s.SchemaName
            $snEsc = $sn -replace "'", "''"
            [void]$full.AppendLine("IF SCHEMA_ID(N'$snEsc') IS NULL EXEC(N'CREATE SCHEMA $(Quote-SqlIdent $sn)');")
            [void]$full.AppendLine("GO")
        }
        [void]$full.AppendLine("")
    }

    # 2) Tables metadata
    $tables = Query-Table @"
SELECT s.name AS SchemaName, t.name AS TableName
FROM sys.tables t
JOIN sys.schemas s ON t.schema_id = s.schema_id
WHERE t.is_ms_shipped = 0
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
WHERE t.is_ms_shipped = 0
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
WHERE t.is_ms_shipped = 0 AND i.type IN (1, 2) AND i.name IS NOT NULL
ORDER BY s.name, t.name, i.name, ic.is_included_column, ic.key_ordinal, ic.index_column_id;
"@

    $checkRows = Query-Table @"
SELECT s.name AS SchemaName, t.name AS TableName, cc.name AS ConstraintName,
       cc.definition AS CheckDef, cc.is_not_trusted
FROM sys.tables t
JOIN sys.schemas s ON t.schema_id = s.schema_id
JOIN sys.check_constraints cc ON t.object_id = cc.parent_object_id
WHERE t.is_ms_shipped = 0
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
WHERE pt.is_ms_shipped = 0
ORDER BY ps.name, pt.name, fk.name, fkc.constraint_column_id;
"@

    # Clean stale .schema.sql pseudo-files if present in Tables/
    $tablesDir = Join-Path $OutputRoot "Tables"
    if (Test-Path -LiteralPath $tablesDir) {
        Get-ChildItem -LiteralPath $tablesDir -Filter "*.schema.sql" -ErrorAction SilentlyContinue | Remove-Item -Force
    }

    $allIndexesSb = New-Object System.Text.StringBuilder
    [void]$full.AppendLine("-- 2. Tables (with PK, UNIQUE, DEFAULT, and CHECK constraints)")

    $indexCount = 0
    foreach ($t in $tables.Rows) {
        $sn = [string]$t.SchemaName
        $tn = [string]$t.TableName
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
            $colIdent = Quote-SqlIdent ([string]$c.ColumnName)
            $cmpDef = [string]$c.ComputedDef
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
                if (-not [string]::IsNullOrEmpty([string]$c.DefaultDef)) {
                    $defName = if ($c.DefaultName -is [DBNull] -or [string]::IsNullOrEmpty([string]$c.DefaultName)) { "" } else { " CONSTRAINT $(Quote-SqlIdent ([string]$c.DefaultName))" }
                    $defSql = "$defName DEFAULT $([string]$c.DefaultDef)"
                }
                $defLines.Add("    $colIdent $typeSql$idSql $nullSql$defSql")
            }
        }

        # Group indexes for this table
        $tIdxRows = @($idxRows.Select($filter))
        $idxNames = @($tIdxRows | ForEach-Object { [string]$_.IndexName } | Select-Object -Unique)
        $standaloneIdx = New-Object System.Collections.Generic.List[string]

        foreach ($iname in $idxNames) {
            $iRows = @($tIdxRows | Where-Object { [string]$_.IndexName -eq $iname })
            $first = $iRows[0]
            $keyCols = @($iRows | Where-Object { -not [bool]$_.is_included_column } | ForEach-Object {
                $dir = if ([bool]$_.is_descending_key) { " DESC" } else { " ASC" }
                "$(Quote-SqlIdent ([string]$_.ColumnName))$dir"
            })
            $incCols = @($iRows | Where-Object { [bool]$_.is_included_column } | ForEach-Object {
                Quote-SqlIdent ([string]$_.ColumnName)
            })
            $cluster = if ([string]$first.TypeDesc -eq "CLUSTERED") { "CLUSTERED" } else { "NONCLUSTERED" }

            if ([bool]$first.is_primary_key) {
                $defLines.Add("    CONSTRAINT $(Quote-SqlIdent $iname) PRIMARY KEY $cluster ($($keyCols -join ', '))")
            } elseif ([bool]$first.is_unique_constraint) {
                $defLines.Add("    CONSTRAINT $(Quote-SqlIdent $iname) UNIQUE $cluster ($($keyCols -join ', '))")
            } else {
                $indexCount++
                $uniq = if ([bool]$first.is_unique) { "UNIQUE " } else { "" }
                $incSql = if ($incCols.Count -gt 0) { " INCLUDE ($($incCols -join ', '))" } else { "" }
                $fltSql = if (-not [string]::IsNullOrEmpty([string]$first.FilterDef)) { " WHERE $([string]$first.FilterDef)" } else { "" }
                $iLit = $iname -replace "'", "''"
                $stmt = "IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'$iLit' AND object_id = OBJECT_ID(N'$fqLit'))`n    CREATE $uniq$cluster INDEX $(Quote-SqlIdent $iname) ON $fq ($($keyCols -join ', '))$incSql$fltSql;`nGO"
                $standaloneIdx.Add($stmt)
            }
        }

        # Check constraints
        $tChecks = @($checkRows.Select($filter))
        foreach ($ck in $tChecks) {
            $defLines.Add("    CONSTRAINT $(Quote-SqlIdent ([string]$ck.ConstraintName)) CHECK ($([string]$ck.CheckDef))")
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

        $tableFile = Join-Path $OutputRoot ("Tables\" + $sn + "." + $tn + ".sql")
        Write-Utf8NoBom $tableFile $sb.ToString()
    }

    if ($allIndexesSb.Length -gt 0) {
        [void]$full.AppendLine("-- 3. Non-constraint Indexes")
        [void]$full.AppendLine($allIndexesSb.ToString())
        [void]$full.AppendLine("")
    }

    # 3) Foreign Keys (separate file + appended after tables)
    $fkSb = New-Object System.Text.StringBuilder
    [void]$fkSb.AppendLine("-- Foreign Keys for $Database (run after all CREATE TABLE statements)")
    $fkNames = @($fkRows.Rows | ForEach-Object { "$($_.ParentSchema)|$($_.ParentTable)|$($_.FkName)" } | Select-Object -Unique)
    foreach ($key in $fkNames) {
        $parts = $key.Split("|")
        $ps = $parts[0]; $pt = $parts[1]; $fkName = $parts[2]
        $kRows = @($fkRows.Rows | Where-Object {
            [string]$_.ParentSchema -eq $ps -and [string]$_.ParentTable -eq $pt -and [string]$_.FkName -eq $fkName
        })
        $first = $kRows[0]
        $pCols = @($kRows | ForEach-Object { Quote-SqlIdent ([string]$_.ParentCol) })
        $rCols = @($kRows | ForEach-Object { Quote-SqlIdent ([string]$_.RefCol) })
        $pFq = "$(Quote-SqlIdent $ps).$(Quote-SqlIdent $pt)"
        $rFq = "$(Quote-SqlIdent ([string]$first.RefSchema)).$(Quote-SqlIdent ([string]$first.RefTable))"
        $fkIdent = Quote-SqlIdent $fkName
        $fkLit = $fkName -replace "'", "''"
        $onDel = Format-FkAction ([string]$first.OnDelete)
        $onUpd = Format-FkAction ([string]$first.OnUpdate)
        $delSql = if ($onDel) { " ON DELETE $onDel" } else { "" }
        $updSql = if ($onUpd) { " ON UPDATE $onUpd" } else { "" }
        $trustSql = if ([bool]$first.is_not_trusted) { "WITH NOCHECK" } else { "WITH CHECK" }

        [void]$fkSb.AppendLine("IF OBJECT_ID(N'$($ps -replace '''','''''').$fkLit', N'F') IS NULL")
        [void]$fkSb.AppendLine("    ALTER TABLE $pFq $trustSql ADD CONSTRAINT $fkIdent FOREIGN KEY ($($pCols -join ', ')) REFERENCES $rFq ($($rCols -join ', '))$delSql$updSql;")
        [void]$fkSb.AppendLine("GO")
    }
    Write-Utf8NoBom (Join-Path $OutputRoot "ForeignKeys\All_ForeignKeys.sql") $fkSb.ToString()
    if ($fkNames.Count -gt 0) {
        [void]$full.AppendLine("-- 4. Foreign Keys")
        [void]$full.AppendLine($fkSb.ToString())
        [void]$full.AppendLine("")
    }

    # 4) Functions
    $funcs = Query-Table @"
SELECT s.name AS SchemaName, o.name AS ObjName, ISNULL(OBJECT_DEFINITION(o.object_id), '') AS Def
FROM sys.objects o
JOIN sys.schemas s ON o.schema_id = s.schema_id
WHERE o.type IN ('FN','IF','TF') AND o.is_ms_shipped = 0
ORDER BY s.name, o.name;
"@
    if ($funcs.Rows.Count -gt 0) { [void]$full.AppendLine("-- 5. Functions") }
    foreach ($r in $funcs.Rows) {
        $def = ([string]$r.Def).TrimEnd() + "`nGO`n"
        Write-Utf8NoBom (Join-Path $OutputRoot ("Functions\" + $r.SchemaName + "." + $r.ObjName + ".sql")) $def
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
        $def = ([string]$r.Def).TrimEnd() + "`nGO`n"
        Write-Utf8NoBom (Join-Path $OutputRoot ("Views\" + $r.SchemaName + "." + $r.ObjName + ".sql")) $def
        [void]$full.AppendLine($def)
    }

    # 6) Stored Procedures
    $procs = Query-Table @"
SELECT s.name AS SchemaName, p.name AS ObjName, ISNULL(OBJECT_DEFINITION(p.object_id), '') AS Def
FROM sys.procedures p
JOIN sys.schemas s ON p.schema_id = s.schema_id
WHERE p.is_ms_shipped = 0
ORDER BY s.name, p.name;
"@
    if ($procs.Rows.Count -gt 0) { [void]$full.AppendLine("-- 7. Stored Procedures") }
    foreach ($r in $procs.Rows) {
        $def = ([string]$r.Def).TrimEnd() + "`nGO`n"
        Write-Utf8NoBom (Join-Path $OutputRoot ("StoredProcedures\" + $r.SchemaName + "." + $r.ObjName + ".sql")) $def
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
        $def = ([string]$r.Def).TrimEnd() + "`nGO`n"
        Write-Utf8NoBom (Join-Path $OutputRoot ("Triggers\" + $r.SchemaName + "." + $r.ObjName + ".sql")) $def
        [void]$full.AppendLine($def)
    }

    # 8) Combined Full Schema Bootstrap File + Manifest
    Write-Utf8NoBom (Join-Path $OutputRoot "Full_Database_Schema.sql") $full.ToString()

    $manifest = @"
# Database Schema Export Manifest

- **Database:** ``$Database``
- **Exported At:** ``$((Get-Date).ToString('yyyy-MM-dd HH:mm:ss'))``
- **Tables:** $($tables.Rows.Count)
- **Indexes (non-constraint):** $indexCount
- **Foreign Keys:** $($fkNames.Count)
- **Functions:** $($funcs.Rows.Count)
- **Views:** $($views.Rows.Count)
- **Stored Procedures:** $($procs.Rows.Count)
- **Triggers:** $($triggers.Rows.Count)
- **Combined Bootstrap Script:** ``Database/Schema/Full_Database_Schema.sql``

> Schema-only export (zero business data, zero credentials).
"@
    Write-Utf8NoBom (Join-Path $OutputRoot "SCHEMA_MANIFEST.md") $manifest

    Write-Host "Full executable schema exported to $OutputRoot" -ForegroundColor Green
    Write-Host "  Tables: $($tables.Rows.Count) | Indexes: $indexCount | FKs: $($fkNames.Count) | Funcs: $($funcs.Rows.Count) | Views: $($views.Rows.Count) | Procs: $($procs.Rows.Count) | Triggers: $($triggers.Rows.Count)" -ForegroundColor Cyan
    Write-Host "  Combined file: $(Join-Path $OutputRoot 'Full_Database_Schema.sql')" -ForegroundColor Cyan
}
finally {
    if ($conn.State -eq "Open") { $conn.Close() }
    $conn.Dispose()
}