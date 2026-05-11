param(
  [ValidateSet('win-x64','win-x86','win-arm64')]
  [string]$Rid = 'win-x64',

  [switch]$SelfContained,
  [switch]$SingleFile
)

$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent $PSScriptRoot
Set-Location $repoRoot

$project = Join-Path $repoRoot 'SecureEmailApp\krkrdkdk.csproj'
$outDir = Join-Path $repoRoot ("dist\krkrdkdk\$Rid")

$props = @()
if ($SingleFile) {
  $props += '/p:PublishSingleFile=true'
  $props += '/p:IncludeNativeLibrariesForSelfExtract=true'
  $props += '/p:EnableCompressionInSingleFile=true'
}

$self = if ($SelfContained) { 'true' } else { 'false' }

Write-Host "Publishing: RID=$Rid  SelfContained=$self  SingleFile=$($SingleFile.IsPresent)" -ForegroundColor Cyan

if (Test-Path $outDir) {
  Remove-Item -Recurse -Force $outDir
}

dotnet publish $project -c Release -r $Rid --self-contained $self -o $outDir @props

Write-Host "\nOutput: $outDir" -ForegroundColor Green
Write-Host "Tip: Copy the whole dist folder to the target machine. If SelfContained=true, .NET is NOT required." -ForegroundColor Yellow

