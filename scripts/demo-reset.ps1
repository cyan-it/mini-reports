# Demo reset: run about 10 minutes before the talk, with the web app and Claude (MCP server) stopped.
#
#   - deletes the SQLite database; the next start of the web app or MCP server seeds it again
#     (3 published reports and 1 draft, all by humans, no AI drafts)
#   - empties the live agent log .agent-log/events.jsonl
#   - leaves demo/recorded-run.jsonl untouched
#
# Usage: pwsh scripts/demo-reset.ps1

param([string] $RepoRoot = (Split-Path -Parent $PSScriptRoot))

$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [Text.UTF8Encoding]::new($false)  # ✅/❌ and umlauts also when redirected

$database = if ($env:MINIREPORTS_DB) { $env:MINIREPORTS_DB } else { Join-Path $RepoRoot 'data/minireports.db' }
$liveLog = Join-Path $RepoRoot '.agent-log/events.jsonl'

try {
    foreach ($file in $database, "$database-wal", "$database-shm") {
        if (Test-Path $file) { Remove-Item $file -Force }
    }
}
catch {
    Write-Host "❌ Datenbank ist gesperrt: $database" -ForegroundColor Red
    Write-Host "   Web-App und MCP-Server beenden (Claude Desktop / Claude Code schließen), dann erneut ausführen." -ForegroundColor Red
    exit 1
}
Write-Host "✅ Datenbank gelöscht, wird beim nächsten Start neu befüllt: $database" -ForegroundColor Green

New-Item -ItemType Directory -Force (Split-Path -Parent $liveLog) | Out-Null
[IO.File]::WriteAllText($liveLog, '')
Write-Host "✅ Live-Log geleert: .agent-log/events.jsonl" -ForegroundColor Green
Write-Host "   demo/recorded-run.jsonl bleibt unverändert."
