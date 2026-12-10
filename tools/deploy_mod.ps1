param(
    [string]$ModsRoot = (Join-Path $env:USERPROFILE "AppData\LocalLow\Freehold Games\CavesOfQud\Mods")
)

$ErrorActionPreference = "Stop"
$RepoRoot = Split-Path -Parent $PSScriptRoot
$SourceDir = Join-Path $RepoRoot "mod\TraducaoPTBR"
$TargetDir = Join-Path $ModsRoot "TraducaoPTBR"

if (-not (Test-Path $SourceDir)) {
    throw "Diretório fonte do mod não encontrado: $SourceDir"
}

if (-not (Test-Path $ModsRoot)) {
    New-Item -ItemType Directory -Path $ModsRoot -Force | Out-Null
}

if (Test-Path $TargetDir) {
    Remove-Item -Path $TargetDir -Recurse -Force
}

Copy-Item -Path $SourceDir -Destination $TargetDir -Recurse -Force

$fileCount = (Get-ChildItem -Path $TargetDir -Recurse -File).Count
Write-Host "[OK] Mod TraducaoPTBR instalado com sucesso em: $TargetDir ($fileCount arquivos sincronizados)" -ForegroundColor Green
