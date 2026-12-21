#requires -Version 5.1
<#
.SYNOPSIS
    Builds the four AkiLink release assets into the repository's release/ folder.

.DESCRIPTION
    Reads the version from AkiLink.csproj and produces:
      1. release/AkiLink-v<Version>-win-x64-framework-dependent.exe  (single-file, needs .NET 10 Desktop Runtime)
      2. release/AkiLink-v<Version>-win-x64-self-contained.exe       (single-file, no runtime required)
      3. release/AkiLink-v<Version>-win-x64-self-contained.zip       (portable folder, no runtime required)
      4. release/AkiLink-v<Version>-win-x64-setup.exe                (Inno Setup installer, framework-dependent)
      plus release/SHA256SUMS-v<Version>.txt.

    Requirements: .NET 10 SDK pinned by global.json, Inno Setup 6 (ISCC.exe) on PATH or in
    %LOCALAPPDATA%\Programs\Inno Setup 6\. Works under Windows PowerShell 5.1 and PowerShell 7.

.PARAMETER Configuration
    Build configuration, default Release.

.PARAMETER Runtime
    .NET runtime identifier, default win-x64.

.PARAMETER IsccPath
    Explicit path to ISCC.exe. When omitted the script searches PATH and the default Inno Setup 6 location.

.PARAMETER KeepStaging
    Keep release/sc-staging and release/setup-staging after packaging.
#>
param(
    [string]$Configuration = 'Release',
    [string]$Runtime = 'win-x64',
    [string]$IsccPath,
    [switch]$KeepStaging
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

$repoRoot = Split-Path -Parent $PSScriptRoot
Set-Location $repoRoot

$csproj = Join-Path $repoRoot 'AkiLink.csproj'
if (-not (Test-Path $csproj)) { throw "AkiLink.csproj not found at $csproj" }

[xml]$project = Get-Content -Raw -Encoding UTF8 $csproj
$version = $null
foreach ($group in $project.Project.PropertyGroup) {
    if ($group.Version) { $version = [string]$group.Version; break }
}
if ([string]::IsNullOrWhiteSpace($version)) { throw 'Could not read <Version> from AkiLink.csproj' }
Write-Host "AkiLink version: $version"

$releaseDir = Join-Path $repoRoot 'release'
New-Item -ItemType Directory -Force -Path $releaseDir | Out-Null

$fdExe = Join-Path $releaseDir "AkiLink-v$version-win-x64-framework-dependent.exe"
$scExe = Join-Path $releaseDir "AkiLink-v$version-win-x64-self-contained.exe"
$scZip = Join-Path $releaseDir "AkiLink-v$version-win-x64-self-contained.zip"
$setupExe = Join-Path $releaseDir "AkiLink-v$version-win-x64-setup.exe"
$sumsFile = Join-Path $releaseDir "SHA256SUMS-v$version.txt"

$workRoot = Join-Path ([System.IO.Path]::GetTempPath()) "akilink-package-$version-$([Guid]::NewGuid().ToString('N'))"
$fdOut = Join-Path $workRoot 'framework-dependent-single'
$scOut = Join-Path $workRoot 'self-contained-single'
$scStaging = Join-Path $releaseDir 'sc-staging'
$setupStaging = Join-Path $releaseDir 'setup-staging'

function Invoke-Dotnet {
    param([string[]]$Arguments)
    & dotnet @Arguments
    if ($LASTEXITCODE -ne 0) { throw "dotnet $($Arguments -join ' ') failed with exit code $LASTEXITCODE" }
}

try {
    New-Item -ItemType Directory -Force -Path $workRoot | Out-Null

    Write-Host '[1/4] Publishing framework-dependent single-file exe...'
    Invoke-Dotnet @('publish', 'AkiLink.csproj', '-c', $Configuration, '-r', $Runtime,
        '--self-contained', 'false', '-p:PublishSingleFile=true',
        '-p:IncludeNativeLibrariesForSelfExtract=true',
        '-p:DebugType=None', '-p:DebugSymbols=false',
        '-o', $fdOut)
    Copy-Item -Force (Join-Path $fdOut 'AkiLink.exe') $fdExe

    Write-Host '[2/4] Publishing self-contained single-file exe...'
    Invoke-Dotnet @('publish', 'AkiLink.csproj', '-c', $Configuration, '-r', $Runtime,
        '--self-contained', 'true', '-p:PublishSingleFile=true',
        '-p:IncludeNativeLibrariesForSelfExtract=true',
        '-p:DebugType=None', '-p:DebugSymbols=false',
        '-o', $scOut)
    Copy-Item -Force (Join-Path $scOut 'AkiLink.exe') $scExe

    Write-Host '[3/4] Publishing portable folder + zip...'
    if (Test-Path $scStaging) { Remove-Item -Recurse -Force $scStaging }
    Invoke-Dotnet @('publish', 'AkiLink.csproj', '-c', $Configuration, '-r', $Runtime,
        '--self-contained', 'true', '-p:PublishSingleFile=false',
        '-p:DebugType=None', '-p:DebugSymbols=false',
        '-o', $scStaging)
    if (Test-Path $scZip) { Remove-Item -Force $scZip }
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    [System.IO.Compression.ZipFile]::CreateFromDirectory($scStaging, $scZip)
    if (-not $KeepStaging) { Remove-Item -Recurse -Force $scStaging }

    Write-Host '[4/4] Publishing framework-dependent folder + Inno Setup installer...'
    if (Test-Path $setupStaging) { Remove-Item -Recurse -Force $setupStaging }
    Invoke-Dotnet @('publish', 'AkiLink.csproj', '-c', $Configuration, '-r', $Runtime,
        '--self-contained', 'false', '-p:PublishSingleFile=false',
        '-p:DebugType=None', '-p:DebugSymbols=false',
        '-o', $setupStaging)

    if (-not $IsccPath) {
        $cmd = Get-Command 'ISCC.exe' -ErrorAction SilentlyContinue
        if ($cmd) {
            $IsccPath = $cmd.Source
        } else {
            $candidates = @(
                (Join-Path $env:LOCALAPPDATA 'Programs\Inno Setup 6\ISCC.exe'),
                (Join-Path ${env:ProgramFiles(x86)} 'Inno Setup 6\ISCC.exe'),
                (Join-Path $env:ProgramFiles 'Inno Setup 6\ISCC.exe')
            )
            foreach ($c in $candidates) {
                if ($c -and (Test-Path $c)) { $IsccPath = $c; break }
            }
        }
    }
    if (-not $IsccPath -or -not (Test-Path $IsccPath)) {
        throw 'ISCC.exe (Inno Setup 6) not found. Install Inno Setup 6 or pass -IsccPath.'
    }

    & $IsccPath '/Qp' (Join-Path $repoRoot 'AkiLink-setup.iss')
    if ($LASTEXITCODE -ne 0) { throw "ISCC.exe failed with exit code $LASTEXITCODE" }
    if (-not $KeepStaging) { Remove-Item -Recurse -Force $setupStaging }

    foreach ($artifact in @($fdExe, $scExe, $scZip, $setupExe)) {
        if (-not (Test-Path $artifact)) { throw "Expected artifact missing: $artifact" }
    }

    $lines = foreach ($artifact in @($fdExe, $scExe, $scZip, $setupExe)) {
        $hash = (Get-FileHash -Algorithm SHA256 -Path $artifact).Hash.ToLowerInvariant()
        "$hash  $(Split-Path -Leaf $artifact)"
    }
    [System.IO.File]::WriteAllText($sumsFile, (($lines -join "`n") + "`n"), [System.Text.Encoding]::ASCII)
    Write-Host "Wrote $sumsFile"
    Write-Host 'Packaging complete:'
    $lines | ForEach-Object { Write-Host "  $_" }
}
finally {
    if (Test-Path $workRoot) { Remove-Item -Recurse -Force $workRoot -ErrorAction SilentlyContinue }
}
