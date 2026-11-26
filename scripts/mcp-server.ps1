# Starts the Mini-Reports MCP server (stdio) from a temporary copy of its build output.
# Why: a running server locks src/MiniReports.Mcp/bin, and then `dotnet build` / `dotnet test` fail while
# Claude is connected. The copy is deleted when the server exits.
#
# stdout belongs to the MCP protocol: this script never writes to it; messages go to stderr.
# Uses the last build; it does not build. Run `dotnet build` first.

param([string] $BuildDir)

$ErrorActionPreference = 'Stop'
$repo = Split-Path -Parent $PSScriptRoot
if (-not $BuildDir) { $BuildDir = Join-Path $repo 'src/MiniReports.Mcp/bin/Debug/net11.0' }

if (-not (Test-Path (Join-Path $BuildDir 'MiniReports.Mcp.dll'))) {
    [Console]::Error.WriteLine("MiniReports.Mcp is not built (no MiniReports.Mcp.dll in $BuildDir). Run: dotnet build")
    exit 1
}

# Run from the copy, but keep using the repo's database (RepoPaths would otherwise look next to the copy).
if (-not $env:MINIREPORTS_DB) { $env:MINIREPORTS_DB = Join-Path $repo 'data/minireports.db' }

$copy = Join-Path ([IO.Path]::GetTempPath()) "minireports-mcp-$([Guid]::NewGuid().ToString('N'))"
Copy-Item $BuildDir $copy -Recurse
try {
    # Start-Process -NoNewWindow hands our stdin/stdout to dotnet directly, so PowerShell never re-encodes the protocol.
    $server = Start-Process dotnet -ArgumentList "`"$(Join-Path $copy 'MiniReports.Mcp.dll')`"" -NoNewWindow -Wait -PassThru
    exit $server.ExitCode
}
finally {
    Remove-Item $copy -Recurse -Force -ErrorAction SilentlyContinue
}
