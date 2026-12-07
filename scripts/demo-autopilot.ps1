# Autopilot demo (spec 004): plays the three demo moments on its own in a full-screen Edge window.
#
#   Reuses a running web app on https://localhost:7171; otherwise builds the solution, starts the app and stops it
#   again at the end. Scene 4 creates the AI draft through the real MCP server (scripts/mcp-server.ps1).
#   Scene 5 waits for YOUR click on "Ja, veröffentlichen" - the autopilot never publishes.
#
#   Keys in the browser window: Space = pause/resume, → = next scene, Esc = end.
#
# Usage: pwsh scripts/demo-autopilot.ps1 [-Speed 1.5]
#        Extra arguments go to the autopilot, e.g. --headless --screenshots <dir> for a test run.

param(
    [double] $Speed = 1,
    [Parameter(ValueFromRemainingArguments)] [string[]] $AutopilotArgs = @()
)

$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [Text.UTF8Encoding]::new($false)
$repo = Split-Path -Parent $PSScriptRoot
$url = 'https://localhost:7171'

function Test-App {
    try { Invoke-WebRequest "$url/reports" -SkipCertificateCheck -UseBasicParsing -TimeoutSec 2 | Out-Null; return $true }
    catch { return $false }
}

$appWasRunning = Test-App
if ($appWasRunning) {
    Write-Host "Web-App läuft schon auf $url – wird mitbenutzt."
    # The running app locks its own bin folder, so only build what the autopilot needs.
    foreach ($project in 'tools/MiniReports.Autopilot', 'src/MiniReports.Mcp') {
        dotnet build (Join-Path $repo $project) --nologo -v quiet
        if ($LASTEXITCODE) { exit $LASTEXITCODE }
    }
}
else {
    dotnet build $repo --nologo -v quiet
    if ($LASTEXITCODE) { exit $LASTEXITCODE }
}

$web = $null
try {
    if (-not $appWasRunning) {
        Write-Host "Starte Web-App auf $url …"
        $env:ASPNETCORE_ENVIRONMENT = 'Development'
        $log = Join-Path ([IO.Path]::GetTempPath()) 'minireports-autopilot-web.log'
        $web = Start-Process dotnet -ArgumentList "`"$repo/src/MiniReports.Web/bin/Debug/net11.0/MiniReports.Web.dll`"", '--urls', $url `
            -WorkingDirectory (Join-Path $repo 'src/MiniReports.Web') -NoNewWindow -PassThru `
            -RedirectStandardOutput $log -RedirectStandardError "$log.err"
        $deadline = [DateTime]::UtcNow.AddSeconds(60)
        while (-not (Test-App)) {
            if ($web.HasExited -or [DateTime]::UtcNow -gt $deadline) { throw "Web-App startet nicht, siehe $log" }
            Start-Sleep -Milliseconds 500
        }
    }

    $speedText = $Speed.ToString([Globalization.CultureInfo]::InvariantCulture)
    & dotnet "$repo/tools/MiniReports.Autopilot/bin/Debug/net11.0/MiniReports.Autopilot.dll" --url $url --speed $speedText @AutopilotArgs
    $exitCode = $LASTEXITCODE
}
finally {
    if ($web -and -not $web.HasExited) {
        Stop-Process -Id $web.Id -Force
        Write-Host 'Web-App gestoppt.'
    }
}
exit $exitCode
