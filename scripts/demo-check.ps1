# Demo health check: run before the talk (after scripts/demo-reset.ps1). Only reads, never creates a draft.
#
#   build + tests, starts its own web app on http://localhost:5299 (the demo app on 7171 is not touched),
#   checks /talk, /flight-recorder and /reports, starts the MCP server via scripts/mcp-server.ps1 and checks
#   its tools, checks that the autopilot's browser starts, then stops everything and prints a green/red checklist. Exit code 0 only if all checks pass.
#
# It builds into .artifacts/demo-check, so a running demo app or a connected MCP server can't lock the build.
#
# Usage: pwsh scripts/demo-check.ps1

$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [Text.UTF8Encoding]::new($false)  # ✅/❌ and umlauts also when redirected
$repo = Split-Path -Parent $PSScriptRoot
$artifacts = Join-Path $repo '.artifacts/demo-check'
$webUrl = 'http://localhost:5299'
$expectedTools = 'create_report_draft', 'get_report_result', 'list_report_definitions', 'query_orders'
$results = [Collections.Generic.List[object]]::new()

function Check([string] $name, [bool] $ok, [string] $detail = '') {
    $results.Add([pscustomobject]@{ Name = $name; Ok = $ok; Detail = $detail })
    $mark = if ($ok) { '✅' } else { '❌' }
    $color = if ($ok) { 'Green' } else { 'Red' }
    Write-Host "$mark $name$(if ($detail) { " – $detail" })" -ForegroundColor $color
}

function Invoke-Quiet([string[]] $command) {
    $output = & $command[0] $command[1..($command.Length - 1)] 2>&1 | Out-String
    return @{ Ok = $LASTEXITCODE -eq 0; Output = $output }
}

# Sends JSON-RPC requests over stdio and returns the response with the given id.
function Invoke-McpRequest($process, [hashtable] $message) {
    $process.StandardInput.WriteLine(($message | ConvertTo-Json -Compress -Depth 10))
    if (-not $message.ContainsKey('id')) { return $null }
    $deadline = [DateTime]::UtcNow.AddSeconds(30)
    while ([DateTime]::UtcNow -lt $deadline) {
        $line = $process.StandardOutput.ReadLine()
        if ($null -eq $line) { throw 'MCP-Server hat die Verbindung beendet.' }
        if (-not $line.StartsWith('{')) { continue }
        $response = $line | ConvertFrom-Json
        if ($response.id -eq $message.id) { return $response }
    }
    throw 'Keine Antwort vom MCP-Server (Timeout).'
}

Write-Host "Mini-Reports Demo-Check`n"

# ---- Build and tests ----
$build = Invoke-Quiet @('dotnet', 'build', $repo, '--artifacts-path', $artifacts, '--nologo', '-v', 'quiet')
Check 'Build' $build.Ok $(if (-not $build.Ok) { ($build.Output -split "`n" | Select-String 'error' | Select-Object -First 1) })

if ($build.Ok) {
    $test = Invoke-Quiet @('dotnet', 'test', $repo, '--artifacts-path', $artifacts, '--no-build', '--nologo')
    $summary = ($test.Output -split "`n" | Select-String 'Passed!|Failed!|Bestanden!|Fehler!' | Select-Object -Last 1)
    Check 'Tests' $test.Ok "$summary".Trim()
}

# ---- Web app ----
$web = $null
$webLog = Join-Path $artifacts 'web.log'
$portBusy = Get-NetTCPConnection -LocalPort 5299 -State Listen -ErrorAction SilentlyContinue
if ($portBusy) {
    Check 'Web-App gestartet' $false 'Port 5299 ist schon belegt'
}
elseif ($build.Ok) {
    $env:ASPNETCORE_ENVIRONMENT = 'Development'
    try {
        $web = Start-Process dotnet -ArgumentList "`"$artifacts/bin/MiniReports.Web/debug/MiniReports.Web.dll`"", '--urls', $webUrl `
            -WorkingDirectory (Join-Path $repo 'src/MiniReports.Web') -NoNewWindow -PassThru `
            -RedirectStandardOutput $webLog -RedirectStandardError "$webLog.err"
    }
    finally {
        Remove-Item Env:ASPNETCORE_ENVIRONMENT
    }
}

try {
    if ($web) {
        $pages = [ordered]@{ '/talk' = 'Agent Loop'; '/flight-recorder' = 'Agent Flight Recorder'; '/reports' = 'Berichte' }
        $deadline = [DateTime]::UtcNow.AddSeconds(30)
        $up = $false
        while (-not $up -and [DateTime]::UtcNow -lt $deadline -and -not $web.HasExited) {
            try { Invoke-WebRequest "$webUrl/reports" -UseBasicParsing -TimeoutSec 2 | Out-Null; $up = $true }
            catch { Start-Sleep -Milliseconds 500 }
        }
        Check 'Web-App gestartet' $up $(if ($up) { $webUrl } else { "siehe $webLog" })

        if ($up) {
            foreach ($page in $pages.GetEnumerator()) {
                try {
                    $response = Invoke-WebRequest "$webUrl$($page.Key)" -UseBasicParsing -TimeoutSec 10
                    $ok = $response.StatusCode -eq 200 -and $response.Content.Contains($page.Value)
                    Check "Seite $($page.Key)" $ok "HTTP $($response.StatusCode)"
                }
                catch {
                    Check "Seite $($page.Key)" $false $_.Exception.Message
                }
            }
        }
    }

    # ---- MCP server ----
    if ($build.Ok) {
        $start = [Diagnostics.ProcessStartInfo]::new('pwsh')
        foreach ($arg in '-NoProfile', '-NonInteractive', '-File', (Join-Path $repo 'scripts/mcp-server.ps1'),
                         '-BuildDir', "$artifacts/bin/MiniReports.Mcp/debug") { $start.ArgumentList.Add($arg) }
        $start.RedirectStandardInput = $true
        $start.RedirectStandardOutput = $true
        $start.RedirectStandardError = $true
        $start.UseShellExecute = $false
        $mcp = [Diagnostics.Process]::Start($start)
        try {
            Invoke-McpRequest $mcp @{ jsonrpc = '2.0'; id = 1; method = 'initialize'; params = @{
                protocolVersion = '2025-06-18'; capabilities = @{}; clientInfo = @{ name = 'demo-check'; version = '1' } } } | Out-Null
            Invoke-McpRequest $mcp @{ jsonrpc = '2.0'; method = 'notifications/initialized' } | Out-Null

            $tools = (Invoke-McpRequest $mcp @{ jsonrpc = '2.0'; id = 2; method = 'tools/list' }).result.tools.name | Sort-Object
            Check 'MCP-Server listet seine Tools' (($tools -join ',') -eq ($expectedTools -join ',')) ($tools -join ', ')

            $list = Invoke-McpRequest $mcp @{ jsonrpc = '2.0'; id = 3; method = 'tools/call'; params = @{ name = 'list_report_definitions'; arguments = @{} } }
            $aiDrafts = @($list.result.structuredContent.reports | Where-Object { $_.createdBy -eq 'ai' -and $_.status -eq 'Draft' }).Count
            Check 'Keine KI-Entwürfe in der Datenbank' ($aiDrafts -eq 0) $(if ($aiDrafts) { "$aiDrafts gefunden – scripts/demo-reset.ps1 ausführen" })
        }
        catch {
            Check 'MCP-Server listet seine Tools' $false $_.Exception.Message
        }
        finally {
            $mcp.StandardInput.Close()
            if (-not $mcp.WaitForExit(10000)) { $mcp.Kill($true) }
        }
    }
}
finally {
    if ($web -and -not $web.HasExited) { Stop-Process -Id $web.Id -Force }
}

# ---- Autopilot (spec 004): only starts the browser once, never plays the demo ----
if ($build.Ok) {
    $autopilot = Invoke-Quiet @('dotnet', "$artifacts/bin/MiniReports.Autopilot/debug/MiniReports.Autopilot.dll", '--check')
    Check 'Autopilot: Browser startet' $autopilot.Ok "$($autopilot.Output)".Trim()
}

# ---- Demo content ----
Check 'Spec-Review vorhanden' (Test-Path (Join-Path $repo 'specs/002-demo-feature/review.md')) 'specs/002-demo-feature/review.md'
Check 'Aufgezeichneter Lauf vorhanden' (Test-Path (Join-Path $repo 'demo/recorded-run.jsonl')) 'demo/recorded-run.jsonl'

$failed = @($results | Where-Object { -not $_.Ok }).Count
Write-Host ''
if ($failed -eq 0) {
    Write-Host "Alles grün ($($results.Count) Checks)." -ForegroundColor Green
    exit 0
}
Write-Host "$failed von $($results.Count) Checks rot." -ForegroundColor Red
exit 1
