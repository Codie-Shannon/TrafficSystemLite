$ErrorActionPreference = 'Stop'
$RepoRoot = Split-Path -Parent $PSScriptRoot
Set-Location $RepoRoot

$Python = Get-Command python -ErrorAction SilentlyContinue
if (-not $Python) {
    $Python = Get-Command py -ErrorAction SilentlyContinue
}
if (-not $Python) {
    throw 'Python 3.11 or later is required for repository verification.'
}

& $Python.Source .\tools\verify_release.py
if ($LASTEXITCODE -ne 0) {
    throw 'Static repository verification failed.'
}

Write-Host 'Unity package source validation only. Import into Unity 2022.3 LTS for native proof.' -ForegroundColor Yellow

Write-Host ''
Write-Host 'TRAFFIC SYSTEM LITE GENERATED BASELINE VERIFIED' -ForegroundColor Green
