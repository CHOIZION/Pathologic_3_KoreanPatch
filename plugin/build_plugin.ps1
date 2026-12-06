param(
    [string]$GameDir = "C:\Program Files (x86)\Steam\steamapps\common\Pathologic 3"
)

$ErrorActionPreference = "Stop"
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $csc)) {
    throw "csc.exe not found at $csc"
}

$managed = Join-Path $GameDir "Pathologic3_Data\Managed"
$bepCore = Join-Path $GameDir "BepInEx\core"
$src = Join-Path $PSScriptRoot "src\KoreanFontPlugin.cs"
$outDir = Join-Path $PSScriptRoot "bin"
New-Item -ItemType Directory -Force -Path $outDir | Out-Null
$outDll = Join-Path $outDir "Pathologic3KoreanFont.dll"

$refs = @(
    (Join-Path $managed "mscorlib.dll"),
    (Join-Path $managed "netstandard.dll"),
    (Join-Path $managed "System.dll"),
    (Join-Path $managed "System.Core.dll"),
    (Join-Path $managed "UnityEngine.dll"),
    (Join-Path $managed "UnityEngine.CoreModule.dll"),
    (Join-Path $managed "UnityEngine.TextRenderingModule.dll"),
    (Join-Path $managed "UnityEngine.TextCoreFontEngineModule.dll"),
    (Join-Path $managed "UnityEngine.TextCoreTextEngineModule.dll"),
    (Join-Path $managed "UnityEngine.UI.dll"),
    (Join-Path $managed "Unity.TextMeshPro.dll"),
    (Join-Path $managed "Assembly-CSharp.dll"),
    (Join-Path $bepCore "BepInEx.dll"),
    (Join-Path $bepCore "0Harmony.dll")
)

$argsList = @("/nologo", "/noconfig", "/nostdlib+", "/target:library", "/optimize+", "/out:$outDll")
foreach ($r in $refs) {
    if (-not (Test-Path $r)) { throw "Missing reference DLL: $r" }
    $argsList += "/r:$r"
}
$argsList += $src

& $csc @argsList
if ($LASTEXITCODE -ne 0) { throw "Compilation failed with exit code $LASTEXITCODE" }
Write-Host "Successfully built: $outDll"
