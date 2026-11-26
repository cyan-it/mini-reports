# Agent Flight Recorder
# Called by Claude Code for PreToolUse, PostToolUse, UserPromptSubmit and Stop (see .claude/settings.json).
# Appends one JSON line per event to .agent-log/events.jsonl.
#
# Rule: this script must never block or fail the agent. Everything is wrapped in try/catch,
# it does no network calls, and it always exits 0. If something goes wrong, the event is lost, nothing more.

$ErrorActionPreference = 'Stop'
$MaxSummaryLength = 200

function Limit([string] $text) {
    if ([string]::IsNullOrEmpty($text)) { return $null }
    $text = $text -replace '\s+', ' '
    if ($text.Length -le $MaxSummaryLength) { return $text }
    return $text.Substring(0, $MaxSummaryLength) + [char]0x2026  # …
}

function Get-Summary($hookEvent) {
    if ($hookEvent.hook_event_name -eq 'UserPromptSubmit') { return $hookEvent.prompt }
    if ($hookEvent.hook_event_name -eq 'Stop') { return $null }

    # Pick the one field that says what the tool is doing; never log whole file contents.
    $toolInput = $hookEvent.tool_input
    if ($null -eq $toolInput) { return $null }
    foreach ($field in 'command', 'file_path', 'notebook_path', 'pattern', 'url', 'description') {
        if ($toolInput.$field) { return [string] $toolInput.$field }
    }
    return $toolInput | ConvertTo-Json -Compress -Depth 3
}

function Get-TestOutcome($hookEvent) {
    # Only finished shell calls that ran "dotnet test"; the outcome comes from its summary line.
    if ($hookEvent.hook_event_name -ne 'PostToolUse') { return $null }
    if ($hookEvent.tool_name -notin 'Bash', 'PowerShell') { return $null }
    if ([string] $hookEvent.tool_input.command -notmatch 'dotnet\s+test') { return $null }

    $response = $hookEvent.tool_response
    $output = if ($response -is [string]) { $response } else { $response | ConvertTo-Json -Compress -Depth 5 }
    if ($output -match 'Failed!|Fehler!') { return 'failed' }
    if ($output -match 'Passed!|Bestanden!') { return 'passed' }
    return $null
}

try {
    # Claude Code sends UTF-8; [Console]::In would decode with the console code page (e.g. 850) and garble umlauts.
    $stdin = [IO.StreamReader]::new([Console]::OpenStandardInput(), [Text.UTF8Encoding]::new($false))
    $hookEvent = $stdin.ReadToEnd() | ConvertFrom-Json

    $record = [ordered]@{
        ts              = [DateTime]::UtcNow.ToString('o')
        hook_event_name = $hookEvent.hook_event_name
        tool_name       = $hookEvent.tool_name
        summary         = Limit (Get-Summary $hookEvent)
        session_id      = $hookEvent.session_id
    }
    $testOutcome = Get-TestOutcome $hookEvent
    if ($testOutcome) { $record.test_outcome = $testOutcome }

    $projectDir = if ($env:CLAUDE_PROJECT_DIR) { $env:CLAUDE_PROJECT_DIR } else { (Get-Location).Path }
    $logDir = Join-Path $projectDir '.agent-log'
    [IO.Directory]::CreateDirectory($logDir) | Out-Null

    $line = ($record | ConvertTo-Json -Compress) + "`n"
    [IO.File]::AppendAllText((Join-Path $logDir 'events.jsonl'), $line, [Text.UTF8Encoding]::new($false))
}
catch {
    # Swallow everything: observability must never break the thing it observes.
}

exit 0
