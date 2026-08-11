param(
    [string]$RepoRoot = (Split-Path -Parent $PSScriptRoot),
    [switch]$CaptureEvidence
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
Set-Location $RepoRoot

function Resolve-UnityEditor {
    $Candidates = New-Object System.Collections.Generic.List[string]

    if ($env:UNITY_EXE) {
        [void]$Candidates.Add($env:UNITY_EXE)
    }

    [void]$Candidates.Add(
        'C:\Program Files\Unity\Hub\Editor\2022.3.62f1\Editor\Unity.exe')

    $HubRoot = 'C:\Program Files\Unity\Hub\Editor'

    if (Test-Path -LiteralPath $HubRoot -PathType Container) {
        Get-ChildItem `
            -LiteralPath $HubRoot `
            -Directory `
            -Filter '2022.3.*' |
        Sort-Object Name -Descending |
        ForEach-Object {
            [void]$Candidates.Add(
                (Join-Path $_.FullName 'Editor\Unity.exe'))
        }
    }

    foreach ($Candidate in $Candidates) {
        if ($Candidate -and (Test-Path -LiteralPath $Candidate -PathType Leaf)) {
            return $Candidate
        }
    }

    throw 'Unity 2022.3 LTS was not found.'
}

function Copy-PackageContent {
    param(
        [string]$SourceRoot,
        [string]$DestinationRoot
    )

    foreach ($Relative in @(
        'package.json'
        'Runtime'
        'Editor'
        'Tests'
        'Samples~'
        'README.md'
        'CHANGELOG.md'
        'LICENSE.md'
    )) {
        $Source = Join-Path $SourceRoot $Relative

        if (-not (Test-Path -LiteralPath $Source))
        {
            continue
        }

        $Destination = Join-Path $DestinationRoot $Relative

        if (Test-Path -LiteralPath $Source -PathType Container) {
            Copy-Item `
                -LiteralPath $Source `
                -Destination $Destination `
                -Recurse `
                -Force
        }
        else {
            New-Item `
                -ItemType Directory `
                -Force `
                -Path (Split-Path $Destination -Parent) |
            Out-Null

            Copy-Item `
                -LiteralPath $Source `
                -Destination $Destination `
                -Force
        }
    }
}

$Unity = Resolve-UnityEditor
$VersionLine = & $Unity -version 2>&1 | Select-Object -First 1
Write-Host $VersionLine

$WorkRoot = Join-Path `
    $env:TEMP `
    ('TrafficSystemLite-UnityProof-' + [guid]::NewGuid().ToString('N'))

$ProjectRoot = Join-Path $WorkRoot 'BlankProject'
$AssetsRoot = Join-Path $ProjectRoot 'Assets'
$EmbeddedPackage = Join-Path `
    $ProjectRoot `
    'Packages\com.codieshannon.traffic-system-lite'

$Artifacts = Join-Path $RepoRoot 'artifacts\unity-validation'
$TestResults = Join-Path $Artifacts 'editmode-results.xml'
$TestLog = Join-Path $Artifacts 'editmode.log'
$CaptureLog = Join-Path $Artifacts 'capture.log'

New-Item `
    -ItemType Directory `
    -Force `
    -Path $ProjectRoot, $AssetsRoot, $EmbeddedPackage, $Artifacts |
Out-Null

try {
    Copy-PackageContent `
        -SourceRoot $RepoRoot `
        -DestinationRoot $EmbeddedPackage

    $ManifestRoot = Join-Path $ProjectRoot 'Packages'
    New-Item -ItemType Directory -Force -Path $ManifestRoot | Out-Null

    $Manifest = @'
{
  "dependencies": {
    "com.unity.test-framework": "1.1.33",
    "com.unity.ugui": "1.0.0"
  }
}
'@

    [System.IO.File]::WriteAllText(
        (Join-Path $ManifestRoot 'manifest.json'),
        $Manifest.Replace("`r`n","`n").Replace("`r","`n"),
        (New-Object System.Text.UTF8Encoding($false))
    )

    $ProjectSettings = Join-Path $ProjectRoot 'ProjectSettings'
    New-Item -ItemType Directory -Force -Path $ProjectSettings | Out-Null

    [System.IO.File]::WriteAllText(
        (Join-Path $ProjectSettings 'ProjectVersion.txt'),
        "m_EditorVersion: 2022.3.62f1`n",
        (New-Object System.Text.UTF8Encoding($false))
    )

    Remove-Item -LiteralPath $TestResults -Force -ErrorAction SilentlyContinue
    Remove-Item -LiteralPath $TestLog -Force -ErrorAction SilentlyContinue

    $TestArguments = @(
        '-batchmode'
        '-nographics'
        '-projectPath'
        '.'
        '-runTests'
        '-testPlatform'
        'EditMode'
        '-testResults'
        $TestResults
        '-logFile'
        $TestLog
    )

    $TestProcess = Start-Process `
        -FilePath $Unity `
        -ArgumentList $TestArguments `
        -WorkingDirectory $ProjectRoot `
        -Wait `
        -PassThru

    $UnityExit = $TestProcess.ExitCode

    if (
        $UnityExit -ne 0 -or
        -not (Test-Path -LiteralPath $TestResults -PathType Leaf)
    ) {
        throw (
            "Unity EditMode validation failed with exit code $UnityExit.`r`n" +
            (Get-Content -LiteralPath $TestLog -Raw -ErrorAction SilentlyContinue)
        )
    }

    [xml]$Xml = Get-Content -LiteralPath $TestResults -Raw
    $Total = [int]$Xml.'test-run'.total
    $Passed = [int]$Xml.'test-run'.passed
    $Failed = [int]$Xml.'test-run'.failed

    if ($Total -ne 16 -or $Passed -ne 16 -or $Failed -ne 0) {
        throw "Expected 16/16 Unity EditMode tests, got total=$Total passed=$Passed failed=$Failed."
    }

    if ($CaptureEvidence) {
        $EditorRoot = Join-Path $ProjectRoot 'Assets\Editor'
        New-Item -ItemType Directory -Force -Path $EditorRoot | Out-Null

        Copy-Item `
            -LiteralPath (Join-Path $RepoRoot 'tools\unity\EvidenceCapture.cs') `
            -Destination (Join-Path $EditorRoot 'EvidenceCapture.cs') `
            -Force

        $EvidenceRoot = Join-Path $RepoRoot 'docs\screenshot-groups'
        $env:TSL_EVIDENCE_ROOT = $EvidenceRoot

        Remove-Item -LiteralPath $CaptureLog -Force -ErrorAction SilentlyContinue

        try {
            $CaptureArguments = @(
                '-batchmode'
                '-projectPath'
                '.'
                '-executeMethod'
                'TrafficSystemLiteEvidenceCapture.Generate'
                '-logFile'
                $CaptureLog
                '-quit'
            )

            $CaptureProcess = Start-Process `
                -FilePath $Unity `
                -ArgumentList $CaptureArguments `
                -WorkingDirectory $ProjectRoot `
                -Wait `
                -PassThru

            $CaptureExit = $CaptureProcess.ExitCode
        }
        finally {
            Remove-Item Env:\TSL_EVIDENCE_ROOT -ErrorAction SilentlyContinue
        }

        if ($CaptureExit -ne 0) {
            throw (
                "Unity evidence capture failed with exit code $CaptureExit.`r`n" +
                (Get-Content -LiteralPath $CaptureLog -Raw -ErrorAction SilentlyContinue)
            )
        }

        $Screenshots = @(
            Get-ChildItem `
                -LiteralPath $EvidenceRoot `
                -Recurse `
                -File `
                -Filter '*.png'
        )

        if ($Screenshots.Count -ne 8) {
            throw "Expected 8 Unity-native screenshots, found $($Screenshots.Count)."
        }
    }

    $Summary = [ordered]@{
        schemaVersion = 1
        project = 'Traffic System Lite'
        version = '1.0.0'
        unityExecutable = $Unity
        unityVersion = "$VersionLine"
        blankProjectImport = 'passed'
        editModeTests = 'passed'
        editModeTestCount = 16
        evidenceCaptured = [bool]$CaptureEvidence
        recordedUtc = [DateTimeOffset]::UtcNow.ToString('O')
    }

    [System.IO.File]::WriteAllText(
        (Join-Path $Artifacts 'unity-validation.json'),
        (($Summary | ConvertTo-Json -Depth 10) + "`n"),
        (New-Object System.Text.UTF8Encoding($false))
    )

    Write-Host 'TRAFFIC SYSTEM LITE UNITY VALIDATION PASSED' -ForegroundColor Green
    Write-Host 'Blank-project import: passed'
    Write-Host 'EditMode tests:       16/16 passed'

    if ($CaptureEvidence) {
        Write-Host 'Native screenshots:   8'
    }
}
finally {
    Remove-Item `
        -LiteralPath $WorkRoot `
        -Recurse `
        -Force `
        -ErrorAction SilentlyContinue
}
