<#
.SYNOPSIS
    Refills the workflow message lists of Snapshots.Application.cs from the
    captured application-workflow-message-format*-sse fixtures.

.DESCRIPTION
    The WorkflowMessageFormat(Plus)SseWorkflowMessages lists hold the workflow
    message of every chunk of the two cases, as C# records. Their content
    strings are JSON with heavy escaping and the nodeExecTime inside them
    changes on every replay of Update-Snapshots.ps1, so they are copied by
    this script instead of by hand:

        pwsh scripts/Update-Snapshots.ps1 -RedactAuth -Case application-workflow-message-format-sse,application-workflow-message-format-plus-sse
        pwsh scripts/Update-ApplicationWorkflowMessages.ps1

    The ResponseModel of the two cases (request id, token counts) still needs
    to be synced by hand. An empty content is written as string.Empty (SA1122).
#>
param()

$ErrorActionPreference = 'Stop'

$repoRoot = $PSScriptRoot
while ($repoRoot -and -not (Test-Path (Join-Path $repoRoot '.git'))) {
    $parent = Split-Path $repoRoot -Parent
    if ($parent -eq $repoRoot) { break }
    $repoRoot = $parent
}
if (-not (Test-Path (Join-Path $repoRoot '.git'))) {
    throw "Could not locate repo root (.git) from '$PSScriptRoot'."
}

$snapPath = Join-Path $repoRoot 'test/Cnblogs.DashScope.Tests.Shared/Utils/Snapshots.Application.cs'
$rawDir = Join-Path $repoRoot 'test/Cnblogs.DashScope.Tests.Shared/RawHttpData'

function ConvertTo-CsString([string]$value) {
    if ($value.Length -eq 0) { return 'string.Empty' }
    $sb = [System.Text.StringBuilder]::new()
    [void]$sb.Append('"')
    foreach ($ch in $value.ToCharArray()) {
        switch ([string]$ch) {
            '\' { [void]$sb.Append('\\') }
            '"' { [void]$sb.Append('\"') }
            "`n" { [void]$sb.Append('\n') }
            "`r" { [void]$sb.Append('\r') }
            "`t" { [void]$sb.Append('\t') }
            default { [void]$sb.Append($ch) }
        }
    }
    [void]$sb.Append('"')
    return $sb.ToString()
}

function Get-Entries([string]$caseName) {
    $lines = Get-Content -LiteralPath (Join-Path $rawDir "$caseName.response.body.txt") -Encoding utf8
    $entries = [System.Collections.Generic.List[string]]::new()
    foreach ($line in $lines) {
        if (-not $line.StartsWith('data:')) { continue }
        $output = ($line.Substring(5) | ConvertFrom-Json).output
        $message = $output.workflow_message
        # the last chunk carries the final text and usage instead of a workflow message
        if ($null -eq $message) { $entries.Add('            null'); continue }
        $parent = if ($message.PSObject.Properties.Name -contains 'parent_node_id') {
            ', ' + (ConvertTo-CsString $message.parent_node_id)
        }
        else { '' }
        $completed = if ($message.node_is_completed) { 'true' } else { 'false' }
        $entries.Add(
            '            new(' + (ConvertTo-CsString $message.node_status) + ', ' + (ConvertTo-CsString $message.node_type) +
            ', ' + $message.node_msg_seq_id + ', ' + (ConvertTo-CsString $message.node_name) + ', new ApplicationMessage(' +
            (ConvertTo-CsString $message.message.role) + ', ' + (ConvertTo-CsString $message.message.content) + '), ' +
            $completed + ', ' + (ConvertTo-CsString $message.node_id) + $parent + ')')
    }
    return ,$entries
}

function Set-List([string]$content, [string]$fieldName, [string[]]$entries, [string]$newLine) {
    # the body of "public static readonly List<ApplicationWorkflowMessage?> <fieldName> = new() { ... };"
    $pattern = '(?<head>public static readonly List<ApplicationWorkflowMessage\?> ' + [regex]::Escape($fieldName) +
        ' = new\(\)\r?\n[ \t]*\{\r?\n)(?<body>[\s\S]*?)(?<tail>\r?\n[ \t]*\};)'
    $match = [regex]::Match($content, $pattern)
    if (-not $match.Success) { throw "Could not find the list $fieldName in $snapPath" }
    $body = $match.Groups['body']
    return $content.Substring(0, $body.Index) + ($entries -join $newLine) + $content.Substring($body.Index + $body.Length)
}

$bytes = [System.IO.File]::ReadAllBytes($snapPath)
$hasBom = $bytes.Length -ge 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF
$content = [System.IO.File]::ReadAllText($snapPath, [System.Text.Encoding]::UTF8)
$newLine = if ($content.Contains("`r`n")) { "`r`n" } else { "`n" }

$pairs = @(
    @{ Case = 'application-workflow-message-format-sse'; Field = 'WorkflowMessageFormatSseWorkflowMessages' },
    @{ Case = 'application-workflow-message-format-plus-sse'; Field = 'WorkflowMessageFormatPlusSseWorkflowMessages' }
)
foreach ($pair in $pairs) {
    $entries = Get-Entries $pair.Case
    $lines = @($entries | Select-Object -SkipLast 1 | ForEach-Object { $_ + ',' }) + @($entries[$entries.Count - 1])
    $content = Set-List $content $pair.Field $lines $newLine
    Write-Host ("  {0}: {1} entries" -f $pair.Field, $entries.Count)
}
[System.IO.File]::WriteAllText($snapPath, $content, [System.Text.UTF8Encoding]::new($hasBom))
