# Envia o mod para o item existente na Oficina da Steam via SteamCMD (ferramenta oficial da Valve).
# Atualiza apenas os arquivos do mod e a nota de atualizacao. Titulo, descricao, capa e tags nao mudam.
#
# Uso:  powershell -ExecutionPolicy Bypass -File .\tools\publish_steam.ps1 -Usuario SEU_LOGIN -Nota "v1.0.2: correcoes"
#
# A senha e o codigo do Steam Guard sao pedidos pelo proprio SteamCMD na primeira vez. Este script nao os le nem grava.
param(
    [Parameter(Mandatory = $true)][string]$Usuario,
    [Parameter(Mandatory = $true)][string]$Nota,
    [string]$SteamCmdDir = (Join-Path $env:LOCALAPPDATA "steamcmd")
)

$ErrorActionPreference = "Stop"
$AppId = 333640
$RepoRoot = Split-Path -Parent $PSScriptRoot
$ModDir = Join-Path $RepoRoot "mod\TraducaoPTBR"
$manifest = Get-Content (Join-Path $ModDir "manifest.json") -Raw -Encoding UTF8 | ConvertFrom-Json
$workshop = Get-Content (Join-Path $ModDir "workshop.json") -Raw -Encoding UTF8 | ConvertFrom-Json
if (-not $workshop.WorkshopId) { throw "WorkshopId ausente em workshop.json." }

Write-Host "1/3 Validando e compilando o mod..." -ForegroundColor Cyan
python -I -X utf8 (Join-Path $RepoRoot "tools\validate_mod.py")
if ($LASTEXITCODE -ne 0) { throw "validate_mod.py falhou." }
powershell -ExecutionPolicy Bypass -File (Join-Path $RepoRoot "tools\verify_compile.ps1")
if ($LASTEXITCODE -ne 0) { throw "verify_compile.ps1 falhou." }

$exe = Join-Path $SteamCmdDir "steamcmd.exe"
if (-not (Test-Path $exe)) {
    Write-Host "2/3 Baixando o SteamCMD da Valve..." -ForegroundColor Cyan
    New-Item -ItemType Directory -Path $SteamCmdDir -Force | Out-Null
    $zip = Join-Path $SteamCmdDir "steamcmd.zip"
    [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
    Invoke-WebRequest "https://steamcdn-a.akamaihd.net/client/installer/steamcmd.zip" -OutFile $zip -UseBasicParsing
    Expand-Archive -Path $zip -DestinationPath $SteamCmdDir -Force
}

$notaVdf = ($Nota -replace '"', "'") -replace '[\r\n]+', ' '
$vdf = @"
"workshopitem"
{
    "appid" "$AppId"
    "publishedfileid" "$($workshop.WorkshopId)"
    "contentfolder" "$ModDir"
    "changenote" "$notaVdf"
}
"@
$vdfPath = Join-Path $env:TEMP "TraducaoPTBR_workshop.vdf"
[IO.File]::WriteAllText($vdfPath, $vdf, (New-Object Text.UTF8Encoding($false)))

Write-Host "Versao $($manifest.Version) -> https://steamcommunity.com/sharedfiles/filedetails/?id=$($workshop.WorkshopId)"
if ((Read-Host "Publicar para todos os inscritos? (s/n)") -ne "s") { Write-Host "Cancelado."; exit 0 }

Write-Host "3/3 Enviando..." -ForegroundColor Cyan
& $exe +login $Usuario +workshop_build_item $vdfPath +quit
if ($LASTEXITCODE -ne 0) { throw "SteamCMD terminou com codigo $LASTEXITCODE. Leia as mensagens acima." }
Write-Host "SteamCMD terminou. Confira a data de atualizacao na pagina da Oficina." -ForegroundColor Green
