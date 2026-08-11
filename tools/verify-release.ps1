param(
    [switch]$AllowPendingReview,
    [switch]$SkipUnity
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$RepoRoot = Split-Path -Parent $PSScriptRoot
Set-Location $RepoRoot

function Resolve-Python {
    foreach ($Name in @('python','python3','python.exe','python3.exe')) {
        $Command = Get-Command $Name -ErrorAction SilentlyContinue
        if ($Command -and $Command.Source -and $Command.Source -notmatch '(?i)\\WindowsApps\\') {
            return $Command.Source
        }
    }

    $Py = Get-Command py.exe -ErrorAction SilentlyContinue

    if ($Py) {
        $Output = @(& $Py.Source -3 -c 'import sys; print(sys.executable)' 2>&1)

        if ($LASTEXITCODE -eq 0) {
            $Candidate = $Output |
                ForEach-Object { "$_".Trim() } |
                Where-Object {
                    $_ -and (Test-Path -LiteralPath $_ -PathType Leaf)
                } |
                Select-Object -First 1

            if ($Candidate) {
                return $Candidate
            }
        }
    }

    throw 'Python 3.11 or later is required.'
}

if (-not $SkipUnity) {
    & (Join-Path $RepoRoot 'tools\invoke-unity-validation.ps1')
}

$Python = Resolve-Python
$Arguments = @((Join-Path $RepoRoot 'tools\verify_package.py'))

if ($AllowPendingReview) {
    $Arguments += '--allow-pending-review'
}

& $Python @Arguments
$PackageExit = $LASTEXITCODE

if ($PackageExit -ne 0) {
    throw "Traffic System Lite package verification failed with exit code $PackageExit."
}

Write-Host 'TRAFFIC SYSTEM LITE RELEASE VERIFICATION PASSED' -ForegroundColor Green
