param(
    [string]$ManagedPath = "c:\Program Files (x86)\Steam\steamapps\common\Caves of Qud\CoQ_Data\Managed"
)

$ErrorActionPreference = "Stop"
$RepoRoot = Split-Path -Parent $PSScriptRoot
$CSharpDir = Join-Path $RepoRoot "mod\TraducaoPTBR\Core\CSharp"
$TempProjDir = Join-Path $env:TEMP "CoQ_TraducaoPTBR_CompileVerify"

if (Test-Path $TempProjDir) {
    Remove-Item $TempProjDir -Recurse -Force
}
New-Item -ItemType Directory -Path $TempProjDir -Force | Out-Null

$refs = Get-ChildItem -Path $ManagedPath -Filter "*.dll" | Where-Object {
    $_.Name -notmatch '^Mono\.|^Novell\.|^System\.EnterpriseServices|^System\.Web'
} | ForEach-Object {
    $name = [System.IO.Path]::GetFileNameWithoutExtension($_.Name)
    "    <Reference Include=`"$name`"><HintPath>$($_.FullName)</HintPath><Private>false</Private></Reference>"
}

$csFiles = Get-ChildItem -Path $CSharpDir -Filter "*.cs" -Recurse | ForEach-Object {
    "    <Compile Include=`"$($_.FullName)`" />"
}

$csproj = @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <AssemblyName>Mods</AssemblyName>
    <TargetFramework>netstandard2.0</TargetFramework>
    <LangVersion>9</LangVersion>
    <EnableDefaultCompileItems>false</EnableDefaultCompileItems>
    <GenerateAssemblyInfo>false</GenerateAssemblyInfo>
    <GenerateTargetFrameworkAttribute>false</GenerateTargetFrameworkAttribute>
    <DisableImplicitFrameworkReferences>true</DisableImplicitFrameworkReferences>
    <NoWarn>1701;1702;CS0436;MSB3277</NoWarn>
  </PropertyGroup>
  <ItemGroup>
$($refs -join "`r`n")
  </ItemGroup>
  <ItemGroup>
$($csFiles -join "`r`n")
  </ItemGroup>
</Project>
"@

$projFile = Join-Path $TempProjDir "Mods.csproj"
Set-Content -Path $projFile -Value $csproj -Encoding UTF8

Write-Host "Testando compilação C# (netstandard2.0 / LangVersion 9) contra DLLs do Caves of Qud..." -ForegroundColor Cyan
dotnet build $projFile --nologo -v minimal
if ($LASTEXITCODE -ne 0) {
    throw "Falha na compilação C# do mod!"
}
Write-Host "[OK] Scripts C# do mod compilaram sem nenhum erro contra Assembly-CSharp.dll e 0Harmony.dll!" -ForegroundColor Green
