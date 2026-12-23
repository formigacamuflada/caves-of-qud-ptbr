param(
    [string]$OutDir = ""
)

$ErrorActionPreference = "Stop"
$RepoRoot = Split-Path -Parent $PSScriptRoot
$ModDir = Join-Path $RepoRoot "mod\TraducaoPTBR"
$ManifestPath = Join-Path $ModDir "manifest.json"

if (-not (Test-Path $ManifestPath)) {
    throw "manifest.json nao encontrado em: $ManifestPath"
}

Write-Host "1/3 Validando arquivos XML/JSON do mod..." -ForegroundColor Cyan
python -I -X utf8 (Join-Path $RepoRoot "tools\validate_mod.py")
if ($LASTEXITCODE -ne 0) {
    throw "validate_mod.py falhou (codigo $LASTEXITCODE)."
}

Write-Host "2/3 Compilando scripts C# contra as DLLs do jogo..." -ForegroundColor Cyan
powershell -ExecutionPolicy Bypass -File (Join-Path $RepoRoot "tools\verify_compile.ps1")
if ($LASTEXITCODE -ne 0) {
    throw "verify_compile.ps1 falhou (codigo $LASTEXITCODE)."
}

$manifest = Get-Content -Path $ManifestPath -Raw -Encoding UTF8 | ConvertFrom-Json
$version = if ($manifest.Version) { $manifest.Version } else { "0.0.0" }

if ([string]::IsNullOrWhiteSpace($OutDir)) {
    $OutDir = Join-Path $RepoRoot "dist"
}
if (-not (Test-Path $OutDir)) {
    New-Item -ItemType Directory -Path $OutDir -Force | Out-Null
}

$zipName = "TraducaoPTBR-v$version.zip"
$zipPath = Join-Path $OutDir $zipName
if (Test-Path $zipPath) {
    Remove-Item -Path $zipPath -Force
}

Write-Host "3/3 Empacotando $zipName..." -ForegroundColor Cyan
Compress-Archive -Path $ModDir -DestinationPath $zipPath -CompressionLevel Optimal

$sizeMB = [Math]::Round((Get-Item $zipPath).Length / 1MB, 2)
$fileCount = (Get-ChildItem -Path $ModDir -Recurse -File).Count
Write-Host "[OK] Release gerado: $zipPath ($sizeMB MB, $fileCount arquivos dentro de TraducaoPTBR/)" -ForegroundColor Green
