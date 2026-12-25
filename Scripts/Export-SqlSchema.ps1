[CmdletBinding()]
param(
    [string]$ServerInstance = "localhost",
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

function Query-Table([string]$Sql) {
    $cmd = $conn.CreateCommand()
    $cmd.CommandText = $Sql
    $cmd.CommandTimeout = 120
    $da = New-Object System.Data.SqlClient.SqlDataAdapter($cmd)
    $dt = New-Object System.Data.DataTable
    [void]$da.Fill($dt)
    return $dt
}

try {
    $conn.Open()

    # 1) Stored Procedures
    $procs = Query-Table @"
SELECT s.name AS SchemaName, p.name AS ObjName, ISNULL(OBJECT_DEFINITION(p.object_id), '') AS Def
FROM sys.procedures p
JOIN sys.schemas s ON p.schema_id = s.schema_id
WHERE p.is_ms_shipped = 0
ORDER BY s.name, p.name;
"@
    foreach ($r in $procs.Rows) {
        $file = Join-Path $OutputRoot ("StoredProcedures\" + $r.SchemaName + "." + $r.ObjName + ".sql")
        Write-Utf8NoBom $file ($r.Def.TrimEnd() + "`nGO`n")
    }

    # 2) Views
    $views = Query-Table @"
SELECT s.name AS SchemaName, v.name AS ObjName, ISNULL(OBJECT_DEFINITION(v.object_id), '') AS Def
FROM sys.views v
JOIN sys.schemas s ON v.schema_id = s.schema_id
WHERE v.is_ms_shipped = 0
ORDER BY s.name, v.name;
"@
    foreach ($r in $views.Rows) {
        $file = Join-Path $OutputRoot ("Views\" + $r.SchemaName + "." + $r.ObjName + ".sql")
        Write-Utf8NoBom $file ($r.Def.TrimEnd() + "`nGO`n")
    }

    # 3) Functions
    $funcs = Query-Table @"
SELECT s.name AS SchemaName, o.name AS ObjName, ISNULL(OBJECT_DEFINITION(o.object_id), '') AS Def
FROM sys.objects o
JOIN sys.schemas s ON o.schema_id = s.schema_id
WHERE o.type IN ('FN','IF','TF') AND o.is_ms_shipped = 0
ORDER BY s.name, o.name;
"@
    foreach ($r in $funcs.Rows) {
        $file = Join-Path $OutputRoot ("Functions\" + $r.SchemaName + "." + $r.ObjName + ".sql")
        Write-Utf8NoBom $file ($r.Def.TrimEnd() + "`nGO`n")
    }

    # 4) Tables snapshot (columns + PK/UQ/IDX + FKs) - schema only, no data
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
       ISNULL(dc.definition, '') AS DefaultDef, ISNULL(cc.definition, '') AS ComputedDef
FROM sys.tables t
JOIN sys.schemas s ON t.schema_id = s.schema_id
JOIN sys.columns c ON t.object_id = c.object_id
JOIN sys.types ty ON c.user_type_id = ty.user_type_id
LEFT JOIN sys.default_constraints dc ON c.default_object_id = dc.object_id
LEFT JOIN sys.computed_columns cc ON t.object_id = cc.object_id AND c.column_id = cc.column_id
WHERE t.is_ms_shipped = 0
ORDER BY s.name, t.name, c.column_id;
"@
    foreach ($t in $tables.Rows) {
        $sb = New-Object System.Text.StringBuilder
        [void]$sb.AppendLine("-- Schema-only snapshot: [$($t.SchemaName)].[$($t.TableName)]")
        $rows = @($cols.Select("SchemaName = '$($t.SchemaName)' AND TableName = '$($t.TableName)'"))
        foreach ($c in $rows) {
            $type = $c.DataType
            if ($type -in @('nvarchar','nchar','varchar','char','varbinary')) {
                $len = if ($c.max_length -eq -1) { 'MAX' } elseif ($type -like 'n*') { [int]($c.max_length / 2) } else { $c.max_length }
                $type = "$type($len)"
            } elseif ($type -in @('decimal','numeric')) {
                $type = "$type($($c.precision),$($c.scale))"
            }
            $nullTxt = if ($c.is_nullable) { 'NULL' } else { 'NOT NULL' }
            $idTxt   = if ($c.is_identity) { ' IDENTITY' } else { '' }
            $defTxt  = if ($c.DefaultDef) { " DEFAULT $($c.DefaultDef)" } else { '' }
            $cmpTxt  = if ($c.ComputedDef) { " AS $($c.ComputedDef)" } else { '' }
            [void]$sb.AppendLine("  [$($c.ColumnName)] $type$idTxt $nullTxt$defTxt$cmpTxt")
        }
        $file = Join-Path $OutputRoot ("Tables\" + $t.SchemaName + "." + $t.TableName + ".schema.sql")
        Write-Utf8NoBom $file $sb.ToString()
    }

    Write-Host "Schema exported to $OutputRoot (Tables: $($tables.Rows.Count), Procs: $($procs.Rows.Count), Views: $($views.Rows.Count), Funcs: $($funcs.Rows.Count))" -ForegroundColor Green
}
finally {
    if ($conn.State -eq 'Open') { $conn.Close() }
    $conn.Dispose()
}