# Builds the zip to share: the game from -GameDir (with MelonLoader, the translator and FusionCoop.dll already in Mods),
# minus logs, test settings and save backups, plus Play.bat and PLAY-TOGETHER.txt.
# Usage: .\make-zip.ps1 -GameDir C:\Games\PvZF41 -Out C:\Users\me\Downloads\PvZ-Fusion-4.1-Coop.zip
param(
    [Parameter(Mandatory)] [string]$GameDir,
    [Parameter(Mandatory)] [string]$Out
)
$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$name = [IO.Path]::GetFileNameWithoutExtension($Out)
$stage = Join-Path ([IO.Path]::GetTempPath()) "fusioncoop-$([guid]::NewGuid().ToString('N'))"
$root = Join-Path $stage $name
$game = Join-Path $root 'Game Files'
New-Item -ItemType Directory -Force $game | Out-Null
try {
    # robocopy: /E all folders, /XD and /XF leave out what must not travel (logs, this PC's settings, backups)
    robocopy $GameDir $game /E /NFL /NDL /NJH /NJS /NP `
        /XD (Join-Path $GameDir 'MelonLoader\Logs') (Join-Path $GameDir 'UserData\FusionCoop') `
        /XF 'Latest.log' 'MelonPreferences.cfg' | Out-Null
    if ($LASTEXITCODE -ge 8) { throw "robocopy failed with code $LASTEXITCODE" }
    # fresh settings: the translator in English; FusionCoop writes its own defaults on first start
    @'
["Audio Replace"]
LogSounds = false

[PvZ_Fusion_Translator]
DefaultTextures = false
DefaultAudio = false
UseLocal = false
Language = "English"
'@ | Set-Content (Join-Path $game 'UserData\MelonPreferences.cfg')
    Copy-Item (Join-Path $here 'Play.bat'), (Join-Path $here 'PLAY-TOGETHER.txt') $root
    $dll = Join-Path $game 'Mods\FusionCoop.dll'
    if (-not (Test-Path $dll)) { throw "no Mods\FusionCoop.dll in $GameDir" }
    $hash = (Get-FileHash $dll -Algorithm SHA256).Hash.Substring(0, 12).ToLower()
    "FusionCoop build $hash ($(Get-Date -Format 'yyyy-MM-dd')). Everyone playing together needs this same build." |
        Set-Content (Join-Path $root 'VERSION.txt')
    if (Test-Path $Out) { Remove-Item $Out -Force }
    tar.exe -a -c -f $Out -C $stage $name
    if ($LASTEXITCODE -ne 0) { throw "tar failed with code $LASTEXITCODE" }
    "$Out  $([math]::Round((Get-Item $Out).Length / 1MB)) MB, mod build $hash"
}
finally { Remove-Item $stage -Recurse -Force -ErrorAction SilentlyContinue }
