param(
    [string]$Destination = 'C:\Projects\TrafficSystemLite',
    [switch]$InitializeGit
)

$ErrorActionPreference = 'Stop'
$Source = Split-Path -Parent $MyInvocation.MyCommand.Path

if (Test-Path $Destination) {
    throw "Destination already exists: $Destination"
}

New-Item -ItemType Directory -Force -Path $Destination | Out-Null

Get-ChildItem -LiteralPath $Source -Force |
Where-Object { $_.Name -ne (Split-Path $MyInvocation.MyCommand.Path -Leaf) } |
Copy-Item -Destination $Destination -Recurse -Force

if ($InitializeGit) {
    Set-Location $Destination
    git init
    git branch -M main
    git add -A
    git commit -m 'feat: establish Traffic System Lite generated two-SG baseline'
}

Write-Host ''
Write-Host 'Traffic System Lite installed:' -ForegroundColor Green
Write-Host $Destination
Write-Host ''
Write-Host 'Run tools\verify-release.ps1 before creating a public repository.'
