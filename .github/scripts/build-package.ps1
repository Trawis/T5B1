# Builds, checks and tests the trainer for one game version, then packages its DLL and localization into a zip.
# Example: ./.github/scripts/build-package.ps1 -GameVersion Beta2 -Zip Trainer_v5.4.0_Beta2.zip -Version 5.4.0
param(
  [Parameter(Mandatory = $true)]
  [ValidateSet('Beta1', 'Beta2')]
  [string] $GameVersion,

  [Parameter(Mandatory = $true)]
  [string] $Zip,

  [Parameter(Mandatory = $true)]
  [string] $Version
)

$ErrorActionPreference = 'Stop'

function Invoke-Checked {
  param([string] $Command, [string[]] $Arguments)

  & $Command @Arguments
  if ($LASTEXITCODE -ne 0) {
    throw "$Command $($Arguments -join ' ') failed with exit code $LASTEXITCODE."
  }
}

# MSBuild reads environment variables as properties, so build, format and test all target this game version.
$env:GameVersion = $GameVersion

Invoke-Checked dotnet @('build', 'SoftwareIncTrainer.sln', '--configuration', 'Release', '--no-incremental', "--property:Version=$Version")
Invoke-Checked dotnet @('format', 'SoftwareIncTrainer.sln', '--verify-no-changes')
Invoke-Checked dotnet @('test', 'SoftwareIncTrainer.sln', '--configuration', 'Release', '--no-build')

$stage = Join-Path 'release' $GameVersion
New-Item -ItemType Directory -Path $stage | Out-Null
Copy-Item src/bin/Release/net46/Trainer_v5.dll $stage
Copy-Item -Recurse assets/Localization (Join-Path $stage 'Trainer.Localization')
Compress-Archive -Path (Join-Path $stage '*') -DestinationPath $Zip
