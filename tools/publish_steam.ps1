# Envia o mod para o item existente na Oficina da Steam via SteamCMD (ferramenta oficial da Valve).
# Atualiza os arquivos do mod e a nota de atualizacao. Titulo, capa e tags nao mudam.
# Com -ComDescricao, tambem troca a descricao da pagina pelo campo Description do workshop.json.
#
# Uso (nota em arquivo UTF-8 com acentos, quebras de linha e BBCode - recomendado):
#   powershell -ExecutionPolicy Bypass -File .\tools\publish_steam.ps1 -Usuario SEU_LOGIN -ArquivoNota .\dist\nota-steam.txt -ComDescricao
# Uso (nota curta em linha unica):
#   powershell -ExecutionPolicy Bypass -File .\tools\publish_steam.ps1 -Usuario SEU_LOGIN -Nota "v1.0.3: resumo"
#
# A senha e o codigo do Steam Guard sao pedidos pelo proprio SteamCMD na primeira vez. Este script nao os le nem grava.
[CmdletBinding(DefaultParameterSetName = "NotaTexto")]
param(
    [Parameter(Mandatory = $true)][string]$Usuario,
    [Parameter(Mandatory = $true, ParameterSetName = "NotaTexto")][string]$Nota,
    [Parameter(Mandatory = $true, ParameterSetName = "NotaArquivo")][string]$ArquivoNota,
    [switch]$ComDescricao,
    [string]$SteamCmdDir = (Join-Path $env:LOCALAPPDATA "steamcmd")
)

$ErrorActionPreference = "Stop"
$AppId = 333640
$RepoRoot = Split-Path -Parent $PSScriptRoot
$ModDir = Join-Path $RepoRoot "mod\TraducaoPTBR"
$manifest = Get-Content (Join-Path $ModDir "manifest.json") -Raw -Encoding UTF8 | ConvertFrom-Json
$workshop = Get-Content (Join-Path $ModDir "workshop.json") -Raw -Encoding UTF8 | ConvertFrom-Json
if (-not $workshop.WorkshopId) { throw "WorkshopId ausente em workshop.json." }

if ($PSCmdlet.ParameterSetName -eq "NotaArquivo") {
    if (-not (Test-Path $ArquivoNota)) { throw "Arquivo de nota nao encontrado: $ArquivoNota" }
    $textoNota = (Get-Content $ArquivoNota -Raw -Encoding UTF8).Trim()
} else {
    $textoNota = $Nota.Trim()
}
if ([string]::IsNullOrWhiteSpace($textoNota)) { throw "A nota de atualizacao esta vazia." }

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
    # Na primeira execucao o SteamCMD se atualiza e pode sair com codigo diferente de 0; por isso roda uma vez vazio.
    & $exe +quit
}

# Barras duplicadas como no exemplo da Valve; o envio da 1.0.1 funcionou assim.
$pastaVdf = $ModDir.Replace('\', '\\')

# O SteamCMD nao entende \" dentro de um valor: a aspa reta encerra o texto e corta o resto.
# Por isso as aspas retas viram aspas curvas (0x201C e 0x201D). Quebras de linha vao como estao.
function ConvertTo-TextoVdf([string]$Texto) {
    $abre = [string][char]0x201C
    $fecha = [string][char]0x201D
    ($Texto -replace '"([^"]*)"', ($abre + '$1' + $fecha)).Replace('"', $fecha).Replace("`r`n", "`n")
}
$notaVdf = ConvertTo-TextoVdf $textoNota
$linhaDescricao = ""
if ($ComDescricao) {
    if (-not $workshop.Description) { throw "Description ausente em workshop.json." }
    $linhaDescricao = "`n    `"description`" `"$(ConvertTo-TextoVdf $workshop.Description)`""
}
$vdf = @"
"workshopitem"
{
    "appid" "$AppId"
    "publishedfileid" "$($workshop.WorkshopId)"
    "contentfolder" "$pastaVdf"
    "changenote" "$notaVdf"$linhaDescricao
}
"@
$vdfPath = Join-Path $env:TEMP "TraducaoPTBR_workshop.vdf"
[IO.File]::WriteAllText($vdfPath, $vdf, (New-Object Text.UTF8Encoding($false)))

Write-Host "Versao $($manifest.Version) -> https://steamcommunity.com/sharedfiles/filedetails/?id=$($workshop.WorkshopId)"
if ($ComDescricao) { Write-Host "A descricao da pagina tambem sera trocada." }
Write-Host "`n--- Previa da nota de atualizacao ---" -ForegroundColor Yellow
Write-Host $textoNota
Write-Host "-------------------------------------`n" -ForegroundColor Yellow
if ((Read-Host "Publicar para todos os inscritos? (s/n)") -ne "s") { Write-Host "Cancelado."; exit 0 }

Write-Host "3/3 Enviando..." -ForegroundColor Cyan
& $exe +login $Usuario +workshop_build_item $vdfPath +quit
if ($LASTEXITCODE -ne 0) { throw "SteamCMD terminou com codigo $LASTEXITCODE. Leia as mensagens acima." }
Write-Host "SteamCMD terminou. O envio so deu certo se apareceu 'Success' acima. Confira a data na pagina da Oficina." -ForegroundColor Green
